# YA-CONTEST - Manwal ng Paggamit

## 1. Ano ang YA-CONTEST

Ang YA-CONTEST ("Yet Another CONTEST logger") ay isang logger para sa mga contest ng amateur radio sa HF at VHF, na isinulat ni IC8TEM. Tumatakbo ito sa Windows (mula Windows 7 SP1 hanggang Windows 11), Linux at macOS, at nakasulat sa C# gamit ang .NET 8 at Avalonia. Ito ay malayang software: GNU General Public License v3.0 o mas bagong bersyon.

Ang programa ay may **iisang window lamang**, na umaangkop sa screen: mula sa laptop na 1024×768 hanggang sa monitor na 1920×1080 at higit pa. Sa loob ng window ay naroon ang log, ang field ng call sign kasama ang exchange, ang mga macro F1–F12, ang check partial, ang iskor, ang cluster, ang mapa, ang natanggap na teksto sa RTTY at CW kasama ang waterfall nito, at ang panel ng QTC sa WAE.

Ang ginagawa nito, sa madaling salita:

| Bahagi | Ano ang naroon |
|---|---|
| Mga contest | 303 kahulugan ng contest sa `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE na may QTC, mga RTTY contest, VHF IARU at ARI, QSO party…); maaari ring mag-import ng mga UDC na kahulugan ng N1MM |
| Iskor | real time: mga dupe, multiplier, kalagayan ng call sign sa bawat banda, mga distansya at azimuth, rate, ODX |
| Pagpasok | Enter na ESM tulad ng N1MM o estilong CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, mga locator, pagsuri ng exchange bago i-log |
| Radyo | CAT gamit ang Hamlib (COM/USB port na may panloob na tulay, o rigctld), mga radyong Icom at Kenwood TS-890/TS-990 sa network na may LAN audio, PTT, TUNE |
| CW | WinKeyer, mga linyang DTR/RTS, audio tone o CW sa pamamagitan ng CAT; CW decoder na may pahalang na waterfall at DeepCW; CW keyboard |
| RTTY | pagtanggap gamit ang makinang IonoTTY (mga decoder A, B at C = DeepRTTY), patayong waterfall tulad ng MMTTY, AFC, ATC, mute ng isang tono, Repeat Match; pagpapadala sa AFSK o FSK |
| SSB | mga WAV voice message na pinoproseso tulad ng sa WavPTT (volume, filter, compressor), boses na binuo titik por titik, TCI |
| Mga peripheral | mga amplifier (Italab, ACOM, SPE, Elecraft, PowerGenius XL), mga rotator (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Network | telnet cluster na may skimmer, UDP tulad ng N1MM, WSJT-X/JTDX/MSHV, online na iskor, Club Log, QRZ.com, multi-operator na may interlock |
| Mga export | Cabrillo 3, ADIF, EDI (isang file bawat banda), CSV, mga QSL label, buod; pag-import ng Cabrillo at ADIF |
| Kaligtasan ng log | bawat QSO ay isinusulat agad sa disk, undo, backup na kopya sa isang folder |

**Pangunahing pagkilala.** RTTY engine: IonoTTY ni OK2ZAW (GPL-3). Decoder C: DeepRTTY ni e04. CW decoder: CWKey ni IZ0JNY (GPL-3), kasamang binuo ni IC8TEM; DeepCW ni e04 (MIT) gamit ang ONNX Runtime. CAT at mga rotator: Hamlib (LGPL). Mga protocol ng rotator at CALL3 mula sa YA-ROT ni IC8TEM. Icom sa network: inilipat (port) mula sa wfview. Mga bansa: cty.dat ni AD1C. Hangganan ng mga CQ at ITU zone: HB9HIL (MIT). Interface: Avalonia; mga font na Inter at Roboto Mono. Inspirasyon: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Ang buong listahan ay nasa kabanata 19.

> ⚠ Pansin: Ang mga patakaran ng contest na may markang «da verificare» (dapat suriin) sa listahan ng mga contest ay dapat ihambing sa opisyal na regulasyon bago ang contest.

## 2. Pag-install at unang pagpapatakbo

### Mga package

Hindi kailangang mag-install ng .NET: bawat package ay may laman nang lahat.

| Package | Sistema | Mga tala |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | kasama ang Hamlib, may DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | installer ng parehong package |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | kasama ang Hamlib, may DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | kasama ang Hamlib, may DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 at mas bago, 32 bit | .NET 6, kasama ang Hamlib, **walang DeepCW** |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 at mas bago | installer ng parehong package |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 at mas bago, 64 bit | .NET 6, kasama ang Hamlib, **walang DeepCW** |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib mula sa package na `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib mula sa package na `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib mula sa package na `libhamlib4`, **walang DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **walang DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib mula sa Homebrew; hindi naka-sign ang app |

Ang mga package ay nasa pahinang *Releases* ng proyekto sa GitHub.

**Windows.** Gamit ang zip: i-extract ang folder at patakbuhin ang `YA-CONTEST.exe`. Gamit ang installer: sundin ang mga pahina (Italyano, Ingles o Espanyol); maaari kang pumili ng icon sa desktop. Humihingi ang installer ng pahintulot ng administrator, o ng pag-install para sa iyo lamang.

**Linux.** I-extract at patakbuhin ang `./YA-CONTEST`. Para sa radyo kailangan ang package na `libhamlib4`; para sa mga serial port, dapat nasa grupong `dialout` ang iyong user.

**macOS.** I-extract; hindi naka-sign ang app, kaya humihingi ng kumpirmasyon ang sistema sa unang pagbukas. Ang Hamlib ay ini-install gamit ang Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Mga folder ng datos

Ang mga setting, log at database ay wala sa folder ng programa, kundi nasa folder ng profile:

| Sistema | Folder ng profile |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux at macOS | `~/.config/YA-CONTEST` |
| Portable na bersyon | `profilo` sa loob ng folder ng programa |

Sa loob ng folder ng profile:

| File o folder | Laman |
|---|---|
| `impostazioni.json` | lahat ng setting |
| `log` | ang mga log (`.yalog`) at ang na-decode na teksto ng araw (`decodifica_AAAAMMGG.txt`) |
| `dati` | mga database: Master.dta, MASTER.SCP, call history, CALL3, mga VHF file |
| `voce` | mga naitalang titik at numero para sa binuong boses |
| `WAV` | ang mga file ng voice message |
| `contest` | mga in-import na kahulugan ng contest (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | ang na-download na cty.dat (nangingibabaw sa nasa programa) |
| `regolamenti.json` | resulta ng huling pagsuri ng mga regulasyon |

**Portable na bersyon.** Sa package ay may file na `portable.txt.esempio`. Palitan ang pangalan nito ng `portable.txt`: mula noon, ang mga setting at log ay nasa folder na `profilo` katabi ng programa, halimbawa sa isang USB stick. Hindi kinokopya ng installer ang `portable.txt`.

### Unang pagpapatakbo

1. Kung hindi pa nakatakda ang call sign, kusang bubukas ang window na **Stazione** (Istasyon): isulat ang call sign at locator (kabanata 15).
2. **File › Nuovo contest…** (File › Bagong contest…): piliin ang contest (kabanata 4).
3. **Impostazioni › Radio, keyer e audio…** (Mga setting › Radyo, keyer at audio…): koneksyon ng radyo, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…** (Mga setting › Network…): cluster, UDP, online na iskor.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Mga setting › Mga database › I-download ang bagong cty.dat at MASTER.SCP).
6. Para sa phone (boses): **Impostazioni › Macro e messaggi vocali…** (Mga setting › Mga macro at voice message…).

### Pag-update ng mga database

Ang **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Mga setting › Mga database › I-download ang bagong cty.dat at MASTER.SCP) ay nagda-download ng `cty.dat` mula sa country-files.com (AD1C) at ng `MASTER.SCP` mula sa supercheckpartial.com. Napupunta ang mga file sa profile; binabasa agad muli ng programa ang mga ito at muling binubuksan ang contest, kaya muling kinukuwenta ang mga bansa at puntos. May mensahe sa ibabang bar na nagsasabi kung ano ang na-update.

**Mga update ng programa.** Sa bawat pagbukas (pagkalipas ng 15 segundo) at pagkatapos bawat 6 na oras, tinitingnan ng YA-CONTEST sa GitHub kung may mas bagong bersyon. Bilang default, ginagawa nito ang lahat nang mag-isa at **hindi kailanman habang may contest**: dina-download nito ang bagong bersyon sa background, sinusuri na kapareho ang file ng inilathala (SHA-256 na idineklara ng GitHub), nagbababala sa pamamagitan ng teksto sa ibaba at ini-install ito **kapag isinara mo ang programa**; sa susunod na pagbukas, updated na ito. Nananatili ang log, ang mga setting at ang portable na profile. Ang paraan ng pag-update ay depende sa kung paano mo ito in-install:

| Pag-install | Paano ito nag-a-update |
|---|---|
| Windows gamit ang setup | Sa pagsara, tahimik na tumatakbo ang bagong setup (kung in-install mo para sa lahat ng user, hihingi ang Windows ng pahintulot ng administrator). |
| Linux gamit ang .deb na package | Sa pamamagitan ng apt, gaya ng iba pang bahagi ng sistema: kusang idinaragdag ng package ang pinirmahang archive ng YA-CONTEST, kaya dumarating ang update sa **Software Updater** o sa `sudo apt update && sudo apt upgrade`; kung may awtomatikong update ang sistema (unattended-upgrades), kusa rin itong nai-install. Nagbababala lamang dito ang programa. |
| Linux: `.rpm`, Arch, Slackware | Na-install gamit ang rpm, Arch o Slackware na package: i-download ang bago mula sa pahina ng release at i-install ito sa ibabaw ng luma. |
| Portable na folder (zip ng Windows, tar.gz ng Linux, zip ng macOS), `.AppImage`, `YA-CONTEST.app` | Sa pagsara, kinokopya ang bagong package sa ibabaw ng folder: hindi ginagalaw ang iyong mga file (profile, portable.txt). Kailangang masusulatan ang folder; kung hindi, nagbubukas ang pahina ng release. |

Ang **Aiuto › Aggiornamenti del programma** (Tulong › Mga update ng programa) ay may: **Controlla adesso** (Suriin ngayon); **Installa ora l'aggiornamento scaricato (e riapri)** (I-install ngayon ang na-download na update at buksan muli); **Controllo automatico all'avvio e ogni 6 ore** (Awtomatikong pagsuri sa pagbukas at bawat 6 na oras) oo/hindi; **Scarica da solo e installa alla chiusura** (Kusang i-download at i-install sa pagsara) oo/hindi (kapag «hindi», nagbubukas ang isang window na nagtatanong: **Installa ora e riapri** (I-install ngayon at buksan muli), **Alla chiusura** (Sa pagsara), **Più tardi** (Mamaya), **Salta questa versione** (Laktawan ang bersyong ito)); **Anche le versioni di prova** (Pati ang mga pansubok na bersyon) oo/hindi (kapag «hindi», ang mga opisyal na bersyon lamang ang dumarating).

Para mag-install sa Linux gamit ang apt (isang beses lamang; pagkatapos ay kusang dumarating ang mga update):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

O i-download ang `ya-contest_<versione>_amd64.deb` mula sa pahina ng release at i-install ito gamit ang `sudo apt install ./ya-contest_<versione>_amd64.deb`: kusang naidaragdag ang archive. Ang mga command ay `ya-contest` at `ya-contest-vhf`, at nasa menu ng mga application ang dalawang item (Amateur Radio). Para alisin ang lahat: `sudo apt purge ya-contest`.

**Mga kasamang database.** Kasama na sa package ang `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (mga VHF locator) at `vhfdb_eme_ghz.txt` (EME at GHz), sa folder na `data/db` ng programa: gumagana agad ang check partial, ang N+1 at ang mga locator. Ang file na may parehong pangalan sa folder na `dati` ng profile ang papalit sa kasama. Sa unang pagbukas, at pagkatapos bawat 7 araw, kusang dina-download ng programa ang mga bagong `cty.dat` at `MASTER.SCP` (tahimik; may mensahe lamang kung may bago). Hindi kusang dina-download ang mga VHF locator ng robot ng IARU, dahil hindi ito pinapayagan ng site sa mga programa: nananatili ang kasamang kopya hanggang maglagay ka ng bago sa folder na `dati`. Kung walang mahanap na database ang check partial, may lalabas na babala sa panel kasama ang lunas.

Ang **Impostazioni › Banche dati › Apri cartella banche dati…** (Mga setting › Mga database › Buksan ang folder ng database…) ay nagbubukas ng folder na `dati`. Maaari mong kopyahin dito nang mano-mano:

| File | Gamit |
|---|---|
| `*.dta` (Master.dta) | check partial; ang pangalang may «VHF» ay itinuturing na VHF database |
| `*.scp` (MASTER.SCP) | check partial at N+1; ginagamit ito ng decoder C ng RTTY para itama ang mga call sign |
| `*history*.txt` | call history: ang dati nang kilalang exchange ng call sign. Kung nagsisimula ang pangalan sa code ng contest (hal. `CQWWCW_history.txt`) para lamang ito sa contest na iyon |
| `CALL3*` | mga locator ng mga call sign (VHF) |
| `*VHF*.csv` | mga locator ng mga call sign (VHF) |
| `*EME*.txt` | mga locator ng mga istasyong EME |
| `groups.json`, `dxcc_matches_one_iota.json` | opisyal na listahan ng IOTA: pangalan ng grupo, pagsuri ng reference, iminumungkahing reference (tingnan sa ibaba) |

Binabasa ang mga database sa pagsisimula, sa background; muling binabasa ng **Impostazioni › Banche dati › Ricarica le banche dati** (Mga setting › Mga database › I-reload ang mga database) ang mga ito nang hindi nire-restart.

**Listahan ng IOTA.** Ang mga opisyal na file ng iota-world.org ay para sa personal at hindi pangkomersyal na gamit, kaya wala ang mga ito sa package at hindi kusang dina-download ng programa. I-download mo ang mga ito mula sa pahinang **Downloads** ng iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…**): kailangan ang `groups.json` at `dxcc_matches_one_iota.json`. Ilagay ang mga ito sa folder na `dati` (**Elenco IOTA: apri la cartella dove metterlo…**, Listahan ng IOTA: buksan ang folder na paglalagyan) at i-reload ang mga database. Kung wala ang mga ito, sa pagbukas ng contest na may field na IOTA ay lalabas nang isang beses ang babala kasama ang lunas; gumagana pa rin ang programa, nang walang pangalan ng mga grupo at walang pagsuri ng mga reference.

## 3. Ang pangunahing window

Mula itaas pababa:

| Lugar | Ang laman |
|---|---|
| Menu bar | File, Modifica, Impostazioni, Aiuto (File, Edit, Mga setting, Tulong); sa kanan ang pangalan ng contest, call sign at orasang UTC |
| Strip ng radyo | frequency, button ng mode, RUN/S&P, TUNE, kalagayan ng radyo; sa kanan ang mga banda ng contest |
| Lugar ng mga panel | log, natanggap na teksto, QTC, check partial, puntos, cluster, mapa |
| Linya ng pagpasok | call sign, mga field ng exchange, tatlong linya ng impormasyon; sa kanan ang mga macro F1–F12 sa 3 hanay × 4 na kolum |
| Status bar | QSO, puntos, multiplier, QTC, ODX, rate; iskor; amplifier; sa kanan ang naipadalang teksto at mga mensahe |

### Strip ng radyo

- **Frequency** sa kHz, binasa mula sa radyo.
- **Button ng mode**. Click: susunod na mode sa mga mode ng contest; sa HF, dumadaan din ito sa RTTY kahit hindi ito saklaw ng contest (may paalalang 0 puntos ang mga QSO). Right-click: lahat ng mode (CW, SSB, RTTY, PSK, FT8, FT4, FM). Ang mode na hindi saklaw ng regulasyon ay may markang «non previsto dal regolamento: QSO a 0 punti» (hindi saklaw ng regulasyon: QSO na 0 puntos).
- **RUN / S&P**. Click: lumilipat mula sa isa patungo sa isa (o Alt+U). Sa RUN, dilaw ang button.
- **TUNE**: carrier para sa pag-tune (kabanata 10). Habang nagtu-tune, nagbabago ang kulay ng button at binibilang nito ang mga segundo.
- **− 28 WPM +** (sa CW lamang, sa tabi ng TUNE): bilis ng CW gamit ang mouse, 1 WPM bawat click o sa gulong ng mouse; 2 sa PgUp / PgDn.
- **Panel ng istasyon** (opsiyonal): isang linya sa ilalim ng strip, kung may rotator lamang (kabanata 10, «Mga rotator») o remote na radyo gamit ang IP-TRX-CTRL.
- **Kalagayan ng radyo**: pangalan ng radyo at kalagayan ng koneksyon, split, RIT, keyer at bilis ng CW, azimuth ng rotator, at anumang error ng RTTY.
- **Mga banda ng contest** (sa kanan, hanggang 10). Naka-highlight ang bandang ginagamit; para sa call sign na tina-type mo, may kulay ang ibang banda: multiplier, bago, dupe (may guhit). Click sa isang banda: QSY sa huling frequency na ginamit sa bandang iyon sa kasalukuyang mode, kung wala ay sa isang karaniwang frequency.

### Status bar

Sa kaliwa: `QSO`, `Punti`, `Molt.`, `QTC`, `ODX` (VHF), `Rate` sa huling 10 QSO; pagkatapos ang iskor nang malaki, ang kalagayan ng amplifier at, kung naka-on, ang pagbabawas ng ingay `NR 1,2 %` (CPU na ginagamit; click = on/off). Sa kanan: ang teksto ng huling pagpapadala (`TX: …` o `▶ F1 …` sa phone) at ang mga mensahe ng programa, na nawawala pagkalipas ng 8 segundo.

### Awtomatikong ayos

Kapag ang **Visualizza › Disposizione pannelli…** (View › Ayos ng mga panel…) ay nasa «automatica» (awtomatiko, default), ang ayos ay nakadepende sa lapad ng window, hinati sa laking pinili sa Caratteri e dimensione (Mga font at laki):

| Lapad | Ayos |
|---|---|
| mas mababa sa 1200 px (compact) | sa kaliwa ang band map; sunod ang log, sa ilalim ang natanggap na teksto sa mga digital mode; sa kanan mga tab: Check, QTC, Punti, Mappa |
| 1200–1700 px (katamtaman) | sa kaliwa ang band map; log, nakapirming Check partial, mga tab (Mappa, QTC, Punti) |
| higit sa 1700 px (malapad) | sa kaliwa ang band map; sa gitna ang log at sa ilalim ang natanggap na teksto at QTC magkatabi; sa kanan ang Check sa itaas at mga tab sa ibaba (sa mga VHF contest na may mapa: malaking mapa sa kanang itaas, Check at Punti sa mga tab sa ilalim nito) |

Sa mga VHF contest, opsyonal ang mapa: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (View › Mapa sa mga VHF contest: oo/hindi — palitan) (default ay oo).

Sa pagitan ng mga kolum ay may divider na hinihila gamit ang mouse para palaparin o paliitin ang mga kolum (band map, log, check, puntos/mapa); nananatili ang napiling lapad, para sa bawat layout.

Ang panel na **Testo ricevuto** (Natanggap na teksto) ay lumalabas lamang sa mga digital mode (RTTY, PSK, FT8, FT4) at sa CW kapag naka-on ang decoder. Ang panel na **QTC** ay lumalabas lamang sa mga contest na may QTC (WAE). Sa mga contest na may locator, mapa ng mga locator ang mapa. Inililipat ang mapa ng mga locator sa paghila nito gamit ang mouse; binabago ng gulong ang zoom (hindi gumagalaw ang puntong nasa ilalim ng mouse); double-click = muling nakagitna sa iyong locator. Ang click sa isang tuldok ay nagpapakita nang 15 segundo ng mga detalye ng QSO: call sign, oras, banda, mode, ipinadala at natanggap na exchange, km, puntos at bonus. Sa pamagat ng mapa: **Etichette** (Mga label) (mga pangalan ng mga square, kapag may puwang) at **Confini** (Mga hangganan) (mga baybayin at hangganan ng mga bansa, pati sa mga mapa ng zone); nananatili ang mga pinili. Ipinapakita ng pagpiling **Stati USA** (Mga estado ng USA) ang 50 estado (Alaska at Hawaii sa kahon sa ibaba): berde ang mga nakuha na (mula sa natanggap na exchange), may bilang sa ibaba.

**Guhit ng iskor.** Sa ilalim ng guhit ng radyo, malalaki: QSO, puntos, mga multiplier (kung mayroon ang contest), QTC at rate. Sa guhit ng radyo, katabi ng status ng radyo: sa mga VHF contest ang **ODX** (call sign at km), na nasa kanan ng guhit ang iskor; sa HF ang **iskor**. Sa log, ipinapakita ng huling kolum ang mga bagong multiplier at, sa mga contest na may bonus (IAC: bagong square), ang bonus na nakuha sa QSO na iyon (hal. «bonus +500 JN61»).

**Mga hanay ng log.** Ang right click sa isang hanay ng log ay nagbubukas ng window para i-edit ang QSO na iyon (OK para i-save, Cancel para iwan gaya ng dati; muling kinukuwenta ang iskor mula sa simula sa alinmang kaso). Ang right click sa bakanteng bahagi ng log ay nagbubukas ng menu para piliin kung ilang hanay ang makikita (lahat, huling 5, 10, 15, 20). Ang **Visualizza › Righe del log: … — cambia** (View › Mga hanay ng log: … — palitan) ay nagpapalit-palit sa: lahat, huling 5, 10, 15, 20. Kapag may numero, kukunin ng log ang taas ng ganoong bilang ng hanay at ang natitirang espasyo ay mapupunta sa natanggap na teksto at sa waterfall.

### Pasadyang ayos ng mga zone

Sa **Visualizza › Disposizione pannelli…** (View › Ayos ng mga panel…) lagyan ng tsek ang **Personalizzata** (Pasadya) at pumili ng zone para sa bawat panel:

| Zone | Posisyon |
|---|---|
| Sinistra | kaliwang kolum |
| Centro | itaas na bahagi ng gitna |
| Centro in basso | ibabang bahagi ng gitna |
| Destra in alto | kanang kolum, itaas |
| Destra in basso | kanang kolum, ibaba |
| Nascosto | hindi nakikita ang panel |

| Panel | Default na zone |
|---|---|
| Log | Centro |
| Testo RTTY/CW | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti | Destra in basso |
| Cluster | Sinistra |
| Mappa | Destra in basso |

Ang ilang panel sa iisang zone ay nagiging mga tab. Nawawala ang walang lamang zone; kapag walang gitna, kukunin ng huling kolum ang natitirang espasyo. Ang mga divider sa pagitan ng mga zone ay hinihila gamit ang mouse at nananatili ang mga sukat mula sa isang pagpapatakbo hanggang sa susunod. Ibinabalik ng **Ripristina le zone di serie** (Ibalik ang mga default na zone) ang talahanayan sa itaas.

> ℹ Paalala: Kung inilagay mo ang QTC sa «Nascosto» (Nakatago), ibinabalik ito ng Ctrl+Z sa WAE sa default nitong zone.

### Mga font at laki

**Visualizza › Caratteri e dimensione…** (View › Mga font at laki…):

| Kahon | Ginagawa |
|---|---|
| Interfaccia | font ng mga menu, panel, button at window. Default ang Inter (kasama, may guhit ang zero); o isang font ng sistema |
| Spaziatura fissa | font ng mga call sign, field ng exchange, log, natanggap na teksto. Default ang Roboto Mono (kasama, may guhit ang zero) |
| Dimensione | 80, 90, 100, 110, 125, 140, 160 %: pinalalaki o pinaliliit ang buong window, kasama ang teksto |
| Anteprima | isang pansubok na linya sa fixed-width na font |

Ang font ng interface ay buong umiiral mula sa susunod na pagpapatakbo; ang laki at fixed-width na font ay agad (ilang field mula sa susunod na pagpapatakbo).

**Bawat bahagi ng window.** Sa ilalim ng mga pangkalahatang kahon ay may talahanayan na may isang hanay para sa bawat bahagi ng window: Log, Bandmap at cluster, Check partial, Natanggap na teksto (RTTY/CW), Puntos, QTC, Mapa at Linya ng input (call sign, mga field ng exchange at ang mga linya ng impormasyon sa ilalim; hindi kasama ang mga key na F1–F12). Para sa bawat isa, piliin ang **font** («come il resto» (tulad ng iba) = ang pangkalahatan) at ang **laki** sa points, batay sa pangunahing teksto ng bahagi (halimbawa ang mga call sign ng check partial o ang field ng call sign); «auto» = default na laki, nakasulat sa panaklong. Lumalaki o lumiliit nang proporsiyonal ang natitirang bahagi (mga pamagat, header, field), pati ang mga call sign na iginuguhit sa bandmap at ang mga sulat sa mapa. Ipinapakita ng preview ang pinili; ibinabalik ng **Ripristina** (I-reset) ang isang hanay sa «come il resto / auto», ibinabalik ng **Ripristina tutte le sezioni** (I-reset ang lahat ng bahagi) ang lahat. Agad na umiiral ang mga pinili pagkatapos ng OK, nang hindi nire-restart, at idinaragdag sa pangkalahatang Laki (%).

Ang **Tema** (menu na Visualizza › Tema, View › Tema) ay pumipili ng isa sa anim na tema ng NBMODES-IC8TEM: **Chiaro** (Maliwanag), **Notte** (Gabi), **Nero** (Itim), **Pastello azzurro** (Pastel na asul), **Malva** (Mauve) at **Scia meteorica** (Bakas ng meteor) (madilim ang Notte, Nero at Scia meteorica), o, pagkatapos ng linyang panghati, isa sa tatlong sariling tema ng YA-CONTEST, lahat madilim at ginawa para sa mahahabang sesyon: **Arancione** (Kahel: mainit na kayumangging background, mga kontrol na kahel, mga babala na dilaw-ginto), **Verde** (Berde: madilim na berdeng console, mga multiplier ng ikalawang serye na lime green) at **Rosso** (Pula: halos itim na background na may pulang accent, kaunting asul na liwanag: angkop sa gabi). Sa tatlong tema, nananatiling magkakaiba ang mga kulay ng kalagayan: bagong call sign sa mapusyaw na asul (sa Rosso, maputlang ginto), bagong multiplier sa pula, dupe sa abong may guhit. Minamarkahan ng tuldok ang ginagamit na tema; agad na umiiral ang pagpapalit, nang hindi nire-restart, pati sa band map, mga mapa at mga dialog window, at nananatili itong naka-save. Default ang Notte; ang gumagamit ng lumang madilim na tema ay makakakita ng Notte, ang gumagamit ng maliwanag ay makakakita ng Chiaro.

### Ang mga panel

**Log.** Mga kolum: UTC, Banda, Mode, Call sign (may «(dupe)» para sa mga dupe), Ipinadala, pagkatapos ay isang natanggap na field bawat kolum na may mga label ng contest, Pt (puntos) at Molt. (mga bagong multiplier; «×2», «×3» kung higit sa isa ang dala ng QSO). Double-click sa isang hanay: i-edit ang QSO. Del: burahin ang napiling QSO. Pagkatapos mag-click sa log, mag-type lang: ang mga titik, numero at Enter ay bumabalik sa field ng call sign.

**Check partial.** Apat na grupo: mga call sign ng MASTER.SCP/Master.dta na naglalaman ng tina-type mo (may kulay ang eksaktong tugma), **N+1** (mga call sign na naiiba ng isang tanda, nakaayos ayon sa karaniwang mali ng mode), **Nel log** (Sa log: mga huling QSO na may kahawig na call sign; kulay-abo ang nasa kasalukuyang banda), **Call history / locatore** (call history / locator). Click sa isang call sign: napupunta ito sa field ng call sign.

**Mga multiplier ayon sa banda at mode** (**Visualizza › Moltiplicatori per banda e per modo…** (View › Mga multiplier ayon sa banda at mode…) o **Ctrl+M**): isang window na may talahanayan para sa bawat uri ng multiplier (bansa, zone, IOTA, lalawigan…); para sa bawat nakuhang halaga, may tsek sa mga kolum ng mga banda at mode (CW, SSB, DIG) kung saan mo na ito nakuha, at sa ibaba ang mga kabuuan. Kusa itong nag-a-update sa bawat QSO; sinasala ng kahong **Cerca** (Hanapin) (hal. DL, 14, EU-031). Sa ilalim ng bawat talahanayan ay may buod: ilan na ang nakuha mo sa ilang posible at ang listahan ng mga kulang pa, kapag kilala ang buong hanay (mga probinsya, estado ng US, seksyon at iba pang listahan ng contest; mga CQ zone 1–40 at ITU zone 1–90); sa IOTA, kapag naka-load ang opisyal na listahan, ang bilang ayon sa kontinente (EU, AF, AS, NA, OC, SA, AN). Para sa mga multiplier na binibilang bawat banda (halimbawa ang mga powiat ng SP DX RTTY, 380 na code) may isang linya rin bawat banda, «20 m: lavorati 12 su 380, mancano 368» (nakontak ang 12 sa 380, kulang ang 368): binubuksan ito ng isang click kasama ang listahan ng mga kulang sa bandang iyon. Sa mapa, ipinapakita ng pagpipiliang **Isole IOTA** (Mga isla ng IOTA) ang mga nakuhang grupo nang kulay-kahel sa ibabaw ng lahat ng grupo sa listahan.

Ang **Andamento del rate** (Takbo ng rate) (**Visualizza › Andamento del rate…** (View › Takbo ng rate…) o **Ctrl+R**): isang window na kusang nag-a-update pagkatapos ng bawat QSO (at bawat 30 segundo, dahil nagbabago ang rate ng mga huling minuto kahit walang bagong QSO). Hindi binibilang ang mga dupe.

- Sa itaas ang mga rate sa QSO/oras: **ultimi 10 QSO** (huling 10 QSO) at **ultimi 100 QSO** (huling 100 QSO) (gaya sa status bar: ang mga QSO na hinati sa oras mula sa pinakaluma sa mga ito hanggang ngayon), **ultimi 60 minuti** (huling 60 minuto), **ultimi 10 minuti** (huling 10 minuto), at ang **migliori 60 minuti** (pinakamahusay na 60 minuto) at **migliori 10 minuti** (pinakamahusay na 10 minuto) ng contest kasama ang oras kung kailan natapos ang mga ito.
- Ang graph sa itaas: ang mga QSO ng bawat oras na UTC, hinati ayon sa **banda**, ayon sa **mode** o sa **run / S&P** (pagpipiliang **Barre** (Mga bar)). Mga nakapirming kulay na madaling makilala kahit ng hindi gaanong nakakakita ng kulay; kapag higit sa walong banda o mode, ang mga huli ay napupunta sa «iba pa». Kapag itinapat ang mouse sa isang oras, lumalabas ang detalye: QSO, puntos, mga bagong multiplier, ang hati ayon sa banda/mode, run at S&P, ang mga naipong kabuuan at, kung mayroon, ang naunang log sa parehong oras.
- Ang graph sa ibaba, na may parehong axis ng oras: ang naipong **QSO**, **puntos ng mga QSO** o **iskor** (pagpipiliang **Cumulato** (Naipon)). Ang may tuldok na linya ay nagpapatuloy hanggang sa katapusan ng contest sa rate ng huling 60 minuto.
- **Confronta con** (Ihambing sa): isang log ng parehong contest (karaniwang noong nakaraang taon) mula sa folder ng mga log, o **Altro file…** (Ibang file…); makikita itong putol-putol na linya, nakahanay ayon sa mga oras mula sa simula, kasama ang naipong QSO o puntos. Itinatago ito ng **Togli** (Alisin).
- Ang mga talahanayang **Per banda** (Ayon sa banda) at **Per modo** (Ayon sa mode): QSO, puntos, mga bagong multiplier, bahagi sa kabuuan at mga QSO ng huling oras.
- **Proiezione a fine contest** (Pagtataya sa pagtatapos ng contest): simula (ang buong oras ng unang QSO) at katapusan (mula sa tagal sa regulasyon, kung nakasaad sa kahulugan), average at kasalukuyang rate, ilang QSO sa pagtatapos sa kasalukuyang rate at sa average na rate, at isang tinatayang iskor gamit ang mga multiplier ngayon (sa totoo ay lumalaki pa ang mga ito: maingat na pagtataya ito).
- **Obiettivo** (Layunin): magsulat ng bilang ng QSO o ng puntos; sasabihin ng window kung ilan pa ang kulang at anong rate ang kailangan hanggang sa katapusan, kumpara sa kasalukuyan. Nananatiling naka-save ang layunin.

**Punteggio** (Iskor). Talahanayan bawat banda na may QSO, puntos at isang kolum para sa bawat uri ng multiplier, pagkatapos ang mga kabuuan, ang iskor, ang pormula, (mula 50 MHz pataas) ang mga kolum na **Media pt** (Avg puntos) (puntos bawat QSO, ayon sa kalkulasyon ng regulasyon) at **Media km** (Avg km) (tunay na average ng distansya, walang multiplier o bonus na puntos), ang mga dupe, ang rate sa huling 10 at 100 QSO at ang tagal.

**Bandmap e cluster.** Ang mga spot ng kasalukuyang banda sa huling 30 minuto, sa isang ruler ng frequency na puwedeng i-click (kabanata 11).

**Mappa** (Mapa). Tatlong view, mula sa drop-down na menu ng panel: **Locatori (VHF)** (Mga locator), **Zone CQ** (Mga CQ zone), **Zone ITU** (Mga ITU zone). Ang panimulang view ay nakadepende sa contest.

- Mga locator: berde ang mga nakontak na square, mga bilog sa 250, 500, 750 at 1000 km, isang linya bawat QSO (ang pinakamahaba, ang ODX, dilaw), ang sektor ng rotator, ang hinahanap na istasyon bilang maliit na lilang parisukat, ang ODX na nakasulat sa ibaba. Kailangan ang iyong locator sa Stazione (Istasyon).
- Mga zone: mapa ng mundo na berde ang mga nakontak na zone at dilaw ang zone ng kasalukuyang call sign; sa ibaba «zone lavorate: n/40» (mga nakontak na zone, o n/90).

## 4. Pagbukas ng contest at header ng Cabrillo

### Bagong contest

Ang **File › Nuovo contest…** (File › Bagong contest…) ay nagbubukas ng listahan ng mga contest. Sa kahong **Cerca** (Hanapin) isulat ang bahagi ng pangalan o ng Cabrillo code. Isa itong talahanayan, isang hanay bawat contest: **Data** (Petsa, ang susunod na pagdaraos nito), **Contest**, **Cabrillo / titolo EDI** (Cabrillo / pamagat ng EDI, ang pangalang isinusulat sa file ng log), **Modi** (Mga mode), **Bande** (Mga banda), **Ore** (Mga oras). Ang click sa pamagat ng kolum ay nag-aayos, isa pang click ay bumabaligtad; ang default ay ayon sa petsa, mula ngayon pasulong, at nananatili ang napili mo. Ang petsang nasa karaniwang titik ay ang nailathala na; ang **≈** ay nangangahulugang kinuwenta mula sa patakaran ng contest (hal. «ikalawang buong weekend ng Marso») at kailangan pang kumpirmahin; naka-italic ang mga contest na buwan lamang ang alam («giorno da fissare» (itatakda pa ang araw)) at, sa dulo, ang mga contest na ang alam lamang ay isang nakaraang edisyon. Kapag itinigil ang mouse sa isang hanay, lumalabas ang teksto ng regulasyon. Sa kanan pinipili ang saklaw (**Tutti** (Lahat), **HF**, **VHF / UHF / SHF**) at ang mga petsa (**Tutte le date** (Lahat ng petsa), **Solo date accertate** (Mga tiyak na petsa lamang), **Prossimi 30 giorni** (Susunod na 30 araw)). Ang mga contest na nakalaan sa mga istasyon ng ibang bansa, o kung saan walang puntos mula sa iyong bansa, ay ipinapakita nang **kulay-abo** kasama ang dahilan sa tabi ng pangalan (hal. «in classifica solo stazioni in Germania», ibig sabihin sa ranggo ay mga istasyon lamang sa Germany, «da fuori W/VE non si fanno punti», ibig sabihin walang puntos mula sa labas ng W/VE); ang bansa ay kinukuha mula sa callsign sa **Stazione** (Istasyon). Mapipili pa rin ang mga ito.

Sa pagsisimula, muling binubuksan ng programa ang huling contest at ang huling log. Kung binuksan ang contest nang walang tinukoy na log, ang file ay `CODICE_AAAA.yalog`.

**Ang mga pangunahing datos bago magsimula.** Kapag napili na ang contest gamit ang **Avanti** (Susunod) (o double-click), bubukas ang form na may mga datos na mapupunta sa Cabrillo o sa EDI: call sign, locator, mga zone, power, antenna, address, ang mga ginagamit ng contest na ito sa palitan (lalawigan, section, IOTA, numero ng miyembro), mga banda at mode, pangalan, email, club, mga operator, kategorya o seksyon ng EDI. Nakalagay na roon ang mga halagang huling ginamit sa contest na iyon, o kung wala, ang mga pangkalahatan; ibinabalik ng **Rimetti i dati di Impostazioni › Stazione** (Ibalik ang datos ng Mga setting › Istasyon) ang mga pangkalahatang ito. Kapag pinalitan ang call sign (hal. EA8/IC8XYZ), muling kinukuwenta ang mga zone. Mababasa sa ilalim ng locator ang pangalan ng file na gagawin. Ginagawa ng **Apri il contest** (Buksan ang contest) ang log; sa **Annulla** (Kanselahin), nananatiling bukas ang dating contest.

Ang **File › Apri log…** (File › Buksan ang log…) ay nagbubukas ng umiiral na `.yalog` na log: bumabalik ang contest, call sign, locator at kategorya na ginamit noong ginawa ito, dahil nakasulat ang mga ito sa log.

Kapag nagbukas ka ng contest:

- kung ang kasalukuyang mode ay wala sa mga mode ng contest, lilipat ito sa unang mode ng contest;
- kung ang banda ay hindi sa contest, lilipat ito sa isang banda ng contest;
- ang mga field ng exchange at ang mga kolum ng log ay sumusunod sa regulasyon;
- ang datos ng header at ang kategorya ay bumabalik sa mga na-save para sa contest na iyon.

### Ang file ng log

Ang `.yalog` na log ay isang text file na dinadagdagan lamang: bawat entry, pagbabago, pagbura at QTC ay isang linyang isinusulat agad sa disk. Ang pangalan nito ay `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, halimbawa `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (ang «/» ay nagiging «-»): makikilala sa pangalan ang dalawang log ng iisang contest, isa mula sa bahay at isang portable. Kung itatama mo ang call sign o locator habang bukas ang log, nagbabago rin ang pangalan ng file (hindi sa multi-operator). Nasa unang linya ang mga pangunahing datos ng log. Pinananatili ng mga log na ginawa sa mga naunang bersyon ang kanilang pangalan at nalalagyan ng mga datos sa unang beses na buksan mo ang mga ito. Kung mamatay ang PC, ang pinakamarami nang mawawala ay ang kasalukuyang QSO; ang linyang naiwang kalahati matapos ang crash ay nilalaktawan sa muling pagbasa. Ang **File › Apri cartella dei log** (File › Buksan ang folder ng mga log) ay nagbubukas ng folder.

### Datos at kategorya ng contest na ito

Ang **Impostazioni › Dati e categoria di questo contest…** (Mga setting › Datos at kategorya ng contest na ito…) ay naglalaman ng header ng Cabrillo, ng EDI at ng online na iskor. Sa itaas, **Stazione in questo contest** (Istasyon sa contest na ito): call sign at locator na ginagamit lamang sa contest na ito (default ang mga pangkalahatan mula sa **Impostazioni › Stazione** (Mga setting › Istasyon); halimbawa isang espesyal na call sign o locator na portable). Sa guhit ng radyo, bago ang frequency, lumalabas ang call sign at locator ng nakabukas na contest. Ito rin ang mga datos ng form na bumubukas bago ang bagong contest, at **pag-aari ng nakabukas na log** ang mga ito: hindi naaapektuhan ang ibang mga log kapag binago ang mga ito. Ang mga kapareho ng pangkalahatan ay sumusunod sa **Impostazioni › Stazione** kapag binago mo iyon.

| Kahon | Ginagawa |
|---|---|
| Nome, Email, Club | header ng log (pangalan, email, club) |
| Operatori (multi-op) | mga call sign ng mga operator |
| Operatore | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza | NON-ASSISTED, ASSISTED (kung gumagamit ka ng cluster, RBN o skimmer) |
| Banda | ALL o iisang banda lamang (pati VHF/UHF/SHF, hal. 20M, 2M, 432) |
| Potenza | HIGH, LOW, QRP (nasa regulasyon ang mga limitasyon) |
| Modo | MIXED, CW, SSB, RTTY, DIGI, FM; sa mga contest na iisa ang mode, ang mode ng contest pa rin ang umiiral |
| Trasmettitori | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (kung saklaw lamang ng regulasyon) |

Ginagamit din ang kategorya ng multi-operator para piliin ang mga patakaran sa pagpapadala (kabanata 12). Sa overlay na **CLASSIC** (CQ WW at CQ WPX), kusa ring kinukuwenta ng programa ang Classic na iskor, katabi ng karaniwan (kabanata 5, *Mga oras ng aktibidad at mga pahinga*); kung walang salitang CLASSIC sa kategorya, hindi ito kinukuwenta. Dala ng Cabrillo ang kategoryang pinili mo. Sa IOTA, nananatili ang salitang DXPEDITION na na-save na.

**Log ng istasyon.** Binubuksan ng **File › Log di stazione** (File › Log ng istasyon) ang pang-araw-araw na log, sa labas ng mga contest: iisang file, `STATION_log.yalog`, na hindi natatapos. Wala itong iskor, multiplier o dupe. Inilalagay ang call sign, mga report, pangalan, QTH at mga tala; sa ilalim ng mga field mababasa ang «Mai collegato» (Hindi pa nakontak) o kung ilang beses at kailan mo na nakontak ang istasyong iyon.

Idinaragdag ng **File › Copia questo contest nel log di stazione** (File › Kopyahin ang contest na ito sa log ng istasyon) ang mga QSO ng nakabukas na contest, at nilalaktawan ang mga naroon na.

## 5. Pagpasok ng mga QSO

### Ang field ng call sign at ang exchange

Isulat ang call sign: kusang nagiging malalaking titik ang lahat. Mula 3 karakter, lumalabas sa ilalim ng mga field ang tatlong linya:

1. bansa, kontinente, CQ zone, distansya sa km at azimuth;
2. **DOPPIO su questa banda** (dupe sa bandang ito, kulay-abo), o **Nuovo moltiplicatore: …** (bagong multiplier), o **Nuovo · n punti** (bago · n puntos). Kinukulayan ang callsign gaya ng sa N1MM: **berde** kung may halagang hindi bababa sa dalawang magkaibang multiplier (hal. CQ zone at bansa), **pula** kung isa, may guhit kung dupe;
3. kapag aktibo ang QRZ.com, pangalan, lungsod, locator, QSL manager at LoTW (kabanata 13).

Nagbabago ang mga field ng exchange ayon sa contest at, kung itinatakda ng regulasyon, ayon sa call sign (hal. W/VE o DX). Sa linya ng input, pagkatapos ng call sign, nauuna ang ipinapadala mo: **RST tx** (puwedeng palitan, halimbawa sa isang halong CW/SSB na QSO) at naka-bold ang **numero** at iba pang datos na ipinapadala kapag hinihingi ng contest; pagkatapos ang natatanggap mo (**RST rx**, numero, locator, multiplier). Kusang napupunan ang RST field ng 599 (59 sa phone) at sumusunod sa pagpapalit ng mode: mula CW patungong SSB nagiging 59 ang 599 at pabaligtad (nananatili ang report na ikaw mismo ang sumulat, na hindi 59/599). Ang mga field ng CQ at ITU zone ay napupunan mula sa cty.dat; kung itatama mo ang zone, ang sa iyo ang mananatili. Pinupunan ng call history ang mga bakanteng field ng dati nang kilalang exchange. Ang halagang iminumungkahi ng programa (call history, zone, IOTA, locator) ay **kulay-abo at italic** hanggang kumpirmahin mo ito sa Space, Tab o Enter sa field, o i-type muli: sa ganito naihihiwalay mo ang narinig mo sa inaasahan ng programa. Hindi napipigil ang pag-log; kung babaguhin mo ang callsign, ang hindi nakumpirmang halaga ay ina-update o inaalis.

**Paglipat sa pagitan ng mga field.** Space o Tab: susunod na field; sa pag-abante, nilalaktawan ang napunang RST field. Shift+Tab: naunang field.

**Pinaikling numero.** Kapag naka-on ang **Numeri abbreviati** (Pinaikling numero) (default, kabanata 15), sa serial number maaari mong isulat ang N = 9, T o O = 0, A = 1: ang «1TN» ay nagiging 109 habang nagta-type. Mga numero ang itinatala ng log.

### Enter: ESM o estilong CT/QARTest

Pinipili ito sa **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Mga setting › Radyo, keyer at audio… › Enter key). Default ang ESM.

Para buksan at isara ito habang nag-ooperate, may button na **ESM** katabi ng RUN: berde = naka-on. Kapag naka-on ang ESM, may border ang mga F button na ipapadala sa susunod na Enter. Gumagana sa CW, RTTY at phone.

**ESM (tulad ng N1MM)**, sa RUN:

| Sitwasyon | Ginagawa ng Enter |
|---|---|
| walang laman ang field ng call sign | F1 (CQ) |
| dupe na call sign | F6 (QSO B4) |
| kulang ang exchange | F5 + F2 (kanyang call sign at exchange) at focus sa susunod na field |
| nasagot mo na ang call sign na iyon at nasa exchange field na blangko pa ang cursor | F8 (AGN): humihiling na ulitin |
| kumpleto ang exchange | F3 (TU) at itinatala ang QSO |
| kumpleto ang exchange, pero itinama mo ang call sign pagkatapos sumagot | F5 + F3 (tamang call sign at TU) at itinatala ang QSO |

Sa S&P:

| Sitwasyon | Ginagawa ng Enter |
|---|---|
| walang laman ang field ng call sign | wala |
| kulang ang exchange | F4 (aking call sign) at focus sa susunod na field |
| kumpleto ang exchange | F2 (exchange) at itinatala |

Sa phone, ang F5 + F2 ay dalawang magkasunod na voice message, nakasara ang PTT.

**Estilong CT/QARTest**: itinatala ng Enter ang QSO kapag kumpleto ang exchange; Ins = kanyang call sign at exchange; + = F3 (TU) at itinatala.

Ang key na **Ins** ay nagpapadala ng «kanyang call sign + exchange» kahit sa ESM mode.

### Mga pagsuri bago itala

Bago itala, sinusuri ng programa ang mga field:

| Field | Pagsuri |
|---|---|
| Locator | 6 na karakter (o 8; 4 kung saan pinapayagan ng regulasyon), wasto |
| Square na 4 na karakter | wasto (hal. JN61) |
| Serial number | mga numero lamang, hanggang 5 |
| CQ zone | 1–40 |
| ITU zone | 1–90 |
| Field na may listahan | ang halaga ay nasa pinapayagang listahan (mga probinsya, estado, seksyon…) |

Sa mga contest ng UBA (UBA DX, PSK63, Spring, ON Contest), hindi humaharang ang isang **seksyon ng UBA na wala sa listahan**: naitatala ang QSO gaya ng pagkakasulat at lumalabas sa ilalim ng mga field ang «⚠ sezione … non in elenco — accettata come scritta» (seksyon … wala sa listahan — tinanggap gaya ng pagkakasulat); napupunta rin ang QSO sa mga QSO na susuriin muli (File › Verifica del regolamento). Nasa listahan ang «XXX» (hindi miyembro): walang babala, pero sa UBA DX hindi ito binibilang na multiplier. Ang mga espesyal na callsign ng Belgium (OR, OS, OQ, OP0…) ay binibilang na hiwalay na prefix, kinukuwenta gaya ng sa WPX (OR50UBA → OR50, OS0S → OS0).

Kapag may field na mali, hindi naitatala ang QSO: sinasabi ng mensahe kung ano ang mali at napupunta ang focus sa field. Ang **Ctrl+Enter** ay nagtatala pa rin.

Pagkatapos ay may mga **malambot na babala**, ang pinakamadalas na mali sa pagsuri ng mga log:

- call sign na wala sa mga database, may mga kahawig na naroon («forse …», baka …);
- locator na iba sa kilala para sa callsign na iyon (sa labas ng mga VHF contest; para sa VHF tingnan sa ibaba);
- serial number na mas mataas nang malaki kaysa sa mga natanggap sa huling dalawang oras (kailangan ng hindi bababa sa 10 QSO).

- IOTA: reference na wala sa listahan, ng ibang bansang DXCC kaysa sa callsign, o iba sa lumalabas para sa callsign na iyon (mula sa log, sa call history, sa isang spot ng cluster o sa bansa).

Sa unang Enter lumalabas ang babala (dilaw, may «Invio di nuovo per registrare», ibig sabihin Enter muli para itala); sa ikalawang Enter, naitatala ang QSO.

**Mga VHF contest: locator na kukumpirmahin.** Sa mga contest na may palitan ng locator (mula 50 MHz pataas), kung hindi tugma ang natanggap na locator sa nasa naunang QSO sa parehong istasyon sa log na ito, sa call history o sa mga database (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), may lalabas na maikling tanong bago itala, halimbawa «JN61FW atteso (call history): registro JN61FX?» (inaasahan ang JN61FW (call history): itatala ang JN61FX?). **Enter** = Oo, naitatala ang QSO gamit ang isinulat na locator; **Esc** = Hindi, babalik sa field ng locator para itama ito. Kung kilala ang istasyon sa ilang square at isa sa mga iyon ang isinulat na locator, walang itinatanong. Ang mga hindi karaniwang distansya ay hindi binababalaan habang may trapiko, sa pagsusuri lamang ng patakaran.

### IOTA: grupo at multiplier sa kabilang mode

Sa mga contest na may field na IOTA (RSGB IOTA):

- kapag may reference ang field, sa unang hanay sa ilalim ng mga field ay lumalabas ang **riferimento · nome del gruppo** (reference · pangalan ng grupo) (hal. «EU-017 · Eolie (Aeolian) Islands»); kailangan ang listahan ng IOTA sa folder na `dati` (kabanata 2);
- kapag naisulat na ang callsign, kusang napupunan ang walang lamang field na IOTA ng inaasahang reference: una ang mula sa log ng contest, saka ang call history, saka ang huling spot ng cluster na may reference sa komento, at sa huli ang bansang DXCC kung tumutugma ito sa iisang grupo ng IOTA (hal. G = EU-005). Kung itatama mo ito, ang iyo ang mananatili;
- dilaw ang mga babala: reference na hindi umiiral, ng ibang bansang DXCC, iba sa inaasahan;
- sa mga contest kung saan ang parehong multiplier ay binibilang ayon sa banda **at ayon sa mode** (IOTA: CW at SSB), kung nakuha ang reference sa isang mode pero hindi sa kabila, lalabas halimbawa ang «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (nakuha ang IOTA EU-005 sa CW sa 20 m, kulang sa SSB): ito ang sandali para humingi ng QSY sa phone, o tandaan ito kapag lumipat ang istasyon sa SSB.

### Mga utos sa field ng call sign

Isulat at pindutin ang Enter:

| Isulat | Mangyayari |
|---|---|
| isang frequency sa kHz (hal. `14025.3`) | QSY sa frequency na iyon |
| isang frequency na mas mababa sa 1000 (hal. `025.3`) | QSY sa parehong banda: pinananatili ang kasalukuyang MHz |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | pagpapalit ng mode |

### Mga dupe, multiplier at iskor

Kusang kinukuwenta muli ang iskor sa bawat QSO, pagbabago o pagbura. Nananatili sa log ang mga dupe na may «(dupe)» at walang halaga.

**Mga istasyong /MM sa CQ WW (CW, SSB at RTTY).** Walang bansa ang mga maritime mobile: binibilang lamang sila bilang multiplier ng zone, hindi kailanman bilang bansa, nang walang babala. Ang zone ay ang natatanggap mo (hindi iminumungkahi ang zone ng home callsign at hindi ito ikinukumpara sa cty.dat); ang mga puntos ay binibilang mula sa kontinente ng zone na iyon (ang I2XYZ/MM sa zone 15 ay may halagang 1 puntos para sa isang Italyano, hindi sero gaya ng parehong bansa). Ang mga zone na nasa pagitan ng dalawang kontinente (20, 28, 40) at isang /MM na walang zone ay binibilang na ibang kontinente. Sa WPX, hindi binabago ng /MM ang prefix. Ang ipinapadalang serial number ay ang pinakamataas na naipadala na + 1, kaya hindi ito umuulit matapos ang pagbura. Kung tuloy-tuloy ito o nagsisimula sa 001 sa bawat banda ay itinatakda ng patakaran ng contest (IARU R1 VHF/UHF/µW at halos lahat ng VHF contest na may km: bawat banda; Field Day di Ferragosto: tuloy-tuloy): makikita ang pagpili sa **Impostazioni › Dati e categoria di questo contest** (Mga setting › Datos at kategorya ng contest na ito), linyang «Progressivo» (serial number).

### Pagtatama ng log

| Aksyon | Paano |
|---|---|
| Baguhin ang isang QSO | double-click sa hanay, o **Modifica › Modifica QSO selezionato (o l'ultimo)** (Edit › Baguhin ang napiling QSO (o ang huli)) |
| Burahin ang isang QSO | Del sa hanay, o **Modifica › Cancella QSO selezionato** (Edit › Burahin ang napiling QSO) |
| I-undo ang huling pagbabago | **Ctrl+Shift+Z**, o **Modifica › Annulla ultima modifica al log** (Edit › I-undo ang huling pagbabago sa log) |
| Burahin ang linya ng pagpasok | **Alt+W** |

Ang window na **Modifica QSO** (Baguhin ang QSO):

| Kahon | Ginagawa |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) | oras ng QSO |
| Frequenza (kHz) | kinukuwenta muli ang banda mula sa frequency |
| Modo | mode ng QSO |
| Nominativo | |
| Ricevuto: RST, Ricevuto: Locatore, … | isang kahon para sa bawat bahagi ng exchange ng contest (tulad ng magkakahiwalay na field ng ADIF: RST_RCVD, SRX, GRIDSQUARE…); kung may sobrang halaga ang QSO, lumalabas ang **Ricevuto: altro** (Natanggap: iba pa) |
| RST inviato | kung papalitan mo ito at hindi gagalawin ang ipinadalang exchange, naa-update din ang exchange (RST_SENT sa ADIF) |
| Progressivo inviato | kung babaguhin mo ang numero at hindi gagalawin ang ipinadalang exchange, maa-update din ang exchange |
| Scambio inviato | gaya ng lumalabas sa Cabrillo (hal. 599 015) |

Kopya ang binabago: nagbabago lamang ang QSO sa log kapag OK. Ang undo ay para sa mga entry, pagbabago at pagbura mula nang buksan ang log. **Non contare (X-QSO)** (Huwag bilangin): ang checkbox sa edit window (right-click sa hilera), o ang item sa menu na Modifica, ay nagpapanatili ng QSO sa log na may 0 puntos at walang multiplier; ipinapakita ng hilera ang «(non conta)» at sa Cabrillo ito ay lumalabas bilang `X-QSO:`, kaya hindi magiging «wala sa log» ang kausap na istasyon. Maaaring kontakin muli ang istasyon. Hindi rin binibilang ang mga linyang `X-QSO:` ng na-import na Cabrillo. Sa mga EDI file, na walang X-QSO, lumalabas ang QSO na may 0 puntos.

### Mga oras ng aktibidad at mga pahinga (Ctrl+O)

Maraming regulasyon ang naglilimita sa mga oras ng aktibidad ng iisang operator: CQ WPX 36 na oras sa 48, WAE 36 sa 48, ARRL 10 m 36 sa 48, Sweepstakes 24 sa 30 (lahat ng istasyon), ARRL RTTY Roundup 24 sa 30 na may hanggang dalawang pahinga, NAQP 10 sa 12, IOTA 12 sa 24 sa kategoryang 12 oras, CQ WW at WPX «Classic» 24 sa 48, VHF «6 na oras» sa hanggang dalawang panahon. Walang limitasyon ang CQ WW, ARRL DX at IARU HF. Ipinapakita ng **Visualizza › Ore di attività e pause** (View › Mga oras ng aktibidad at mga pahinga) (Ctrl+O), para sa kategoryang pinili sa *Dati e categoria di questo contest* (Datos at kategorya ng contest na ito):

- ang mga patakaran: pinakamaraming oras, pinakamaikling pahinga, pinakamaraming bilang ng pahinga o panahon, patakaran ng 10 minuto at mga pagpapalit ng banda bawat oras sa multi, kasama ang pinagmulan sa regulasyon (ang mga limitasyong hindi pa kumpirmado ay minarkahang pansamantala);
- nang malaki ang mga oras na nagamit, ang mga natitira (berde, kahel kapag kulang sa 30 minuto, pula kapag ubos na), ang kasalukuyang pahinga at kung gaano pang pahinga ang kailangan mong gawin hanggang sa katapusan;
- ang timeline ng contest: aktibidad sa asul, mga balidong pahinga sa berde, mga puwang na masyadong maikli (na binibilang na aktibidad) sa kahel, mga idineklarang pahinga sa itaas ng bar, «ngayon» sa pula;
- ang listahan ng mga bahaging walang QSO, kasama ang mga binibilang na pahinga at ang mga hindi;
- ang mga payo: anong oras mauubos ang mga oras kung tuloy-tuloy kang mag-o-operate, ilang pahinga pa ang natitira, ang mga oras ng araw na may pinakakaunting QSO sa ngayon (ang pinakamainam para huminto).

**Paano binibilang.** Gaya ng ginagawa ng mga log checker, ang bawat minutong may kahit isang QSO (o isang QTC sa WAE) ay aktibidad; ang sunud-sunod na minutong walang QSO ay balidong pahinga lamang kung umabot sa pinakamaikling tagal, kung hindi ay binibilang itong aktibidad. Kaya mag-iwan ng isang minutong higit sa pinakamababa sa pagitan ng dalawang QSO: para sa pahingang 60 minuto, mula sa isang QSO nang 12:00 ang susunod ay 13:01 o pagkatapos (ang 12:00 → 13:00 ay nag-iiwan lamang ng 59 na bakanteng minuto). Ang oras bago ang unang QSO at pagkatapos ng huli ay pahinga; sa Stew Perry, binibilang ding aktibidad ang mga minutong iyon kung mas maikli sa 30 minuto ang puwang. Sa ARRL RTTY Roundup, ang dalawang pinakamahabang pahinga lamang ang binibilang. Kung lumampas ka sa limitasyon, sasabihin ng programa kung mula anong oras at ilang QSO ang maaaring hindi mabilang (maraming regulasyon ang bumibilang lamang ng mga unang oras). Babala lamang ito: maaari kang magpatuloy sa pagtatala at nananatili sa log at sa iskor ang mga sobrang QSO (pati sa Sweepstakes, 24 na oras sa 30): ang log checker ang magpapasya.

**Classic na iskor.** Kung may overlay na CLASSIC sa kategorya (CQ WW, CQ WPX), lumalabas sa ilalim ng iskor ang «Classic (prime 24 h di attività)» (Classic, unang 24 na oras ng aktibidad) kasama ang iskor ng unang 24 na oras lamang ng aktibidad, binibilang gaya ng nasa itaas na may mga pahingang hindi bababa sa 60 minuto: sinasabi ng patakaran na kung higit doon ang nasa log, ang unang 24 lamang ang binibilang. Kung nalampasan mo ang mga ito, sinasabi ng linya kung mula anong oras hindi na binibilang ang mga QSO para sa Classic; ang karaniwang iskor ay nananatiling sa buong log. Ang parehong linya ay nasa buod at sa pagsusuri ng patakaran.

**FT4 Field Day, mga kategoryang 12 oras.** Sa «Panahon» piliin ang 12-HOURS: ang programa mismo ang bumibilang sa 12 oras ng UTC na may pinakamaraming puntos, kahit hindi magkakasunod; sa tabi ng iskor ay mababasa halimbawa ang «(12/20 h)».

**Mga idineklarang pahinga.** Minamarkahan ng «Inizio pausa» (Simula ng pahinga) at «Fine pausa» (Katapusan ng pahinga) ang pahingang ginagawa mo; ang «Aggiungi pausa…» (Magdagdag ng pahinga…) ay nagsusulat ng isa nang mano-mano (`gg/mm hh:mm - gg/mm hh:mm`, o `hh:mm - hh:mm` lamang, na may tala pagkatapos ng semicolon). Sasabihin ng programa kung balido ito, kung masyadong maikli o kung may QSO sa loob. Laging ang mga minutong walang QSO sa log ang binibilang: ang pagdedeklara ng pahinga ay para masubaybayan ito. Ang simula ng contest ay kinukuha mula sa regulasyon at sa unang QSO; sa «Cambia inizio…» (Palitan ang simula…) ikaw ang pipili nito. **Mga pagsubok na QSO.** Sa oras ng simula, kung may kaunting QSO sa log (hindi hihigit sa 30) na ginawa sa nakaraang tatlong oras, itinatanong ng programa kung ia-archive ang mga ito at magsisimula muli sa 001; ang buong kopya ng log ay nananatili sa folder ng mga log, sa file na `.prova-….yalog`. Hindi kinukuha ng window ang focus, kaya makapagpapatuloy kang mag-type. Kung walang oras sa regulasyon, lilitaw lamang ang tanong matapos mo itong piliin sa «Cambia inizio…».

**CQ Bande Basse Italia, 160 m.** Pinapayagan ng patakaran ang hanggang 10 minuto mula sa unang QSO sa 160, pagkatapos ay 10 minutong pahinga; isinasara ng QSO sa ibang banda ang sesyon. Katabi ng orasan ang countdown («160 m: hanggang 18:42» o «160 m: pahinga hanggang 18:53»), na may babala 2 minuto bago matapos. Maaaring i-log ang QSO habang nakapahinga, pero magbababala ang programa. Isinusulat sa ikatlong field ang natanggap na numerong MDXC: 10 puntos ito (20 para sa IQ at IY).

Kapag 30 at 10 minuto na lang ng aktibidad ang natitira, at kapag naubos na, may lumalabas na babala sa bar sa ibaba (pinapatay ito sa parehong window).

**Orasan.** Sa pagbukas, humihingi ang programa ng oras sa isang NTP server (pool.ntp.org, pagkatapos time.google.com) at nagbababala kung mali ang orasan ng PC nang higit sa 2 segundo, at sinasabi kung gaano: dapat itong itama sa Windows bago ang contest, dahil galing sa PC ang mga oras ng mga QSO. Hindi binabago ang oras ng PC. Pinapatay ang pagsusuri, o inuulit kaagad, sa window ng mga oras ng aktibidad; kung walang network o sarado ang UDP port 123, walang nangyayari.

### Pagsusuri ng patakaran at mga QSO na susuriin muli

Sinusuri ng **File › Verifica del regolamento** (File › Pagsusuri ng patakaran) ang log bago ipadala: kategorya, power na ipinadala sa exchange na lampas sa maximum ng kategorya (ARRL DX mula sa labas ng W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)»), mga QSO na hindi pinapayagan o nasa labas ng segment, mga oras ng aktibidad at mga pahinga, Classic na iskor kung idineklara, ang patakarang 10 minuto at mga pagpapalit ng banda sa multi, mga serial number na hindi tumataas, saan at kailan ipapadala ang log. Sa ilalim ay ang listahan ng **QSO da rivedere** (mga QSO na susuriin muli), isa bawat linya kasama ang dahilan:

- callsign na wala sa MASTER.SCP (para sa /P, /MM at mga katulad, binibilang din ang home callsign): «unico, non in MASTER.SCP» (natatangi, wala sa MASTER.SCP) kung isang beses mo lamang itong nakontak, kung hindi ay ilang beses;
- kung walang naka-load na MASTER.SCP, lahat ng natatanging callsign;
- CQ o ITU zone na iba sa inaasahan: mula sa call history, o mula sa cty.dat sa mga bansang may iisang zone (para sa USA, Canada, Asiatic Russia, Australia, Brazil at iba pang bansang may maraming zone, mula sa call history lamang). Hindi ikinukumpara ang mga /MM ng CQ WW.
- mga VHF contest: distansyang lampas sa kapani-paniwalang maximum para sa banda at mode, «spesso un locatore copiato male» (madalas ay maling nakopyang locator). Mga maximum sa phone at CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 at 9 cm 1000, 6 at 3 cm 900, 24 GHz 600, millimeter wave 400–200; sa FT8/FT4 at meteor scatter (MSK144, JT6M, FSK441) medyo mas mataas (2 m: 2500 at 2400 km). Hindi sinusuri ang 6 m (Es, F2).
- ARRL 160 m: seksyon ng ARRL/RAC na hindi tugma sa area ng callsign (hal. W1ABC na nagpapadala ng STX; KH6 = PAC, KL7 = AK, KP4 = PR o VI, VE3 = ONE/ONN/ONS/GH). Habang may QSO, lumalabas ang parehong babala sa ilalim ng mga field («— accettata come scritta», tinanggap gaya ng pagkakasulat) at naitatala ang QSO gaya ng dati: sa USA maaaring mag-operate sa labas ng sariling area, ang portable na «W1ABC/5» ay para sa area 5.
- halagang tinanggap kahit wala sa listahan (hal. «sezione QQQ non in elenco» sa mga contest ng UBA, o isang powiat ng SP DX RTTY na wala sa opisyal na listahan).
- zone, probinsya, seksyon ng club, isla o locator na iba sa ipinadala ng parehong istasyon sa ibang mga QSO: «Zona 04, sa ibang mga QSO 05»;
- call sign na minsan lang nakontak at halos kapareho ng isang nakontak nang ilang beses: «katulad ng K5ZD, nakontak nang 3 beses».

**ARRL 10 m, halong exchange.** Ang W/VE at XE (pati KH6 at KL7) ay nagpapadala ng state o province, ang mga DX ay serial number. Kung nagpadala ang isang DX ng code o ang isang W/VE/XE ng numero, naitatala ang QSO gaya ng pagkakasulat, na may babala sa ilalim ng mga field («… — accettato come scritto», tinanggap gaya ng pagkakasulat) na hindi humaharang; sinasabi ng pagsusuri ng patakaran kung ilan ang mga ito. May halaga ang QSO na mga puntos nito; ang numero sa halip na state ay hindi nagbibigay ng multiplier, samantalang para sa isang DX ang multiplier ay galing pa rin sa callsign.

Ang **double click** sa isang linya ay nagbubukas ng **Modifica QSO** (Baguhin ang QSO); pagkatapos ng OK, naa-update ang listahan. Nananatili ang mga tamang callsign: ang listahan ay para muling suriin ang mga ito, wala itong binubura.

Sa WAE, sumusunod ang listahan ng **QTC da rivedere** (mga QTC na susuriin muli), isang linya bawat serye: oras na nasa labas ng panahon ng contest; callsign sa isang natanggap na linya na wala sa MASTER.SCP (kung naka-load); hindi kumpletong serye (mas kaunting linya kaysa sa idineklara sa «n/m») o linyang walang oras, callsign o numero; numero ng sariling serye na nalaktawan, inulit o paurong, at serye mula sa parehong istasyon na dalawang beses natanggap; higit sa 10 QTC sa parehong istasyon; QSO na iniulat sa istasyon mismo; QTC sa direksyong hindi pinapayagan (EU-EU, o DX-DX sa CW/SSB).

## 6. Mga macro F1–F12

Ang mga key na F1–F12 (o ang mga button sa kanan ng linya ng pagpasok) ay nagpapadala ng macro ng kasalukuyang mode: CW, RTTY (pati PSK at iba pang digital mode) o ang voice message sa SSB, FM at AM. Lumalabas sa button ang label ng macro.

**Right-click sa isang button**: bumubukas ang **Macro e messaggi vocali** (Mga macro at voice message) mismo sa field ng key at mode na iyon.

### Mga default na macro

| Key | CW | RTTY | SSB (label) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call |
| F5 | `!` | `!` | Suo call |
| F6 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F7 | `?` | `AGN?` | ? |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

### Mga variable

| Variable | Nagiging |
|---|---|
| `*` o `{MYCALL}` | ang iyong call sign |
| `!` o `{CALL}` | ang call sign sa field |
| `#` o `{NR}` | ang serial number na ipapadala (3 digit) |
| `{EXCH}` | ang exchange na ipapadala ayon sa contest |
| `{LOC}` | ang iyong locator |
| `{WIPE}` | hindi nagpapadala: binubura ang linya ng pagpasok |
| `{SPOT}` | hindi nagpapadala: ipinapadala sa cluster ang spot ng call sign sa field sa kasalukuyang frequency |
| `{LOG}` | itinatala ang QSO pagkatapos ng mensahe, sa CW, RTTY at phone. Kapag kulang ang exchange, hindi nagta-transmit at nagbababala; kapag blangko ang call sign field, mensahe lang ang ipinapadala |
| `<` at `>` (CW lamang) | bilis na +2 o −2 WPM mula sa puntong iyon; sa dulo ng mensahe bumabalik ang dating bilis |
| `{CR}` (RTTY lamang) | bagong linya sa puntong iyon |

Sa CW, ang 599 ay laging nagiging 5NN; sa serial number, pinaiikli ang mga zero at siyam ayon sa **Numeri tagliati in CW** (Pinaikling numero sa CW, kabanata 15). Ang mga zone at iba pang field ay laging nananatiling digit: sa CQ WW ipinapadala ang «5NN 15», kahit kapareho ng numero ng zone ang serial number ng QSO. Sa ARRL DX mula sa labas ng W/VE, ipinapadala ang power nang eksakto gaya ng pagkakasulat mo sa *Potenza (W)* (Power (W)) ng datos ng istasyon («5NN 100», «5NN 1000»): walang awtomatikong 1K o KW at walang pinaikling numero; kung mas gusto mo ang «KW» o «1TT», isulat ang mga ito sa mga macro.

Walang `{LOG}` ang mga default na macro: para gamitin ito, isulat sa dulo ng mensahe ng pagbati, halimbawa F3 = `TU * {LOG}`. Kahit naka-on ang ESM, isang beses lang itinatala ang QSO.

### Awtomatikong bagong linya sa RTTY

Sa seksyong RTTY ng window ng mga macro ay may **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Awtomatikong bagong linya — Bagong linya bago at pagkatapos ng bawat RTTY macro, inirerekomenda), naka-on bilang default. Bawat macro ay nagsisimula sa bagong linya at nagtatapos sa bagong linya, tulad ng sa MMTTY at sa mga contest program: nakikita ng tumatanggap ang bawat palitan sa sarili nitong linya. Kapag naka-off, teksto lamang ang ipinapadala na sinusundan ng isang espasyo.

### Pag-import ng mga macro ng N1MM

Ang **File › Importa › Macro N1MM (.mc)…** (File › I-import › Mga macro ng N1MM…) ay nagbabasa ng isa o higit pang `.mc` na file. Ginagamit ang mga key na F1–F12 ng unang seksyon (RUN); hindi binabasa ang mga S&P macro na kasunod. Ganito tinutukoy ang grupo: file na may WAV o «SSB» sa pangalan → mga voice message; «Digi» o «RTTY» sa pangalan, o `{TX}` sa teksto → RTTY; kung hindi ay CW. Kino-convert ang mga variable ng N1MM (`{SENTRST}` → 599, `#` → `{NR}`); inaalis ang mga hindi kilala ng YA-CONTEST.

## 7. CW

### Pagpapadala

Pinipili ang keyer sa **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Mga setting › Radyo, keyer at audio › CW keying):

| Pagpipilian | Paano nagpapadala |
|---|---|
| none | walang keyer |
| winkeyer | WinKeyer sa napiling port; ang bilis, weight at mga oras ng PTT ay galing sa YA-CONTEST |
| dtr / rts | linyang DTR o RTS ng isang serial port (pati ang mismong port ng CAT, gamit ang panloob na tulay) |
| audio | CW tone papunta sa audio input ng radyo, na nananatili sa USB/AM/FM |
| cat | ang radyo ang bumubuo ng CW sa pamamagitan ng CAT, kung pinapayagan ng Hamlib |

Sa DTR/RTS, kung ginagamit ng PTT ang parehong linya ng keyer, hindi gumagamit ng hiwalay na PTT.

**Bilis.** PgUp / PgDn: ±2 WPM, agad din sa keyer (mula 10 hanggang 60 WPM). Nananatiling naka-save ang bilis. Sa mga macro, binabago ito ng `<` at `>` para sa isang bahagi.

**CW sa pamamagitan ng CAT.** Ipinapadala rin sa keyer ng radyo ang bilis ng YA-CONTEST, kung tinatanggap nito ang command; kung hindi, mananatili ang nakatakda sa radyo. Buong salita lang ang ipinapadala ng mga **Yaesu** (hal. FTDX10, FT-891): ang tina-type mo sa CW keyboard ay lumalabas sa pagpindot ng space o pagkatapos ng maikling paghinto, at hinihintay ng bawat salita na matapos ang nauna. Tumatanggap din ng paisa-isang titik ang mga Icom, Kenwood at Elecraft. Sa **CW keyboard sa pamamagitan ng CAT** (Mga setting › Radyo, keyer at audio) pinipili kung: awtomatiko, bawat titik, buong salita. Kung may hindi gumagana, i-on ang **Detalyadong log**: sinasabi ng file na `dettaglio.log` sa folder na diagnosi kung ano ang lumabas, kailan at anong error ang nangyari.

**Weight.** **Peso del CW** (Weight ng CW): 50 = normal (dash = 3 dot), mas mataas = mas mabibigat na tanda, mula 25 hanggang 75. Para sa DTR/RTS, WinKeyer at audio.

Agad na pinahihinto ng **Esc** ang pagpapadala, nasaan man ang focus.

Lumalabas ang naipadalang teksto nang pula sa panel na **Testo ricevuto** (Natanggap na teksto), sa bagong linya, **karakter por karakter habang lumalabas** (gamit ang WinKeyer at ang keyer sa DTR/RTS; sa CW sa pamamagitan ng CAT, lahat sa simula), kapag nakikita ang panel (CW na naka-on ang decoder). Kung pahintuin mo gamit ang **Esc**, makikita mo kung hanggang saan ito umabot.

### CW keyboard (Ctrl+K o Alt+K)

Sa CW lamang. Ang **Ctrl+K** o **Alt+K** ay nagbubukas ng maliit na window na **Tastiera CW** (CW keyboard):

- sa pagbukas, isinasara ang PTT (matapos suriin ang multi-operator at amplifier);
- bawat karakter na isinusulat mo ay agad na lumalabas (sa CW sa pamamagitan ng CAT ng mga Yaesu, bawat salita); hindi binabawi ng pagbura ang naipadala na;
- ang **Enter**, o muling **Ctrl+K** / **Alt+K**, ay nagsasara ng maliit na window pagkatapos ng huling karakter sa pila at binubuksan ang PTT;
- agad na pinahihinto ng **Esc** ang pagpapadala at isinasara, kahit habang hinihintay ang huling salita;
- lumalabas nang pula ang naipadalang teksto sa Testo ricevuto (Natanggap na teksto), habang lumalabas.

Sa RTTY, inililipat naman ng **Ctrl+K** / **Alt+K** ang cursor sa kahon ng malayang teksto (tingnan ang kabanata ng RTTY).

Kailangan ng naka-configure na CW keyer; sa ibang mode sinasabi ng programa ang «Tastiera CW: passa prima in CW» (CW keyboard: lumipat muna sa CW).

### Pagtanggap: decoder at waterfall

Kapag naka-on ang **Decodificatore CW** (CW decoder) (default) sa CW mode, ipinapakita ng panel na **Testo ricevuto** (Natanggap na teksto) ang tekstong na-decode mula sa audio input ng radyo, at sa itaas nito ang **pahalang na waterfall**. Galing ang decoder sa CWKey ni IZ0JNY.

- Hinuhuli ng decoder ang signal sa loob ng CW filter na nabasa mula sa radyo (kung hindi ito ibinibigay ng radyo, ang nakasulat sa **Filtro CW della radio** (CW filter ng radyo), default 500 Hz) sa paligid ng **Pitch CW** (CW pitch, default 600 Hz) at sinusundan ito.
- Ang **DeepCW** (neural network ni e04, inilipat ni IZ0JNY) ay mas mahusay na nakakakuha ng mahihina at may QSB na signal, na may mga 2 segundong antala sa teksto; ang bilis at pagka-lock ay nananatili sa klasikong decoder. Wala ito sa package para sa Windows 7.
- Sinasabi ng status line ng panel ang bilis (may «~» habang hindi pa naka-lock), ang na-decode na frequency, pitch, SNR at kung aktibo ang DeepCW.

**Ang CW waterfall.** Dumadaloy ang oras mula kaliwa pakanan (nasa kanan ang kasalukuyan), patayo ang frequency. Naka-highlight ang banda ng na-decode na signal at sa ilalim nito lumalabas ang mga na-decode na titik, nakahanay sa mga tanda.

| Mouse | Epekto |
|---|---|
| click sa isang trace | kapag nakakonekta ang radyo, lilipat ang radyo sa signal para tumapat ito sa pitch (zero beat); kung walang radyo, lilipat ang decoder sa frequency na iyon |
| right click sa isang trace | split: lilipat ang transmit frequency sa na-click na signal, mananatili ang reception kung nasaan ito; right click sa linya ng pitch = split off |
| scroll wheel | nakikitang segundo (mula 3 hanggang 20): mas kaunting segundo = mas mabilis na pag-scroll at mas malapad na tanda |
| Ctrl + scroll wheel | intensity |
| Shift + scroll wheel | puti ng malalakas na signal: sa 0, humihinto ang iskala sa berde |

Pinipili ng drop-down na menu sa pamagat ng panel ang nakikitang segundo: 3, 5, 8, 10, 15, 20 s (default 10); nananatili ang pinili.

Hindi ipinapakita ng na-decode na teksto ang oras; kasama ang mga oras na UTC, napupunta ito sa file na `log/decodifica_AAAAMMGG.txt`.

**Mga callsign mula sa decoder.** Binabasa ng programa ang na-decode na teksto at kinukuha ang callsign kahit dumating itong «magkakadikit», gaya ng nangyayari sa totoong mga signal: sa «CQCQW3RJ W3R J W3RJ» inihihiwalay nito ang CQ na nakadikit sa unahan, pinagdudugtong ang mga putol na bahagi («W3R J» → W3RJ) at pinananatili ang anyong pinakamaraming beses naulit. Tinatanggap ang callsign kung dumating ito nang dalawang beses o pagkatapos ng CQ, TEST, DE o QRZ; kinukumpirma ito ng MASTER.SCP, ng call history at ng log (ang hindi kilala ng mga database ay dapat parehong naulit at pagkatapos ng CQ). Kapag nakilala ito, nagiging **berde** ang callsign sa natanggap na teksto (ang pag-click sa «CQCQW3RJ» ay naglalagay ng W3RJ sa field), sa ilalim ng field at sa itaas ng check partial ay lumalabas ang **«Dal decodificatore: W3RJ (CQ)»** (Mula sa decoder; click = sa field) at sa band map ay may lalabas na spot na **SKM** sa frequency nito. Sa **S&P**, kung walang laman ang field ng callsign, kusang napupunta roon ang callsign (kahong **Nominativo dal decodificatore** (Callsign mula sa decoder), naka-on bilang default; hindi kailanman para sa dupe); sa **RUN** hindi ginagalaw ang field: sapat ang isang click. Pagkatapos ng QSY na higit sa 150 Hz, nagsisimula muli mula sa umpisa.

**Audio skimmer (passband ng receiver).** Kapag naka-on ang kahon (default), napupunta rin ang parehong audio ng radyo sa isang skimmer na sabay-sabay na nagde-decode ng **lahat ng CW sa loob ng filter** (tono mula 200 hanggang 3200 Hz, hanggang 8 signal, nauuna ang pinakamalakas, kahit 70 Hz lang ang pagitan), hindi lang ang nasa pitch. Ang mga callsign na tumatawag ng **CQ o TEST** (hal. «CQ IZ0JNY», «TEST IZ0JNY») o umuulit ay napupunta sa band map bilang spot na **SKM** (mapusyaw na asul na rombo, «SKM nn wpm»), sa totoong frequency: dial + (tono − pitch), baligtad sa CW-R. Para makakita ng mas marami, mainam ang malapad na filter (2,4–3 kHz): 600 Hz ang default na nakalaang filter sa CW, at mapapalapad ito gamit ang Ctrl+Shift+F o sa mga setting (kabanata 10); habang nagta-transmit hindi nakikinig ang skimmer at nagsisimula itong muli sa bawat QSY. Sinasabi ng status line ng panel kung ilang channel ang bukas at ilang spot na ang naibigay. Mahusay nitong nakakayanan ang malilinis na signal mula mga 5 dB sa itaas ng ingay sa 500 Hz (mga 10 dB sa sarili nitong channel na 31 Hz), kahit sa 38 WPM; kapag may QRM, malakas na QSB o hindi pantay na manual na pag-key, maaari itong mawalan o magkamali ng mga character, kaya ang umuulit o sumusunod sa CQ/TEST lang ang tinatanggap.

**Decoding na ginagabayan ng MASTER.SCP at call history.** Kapag naka-on ang kahon (default; Impostazioni › Radio, keyer e audio, para sa CW at RTTY), ikinukumpara ang mga callsign ng decoder at ng mga skimmer sa mga inaasahang maririnig: MASTER.SCP/Master.dta, call history, mga callsign na nasa log na at ang nasa band map (mas mabigat ang huling dalawa). Isinasaalang-alang ng paghahambing ang mga karaniwang mali ng mode: sa CW, mga tuldok at guhit na napagpalit, nawala o sobra (E↔T, S↔H, H↔5), isang sobrang E o T sa unahan o hulihan, isang karakter na nahati o dalawang nagdikit (W → AT), isang hindi nakilalang karakter «*»; sa RTTY, nawalang letters/figures shift (DLQABC → DL1ABC) at maling bit ng code; sa dalawa, mga salitang nagdikit dahil sa nawalang espasyo («DL1ABCTEST»). Pinagsasama ang ilang kopya ng parehong callsign na may iba-ibang mali. Ang mga patakaran: ang nabasang callsign na nasa isang listahan na ay **hindi binabago** maliban kung may mas matibay na ebidensya; ang may tamang anyo pero wala sa anumang listahan (isang **bagong istasyon**) ay nananatili, may **«?»**, at itinatama lamang kung ang kandidato ay nasa log na o nasa band map; ang tekstong hindi callsign («TDL1ABC», «W*WP») ay itinatama lamang kung malinaw na ang kandidato ang pinakamalamang. **Hindi kailanman isinusulat muli ang natanggap na teksto**: sa panel nananatili ang na-decode; ipinapakita ng mungkahing «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» ang nabasang teksto sa tabi; ang **hindi tiyak** na callsign ay lumalabas na may **«?»** at mas malabo, at sa S&P kusa itong napupunta sa field kung ilang beses itong dumating nang pareho nang walang pagtatama (bagong istasyon), hindi kailanman kung ito ay hindi tiyak na pagtatama; sa band map, ang hindi tiyak na SKM spot ay naka-italic na may «?» at «forse …» (marahil …, ang pinakamalamang na alternatibo), ang naitama ay may «letto …» (nabasa …) sa komento. Sa RTTY, ang mga callsign na tinawag pagkatapos ng CQ/TEST/DE/QRZ o inulit (pati sa loob ng mga salitang { } ng Repeat Match) ay hina-highlight at iminumungkahi gaya ng sa CW, pero hindi kusang napupuno ang field. Sa mga contest na nagbabawal ng database (hal. WRTC), ang mga callsign lamang sa log ang ginagamit. Mga sukat sa test bench (`YaBench calls`, synthetic na audio na may totoong callsign mula sa MASTER.SCP, isa sa bawat lima ang inalis sa listahan bilang bagong istasyon): mga tamang callsign sa CW mula 52 hanggang 55 % (58 % kasama ang band map), sa RTTY gamit ang DeepRTTY mula 66 hanggang 68 % (73 % kasama ang band map; sa −12 dB mula 24 hanggang 34 %, 48 % kasama ang band map), walang tamang callsign na napalitan ng mali at walang bagong istasyong nasira; mga detalye sa tools/bench/README.md.

## 8. RTTY

### Pagpapadala

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Mga setting › Radyo, keyer at audio › Pagpapadala ng RTTY):

| Pagpipilian | Paano nagpapadala |
|---|---|
| afsk | mga audio tone (mark at space) papunta sa radyo, mula sa sound card, sa LAN audio o sa TCI |
| fsk-dtr | FSK sa linyang DTR ng isang serial port |
| fsk-rts | FSK sa linyang RTS |
| fsk-uart | FSK mula sa isang serial port sa 45,45 baud |

Ang **Tono mark** (Mark tone, default 2125 Hz; para sa lumang radyo maaaring gamitin ang 1275) at **Shift** (default 170 Hz) ay para sa AFSK na pagpapadala at sa pagtanggap. Mababago rin ang mga ito mula sa column ng RTTY (sa ibaba, «Pagtanggap»). Hindi ibinibigay ng Hamlib ang mark tone ng radyo: sa FSK, isulat dito ang parehong halaga na nasa menu ng radyo.

**FSK sa DTR/RTS at pinagsasaluhang port.** Ang FSK port ay ang pinili sa **Porta FSK** (FSK port); kung walang laman, ang port ng PTT sa linya, kung wala ay ang port ng CW sa DTR/RTS (hal. isang interface sa COM2), kung wala ay ang port ng CAT. Sa ganitong paraan, maaaring nasa iisang port ang FSK, CW at PTT. Kung napili ang FSK pero hindi magagamit ang linya o port, **hindi nagpapadala** ang programa at sinasabi nito: kapag nasa RTTY ang radyo, mark lamang ang ibibigay ng AFSK audio.

**Ritardo PTT → RTTY** (Antala PTT → RTTY, default 150 ms): bago ang unang karakter. Sa AFSK, ipinapadala ang tono ng mark; sa FSK, nananatiling sarado ang PTT sa mark; nakaka-lock ang tumatanggap at hindi nawawala ang mga unang titik.

Lumalabas ang naipadalang teksto nang pula sa panel na **Testo ricevuto** (Natanggap na teksto), sa bagong linya, **habang lumalabas**: sa FSK, karakter por karakter gaya ng pagpapadala ng keyer; sa AFSK, sumusunod sa oras ng pagpapadala (mga antala ng PTT, tono ng mark, mga 165 ms bawat karakter sa 45,45 baud). Sa **Esc**, humihinto ang echo kung saan huminto ang pagpapadala. Sa file na `decodifica_AAAAMMGG.txt` minamarkahan itong `[TX]`.

### Malayang teksto sa RTTY

Sa ilalim ng natanggap na teksto, sa RTTY lamang, may kahong 2–3 linya para magsulat ng malayang teksto, tulad ng transmit window ng MMTTY (isa lang sa maliliit na screen):

| Key | Ginagawa |
|---|---|
| Enter, o ang pulang button na **TX** sa panel | ipinapadala ang isinulat na teksto (may bagong linya bago at pagkatapos, kung naka-on ang kahon ng RTTY macro) at inaalisan ng laman ang kahon |
| Shift+Enter | bagong linya sa loob ng kahon, nang hindi nagpapadala |
| Esc | inaalisan ng laman ang kahon |
| Ctrl+K, Alt+K | sa RTTY, inililipat ang cursor sa kahon |

**Magpadala habang nagta-type** (opsiyonal, window ng mga macro, seksyong RTTY): nagsasara ang PTT sa unang karakter at agad na lumalabas ang mga titik, nang hindi hinihintay ang Enter. Tinatapos ng **Enter** (o **TX**) pagkatapos ng huling titik, pinahihinto ng **Esc** ang lahat; pagkalipas ng 20 segundo nang walang pagta-type, kusang natatapos ang pagpapadala. Hindi binabawi ng pagbura ang naipadala na. Sa FSK, kapag hindi ka nagta-type, lumalabas ang mga idle na karakter na nagpapanatiling naka-lock sa tumatanggap; sa AFSK, grupo-grupong lumalabas ang teksto at walang tono sa mga paghinto.

### Pagtanggap

Sa RTTY, ipinapakita ng panel na **Testo ricevuto** (Natanggap na teksto) sa kaliwa ang teksto ng makinang IonoTTY ni OK2ZAW, at sa kanan ang isang **column** na may spectrum at **patayong waterfall**, ang **tuning cross**, ang mga setting ng RTTY, at ang mga kontrol sa **pag-tune ng radyo** (sa ilalim ng cross, o sa tabi nito kung mababa ang panel). Nasa pamagat ng panel ang status line.

| Kontrol | Ginagawa |
|---|---|
| status line | shift, gitna ng pares (kasama ang lihis ng AFC), SNR, naka-lock / naghahanap, baligtad, tonong hindi kasama |
| decoder: C (DeepRTTY) / A / B | aling decoder ang ipinapakita; nananatili ang pinili mula sa isang pagpapatakbo hanggang sa susunod (default C) |
| AFC | sinusundan ng decoder ang gitna ng pares sa loob ng ±60 Hz (naka-off: ±20 Hz). Naka-on bilang default |
| ATC | pinapantay ang dalawang tono: ang selective fading (isang tonong nawawala) ay hindi nagpapawala ng mga karakter. Naka-on bilang default |
| { } | naka-on o naka-off ang Repeat Match. Naka-on bilang default |
| mark / shift | mga tono sa Hz: i-type at kumpirmahin gamit ang Enter, o gamitin ang pataas/pababang arrow at ang scroll wheel (±5 Hz). Sumusunod sa mga ito ang decoder, waterfall, tuning cross at filter ng radyo |
| filter (hal. 250 Hz) | lapad na nabasa mula sa radyo; click = makitid / malapad |
| Altre… (Iba pa…) | binubuksan ang Impostazioni › Radio, keyer e audio (Mga setting › Radyo, keyer at audio) |

Agad na umiiral at nananatiling naka-save ang AFC, ATC, { }, mark at shift.

**Tuning cross.** Tulad ng XY scope ng MMTTY: gumuguhit ang mark ng pahalang na ellipse (M), at ang space ng patayong ellipse (S). Kapag tama ang tuning, tuwid ang dalawang ellipse at naka-krus; kung tumatagilid at umiikli ang mga ito, wala sa tamang tuning ang signal; kung nawawala ang isa, iba ang shift o wala ang tonong iyon. Ginagamit ng cross ang mga itinakdang tono, hindi ang mga sinusundan ng AFC, kaya nakikita kung gaano pa kalayo ang kulang.

**Pag-tune ng radyo.** Para sa gumagamit ng radyo nang malayuan at walang tuning knob sa harap niya: inililipat ng **−** at **+** ang radyo nang 1 kHz, 100 Hz o 10 Hz (tuloy-tuloy habang nakapindot), at ng mouse wheel sa ibabaw ng panel nang 10 Hz (100 Hz kapag may Shift); ang pagtanggap lang ang inililipat ng hanay na RIT, nang 10 Hz, at ibinabalik ito sa zero ng isang click sa «RIT». Inililipat ng **Centra** (Igitna) ang radyo hanggang tumapat sa mga itinakdang tono ang RTTY signal na naka-lock. Sa lahat ng mode, gumagana rin ang mouse wheel sa frequency sa itaas: ang digit sa ilalim ng mouse ang nagbabago. Hindi gumagalaw ang radyo habang nagta-transmit. Kung masyadong maliit ang panel, hindi lumalabas ang mga button at ang mouse wheel sa frequency na lang ang magagamit.

### Ang tatlong decoder

| Decoder | Ano ito |
|---|---|
| A | decoder ng IonoTTY na may tone filter na **raised cosine** (−6 dB = baud), tulad ng 2Tone |
| B | decoder ng IonoTTY na may moving sum, ATC at Bayesian timing; mas matibay sa flutter at fading |
| C | **DeepRTTY**, neural network ni e04: pinakamahusay nang malayo sa 45,45 Bd at 170 Hz |

Gumagana lamang ang decoder C sa 45,45 Bd na may shift na 170 Hz. Kung hindi ito tumatakbo (ibang shift) o kung may tonong hindi kasama, ipinapakita ang A kahit C ang pinili. Kung may MASTER.SCP, ginagamit ito ng decoder C para itama ang mga call sign. Sa mga PC na walang AVX2 at may 1–2 processor, gumagana ang decoder C sa magaan na mode (huli ang teksto nang mga 4 s).

Mga sukat sa test bench (Disyembre 2026, mga mali sa karakter): sa white noise, walang mali ang C hanggang −6 dB at nagkakamali ng 2 % sa −9 dB, samantalang nawawalan ang A at B ng 4–14 % kahit malakas ang signal. Ang tanging kaso kung saan nananalo ang A sa C ay isang CW na 60 Hz katabi ng signal. Pinabababa ng raised cosine ang karaniwang mali ng A mula 16,1 hanggang 15,4 %; sa B ay lumalala ito, kaya sa A lamang ito.

### Ang RTTY waterfall

Pahalang ang frequency. Sa itaas ang spectrum (10 dB bawat dibisyon), sa ilalim ang waterfall na nasa itaas ang pinakabagong hanay. Ang mga kulay-kahel na linya ay ang mark (tuloy-tuloy) at space (putol-putol), na may bandang ±0,8 baud; ipinapakita ng mga berdeng tatsulok kung saan talaga sinusundan ng AFC ang signal (kapag naka-lock at ang SNR ay hindi bababa sa 6 dB). Sa ilalim ng mouse, dalawang putol-putol na linya ang nagpapakita kung saan mapupunta ang mark at space sa pag-click, at ang frequency sa Hz. Sa ibabang kanan: AFC, SNR, REV kung baligtad ang signal, lapad.

**Lapad.** Gamit ang sound card o LAN audio, ang window ay **600 Hz sa paligid ng pares** (scroll wheel: 600, 500, 350 Hz): nai-filter na ng radyo, makitid ang mga RTTY filter. Ang buong bandang 0–3000 Hz ay magagamit kasama ng SDR, na hindi pa pinagmumulan ng pagtanggap ngayon.

| Mouse | Epekto |
|---|---|
| click sa gitna ng dalawang trace | tuning: lumilipat ang mark at space sa paligid ng puntong kinlik |
| click sa isang tono (mark o space) | **inaalis** ito (mute tulad ng sa 2Tone), kapaki-pakinabang kapag may QRM sa isang tono: sa kabila nagde-decode |
| click muli sa inalis na tono, o sa gitna ng pares | bumabalik ang tono: muli sa dalawa |
| right-click | mga HAM tone: balik sa mark at shift ng mga setting |
| scroll wheel | lapad (pataas = mas makitid) |
| Ctrl + scroll wheel | liwanag |
| Shift + scroll wheel | contrast |

Nananatiling naka-save ang lapad, liwanag at contrast. Ang inalis na tono ay lumalabas na may kulay-abong tabing at «✕» sa label; ang mute ay para sa mga decoder A at B.

### Repeat Match

Ideya ng 2Tone (G3YYD). Sa isang contest, inuulit ang mga call sign at exchange («IC8TEM IC8TEM», «599 123 123»). Kapag bumalik ang isang salita, pinagsasama ang mga kopya: sa A at B **bit por bit** (LLR ng mga bit), sa C **karakter por karakter** (kumpiyansa ng network). Ang pinagsamang salita ay lumalabas **sa pagitan ng { }**, mapusyaw na asul, sa dulo ng ipinakitang salita, kung iba ito sa mga natanggap bago pa lamang. Binibilang ang mga salitang may hindi bababa sa 3 karakter, hinahanap sa huling 12.

### Nakikinlik na teksto, mga numero at titik

| Mouse sa teksto | Epekto |
|---|---|
| click sa isang salita | sa field ng call sign |
| Ctrl + click sa isang callsign | nakapila: pagkatapos ng kasalukuyang QSO (tingnan sa ibaba) |
| Shift + click | ang buong exchange ng linya (tingnan sa ibaba); kung walang exchange sa linya, ang salita sa isang field ng exchange |
| click sa isang numero, sa isang locator na 6 na karakter, o sa isang salitang binubuo lamang ng mga letrang Q…P; kapag nakasulat na ang callsign, pati sa code na walang digit (KR, MA) | ang buong exchange ng linya, gaya ng Shift + click |
| paghila | pumipili; ginagamit ng click ang napili |
| right-click sa isang salita | titik ↔ numero (hal. «TOO» → «599», «QPQ» → «101»); muli, bumabalik gaya ng natanggap |

Ang mga salitang na-convert sa right-click ay lumalabas na kulay-kahel.

**Pagbura ng teksto.** Sa CW, ang **right-click** sa Natanggap na teksto, at sa RTTY ang right-click na malayo sa mga salita, ay nagbubukas ng menu na **Burahin ang teksto**.

**Mga callsign na nakapila.** Habang kausap mo ang isang istasyon, ang **Ctrl + click** sa ibang callsign ay naglalagay nito sa pila, sa linyang nasa itaas ng malayang teksto, na may mga kulay ng band map. Sa RUN, kapag nai-log ang QSO, kusang pumapasok sa field ang susunod; sa Enter (ESM) iisang mensahe ang ipinapadala kapalit ng F3: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. Click sa nakapilang callsign: sa field agad; right-click: aalisin. Hindi isinasama ang mga nakausap na; kapag nagpalit ng mode, o ng frequency nang higit sa 1 kHz, nabubura ang linya.

**Exchange ng buong linya.** Ang isang click sa exchange ay pumupuno sa lahat ng field nang sabay-sabay, kinukuha nang isang beses lamang ang mga inulit na halaga: «599 123 123» → 599 at 123; «599 KR KR» → 599 at KR; «599 05 MA 05 MA» → 599, 05 at MA. Nilalaktawan ang mga callsign, TU, DE, BK at iba pang salitang pang-serbisyo. Kung hindi tugma ang mga pag-ulit («599 123 128»), napupunta sa field ang pinakamalamang na halaga (ang nasa listahan, pagkatapos ang pinakamadalas ulitin, pagkatapos ang pinakamalapit sa serial number na natanggap na mula sa parehong istasyon) at lumalabas sa ilalim ng mga field ang **«scambio incerto: Nr 123/128 — controlla»** (hindi tiyak na exchange: suriin), hanggang baguhin mo ang mga field. Para ito sa lahat ng RTTY contest at sa iba pang digital mode.

**Nawalang numero (nawalang FIGS).** Sa RTTY, maaaring dumating ang isang numero bilang mga titik: ang sampung titik ng itaas na hanay (Q W E R T Y U I O P) ay ang mga numerong 1…0. Ang halagang ipinadala sa isang numerikong field (RST, serial number, zone…) ay kusang kino-convert, ngunit kung makatwiran lamang ang resulta para sa field na iyon (RST 5x9, CQ zone 1–40…). Sa mga alpabetikong field at sa call sign, walang nagbabago. Napupunta ang halaga sa unang walang lamang field ng exchange (o may 599/59), nilalaktawan ang RST.

### QTC sa WAE sa RTTY

Kapag bukas ang QTC session (Ctrl+Z) sa pagtanggap, kusang pinupunan ng mga linya ng natanggap na teksto ang talahanayan, may mga espasyo man (`0000 IC8TEM 999`), mga gitling (`0000-IC8TEM-999`) o mga slash; pinupunan ng header na `QTC 43/8` ang serye.

Ang mga linya ay hinahanap ng isang maliit na **neural network** na tumatakbo sa PC, nang walang Internet: nakikilala nito ang oras, call sign at numero kahit may sirang character o may ibang teksto sa paligid. Nagiging berde ang mga linyang sigurado ito, at **dilaw** ang iba: tingnan ang teksto, saka kumpirmahin sa **OK** o humingi ng **AGN**. Kung dalawang beses dumating ang parehong linya nang magkaiba, nananatili itong dilaw hanggang magtugma ang dalawang kopya.

> ⚠ Pansin: Kapag maraming mali sa pagtanggap, kahit ang berdeng linya ay maaaring mali: hindi makikita sa teksto kapag ang isang character ay napalitan ng iba pang posibleng character (DL5JS → DL6JS). Kung may duda, humingi ng AGN. Sinanay ang network sa RTTY na tekstong ginawa sa computer, hindi sa mga recording mula sa ere.

## 9. SSB, mga voice message at QTC

### Mga voice message tulad ng WavPTT

Sa SSB, FM at AM, bawat key na F1–F12 ay nagpapatugtog ng isang WAV file, nakasara ang PTT. Ang key na pinindot habang nagpapadala ay napupunta **sa pila**: 50 ms na hinto at nananatiling sarado ang PTT. Ang **Esc** ay humihinto at inaalisan ng laman ang pila.

Sa **Impostazioni › Macro e messaggi vocali…** (Mga setting › Mga macro at voice message…), seksyong Fonia (Phone):

| Kahon | Ginagawa |
|---|---|
| Volume | logarithmic: 0 = katahimikan, 1 ≈ ang file kung ano ito (default), 50 ≈ ×32, 100 = ×1000; nililimitahan ang mga peak na lampas sa maximum |
| Filtro | wala, 300–2700 Hz (default), 500–2400 Hz, 500–2100 Hz: Butterworth band-pass na ika-4 na order, pagkatapos ng compressor |
| Compressore | Spento (Naka-off), 3 (default) … 13 dB: 2:1, bumababa nang ganoong dB ang pinakamalalakas na peak, pagkatapos ay ganoon ding dB ng pagbawi |
| Ritardo PTT → voce (ms) | paghihintay sa pagitan ng pagsara ng PTT at simula ng mensahe, 0–300 (default 100) |

Para sa bawat key, isang hanay na **SSB F1…F12**:

| Elemento | Ginagawa |
|---|---|
| Etichetta | ang teksto sa button |
| Testo | paalala kung ano ang sinasabi ng mensahe |
| File WAV | ang file; gamit ang **…** pipiliin mo ito at kokopyahin ito sa folder na `WAV` ng profile |
| ▶ | pansubok na pakikinig sa default na sound card, walang PTT, gamit ang napiling volume, filter at compressor |
| ■ | pinahihinto ang pakikinig |
| composta | pagkatapos ng file, binibigkas ang call sign titik por titik |
| itala | itinatala rin ng key ang QSO, gaya ng `{LOG}`; gumagana kahit walang WAV file, kung binibigkas mo ang pagbati |

**Binuong boses.** Sa folder na `voce` ng profile (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Mga setting › Mga macro at voice message… › Binuong boses › Buksan ang folder) maglagay ng isang recording bawat titik at numero: `a.wav` … `z.wav`, `0.wav` … `9.wav`, at `stroke.wav` para sa slash «/». Ang mensaheng may markang «composta» (binuo) ay binibigkas ang call sign sa field gamit ang mga recording na ito.

> ℹ Paalala: Sa Linux at macOS, pinag-iiba ng mga pangalan ng file ang malaki at maliit na titik: gumamit ng maliliit na titik (`a.wav`).

**TCI.** Gamit ang **Audio e PTT via TCI** (Audio at PTT sa pamamagitan ng TCI, kabanata 10), napupunta ang mga mensahe sa radyong SunSDR/ExpertSDR sa pamamagitan ng TCI, kasama ang PTT, sa halip na mula sa sound card.

Ipinapakita ng F button sa ibabang kanan ang `▶ Fn etichetta` habang nagpapadala. Kung wala ang file, sinasabi ito ng programa.

### Recorder ng mga QSO

Sa **Mga setting › Radyo, keyer at audio… › Audio**, ang **Recorder ng mga QSO** ay nagse-save ng piraso ng audio para sa bawat QSO: default mula 10 segundo bago hanggang 15 segundo pagkatapos itala sa log. Naka-off ito hanggang buksan mo. Kinukuha ang audio mula sa input na pinili sa parehong seksyon, o sa network para sa mga radyong naka-network.

Ang mga WAV file ay nasa folder katabi ng log, mga 0,4 MB bawat QSO. Kapag lumampas sa pinakamalaking espasyo (default 2 GB bawat log), binubura ang pinakaluma. Para pakinggan muli: right-click sa QSO sa log, **▶ Pakinggan muli ang QSO na ito**. Sa headphones ng PC ito lumalabas, hindi kailanman sa radyo, at humihinto kapag nag-transmit ka.

### Pagbabawas ng ingay sa pagtanggap (RNNoise)

> **MAHALAGA — sa PC nakikinig, hindi sa radyo.** Ang nalinis na audio ay lumalabas **lamang sa headphone o speaker na nakakonekta sa PC** (ang output na pinili sa **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Mga setting › Radyo, keyer at audio › Audio › Output para sa pakikinig)). Ang speaker at ang headphone jack **ng radyo** ay patuloy na nagbibigay ng orihinal na audio, kasama ang lahat ng ingay: hindi ito mababago ng programa. Hinaan ang volume ng radyo (o ilipat ang headphone sa PC), kung hindi ay maririnig mo ang dalawang audio nang sabay, magkaiba nang ilang sampung millisecond. Sa unang pag-on, ipinapaalala ito ng programa sa pamamagitan ng babala.

Sa SSB, AM at FM, malilinis ng programa ang audio ng pagtanggap gamit ang **RNNoise**, isang maliit na neural network para alisin ang ingay sa boses (Xiph.Org, lisensyang BSD). Isa itong pansubok na function, **naka-off bilang default**.

Ang daan ay: audio ng radyo (ang parehong **Ingresso (dalla radio)** (Input, mula sa radyo) ng mga decoder, o ang network audio ng radyo gamit ang **Audio dalla rete** (Audio mula sa network)) → 48 kHz → RNNoise sa mga bahaging 10 ms → paghahalo sa orihinal → **Uscita per l'ascolto** (Output para sa pakikinig) ng PC.

| Kahon (Impostazioni › Radio, keyer e audio › Audio) | Default | Ginagawa |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) | naka-off | ino-on ang nalinis na pakikinig sa headphone ng PC |
| Uscita per l'ascolto (cuffie del PC) | default | ang card o headphone ng PC; **hindi** ang sound card na nakakonekta sa radyo (iyon ay para sa pagpapadala) |
| Miscela (% di audio ripulito) | 70 | 100 = nalinis na audio lamang; 70 = 70 % nalinis at 30 % orihinal; 0 = orihinal lamang |
| Riserva audio (ms) | 30 | palugit sa pagitan ng input at output: mas mataas = mas kaunting puwang pero mas mahabang delay (sa network audio ng radyo, hindi bababa sa 60) |

Ino-on at ino-off ito ng **Ctrl+Shift+N** (o isang click sa `NR` sa bar sa ibaba, o **Visualizza › Riduzione del rumore in SSB** (View › Pagbabawas ng ingay sa SSB)).

**Sa phone lamang.** Sa CW, RTTY at sa mga digital mode, dumaraan ang audio **nang walang pagbabago**: inaakala ng network na ingay ang mga tuloy-tuloy na tono at inaalis ang mga ito (sa mga pagsubok mula 0 hanggang −50 dB depende sa lakas, kaya hindi mahuhulaan). Patuloy pa ring tumutunog ang headphone ng PC.

> ℹ Paalala: Nananatiling bukas ang input card pati para sa mga decoder ng CW at RTTY: laging pinapayagan ito ng Windows at macOS; sa Linux kailangan ang PulseAudio o PipeWire (o ang ALSA device na «default» na may dsnoop), kung hindi ay hindi ito mabubuksan ng isa sa dalawa at ipapaalam ito ng programa.

**Ano ang aasahan** (mga sukat gamit ang synthetic na boses na sinala sa 300–2700 Hz at sitsit sa parehong banda):

| Signal/ingay | Halo 70 % | Halo 100 % |
|---|---|---|
| 20 dB | sitsit sa pagitan ng mga salita −9 dB, boses walang pagbabago | sitsit −16 dB, boses walang pagbabago, ilang artifact |
| 10 dB | sitsit −10 dB, boses −2 dB, linaw walang pagbabago | sitsit −26 dB, boses −2 dB, linaw medyo mas mababa |
| 5 dB | sitsit −10 dB, boses −4 dB | boses −6 dB: nawawala ang mga bahagi ng salita |
| 0 dB | walang pakinabang | inaalis pati ang boses (−14 dB) |

Sa praktika: sa mga signal na **malakas at katamtaman**, mas nakapagpapahinga ang pakikinig (nawawala ang sitsit sa pagitan ng mga salita); sa mga signal na **nasa hangganan**, ibaba ang halo o i-off ito, dahil maaaring alisin din ng network ang mahinang boses. Kaya 70 % ang default na halo.

**Delay at CPU.** Mga 60–70 ms mula input hanggang headphone (10 ms ng card, 20 ms ng network, ang palugit, 10 ms ng output). Gumagamit ang RNNoise ng mga 1–2 % ng isang core (0.12 ms bawat 10 ms ng audio sa isang Xeon na 2.3 GHz) at wala pang 1 MB na memory. Sa bar sa ibaba, ipinapakita ng `NR 1,2 %` ang CPU na ginagamit; kapag itinapat ang mouse, makikita ang delay, peak, probabilidad ng boses at mga puwang sa audio (pati sa file ng diagnosis kapag may error).

**Bakit ang modelo ng 2018.** Inaalis ng pinakabagong modelo ng RNNoise (2025) ang boses ng SSB kapag putol ang bass sa ilalim ng 250–300 Hz, gaya ng ginagawa ng bawat SSB filter (−20 dB kahit sa malinis na boses); iniiwan itong buo ng modelo ng 2018 (RNNoise 0.1.1). Mga detalye sa `native/rnnoise/README.md`.

### QTC (WAE)

Sa mga WAE contest, binubuksan ang **QTC session** gamit ang **Ctrl+Z**; habang sarado ito, hindi nakikita ang panel nito. Bawat Ctrl+Z ay lumilipat sa susunod na estado: **pagtanggap**, **pagpapadala**, sarado. Nilalaktawan ang mga direksyong hindi pinapayagan ng regulasyon: sa CW at SSB, pagtanggap lamang ang mayroon sa isang Europeo, at pagpapadala lamang sa mga nasa labas ng Europe. Sa mouse, may dalawang button na **Ricevi QTC** (Tumanggap ng QTC) at **Trasmetti QTC** (Magpadala ng QTC) sa tabi ng mga field, sa mga WAE contest lamang; berde ang naka-on, at isa pang click ang nagsasara.

Ang istasyong pinagmumulan ng mga tinatanggap mo, o pinadadalhan mo, ay ang nasa field na **Nominativo** (Call sign) sa ibabang kaliwa.

**Ang serye.** Ang `QTC 43/8` ay nangangahulugang: serye numero 43, na may 8 QTC. Binibilang ng unang numero ang mga serye mula 1 pataas at ibinibigay ito ng nagpapadala; wala itong kinalaman sa mga serial number ng mga QSO. Sa pagpapadala, ang programa ang naglalagay nito; sa pagtanggap, ikaw ang nagsusulat (o binabasa ito ng programa mula sa RTTY na teksto).

**Ang mga kulay.** Pula ang bawat kahon kung kulang, dilaw kung hindi tugma o kailangang suriin, **berde kapag makatwiran ang datos**: oras sa pagitan ng 0000 at 2359, posibleng call sign, numerong 1 hanggang 4 na digit. Ang berde ay nangangahulugang «nakasulat sa posibleng anyo», hindi «tama ang pagkakakopya»: nananatiling berde ang 5 na napagkamalang 6. Sa pagtanggap, nananatiling dilaw ang call sign na wala sa MASTER.SCP at wala rin sa log; kung tama ito, nase-save pa rin ang hanay.

**Pagtanggap**

| Button | Ginagawa |
|---|---|
| Pronto (Handa) | sinasabing maaari ka nang tumanggap (`QRV`) |
| Intest. AGN (Header AGN) | muling hinihingi ang header, ibig sabihin ang serye at bilang ng mga QTC |
| AGN 1 … AGN 10 | muling hinihingi ang hanay na iyon; pagdating nito, pinapalitan nito ang nauna |
| AGN mancanti (AGN ng mga kulang) | sabay-sabay na hinihingi ang lahat ng hanay na kulang o dilaw; sa mga numero sa kaliwa, ikaw ang pumipili kung alin |
| Tutto AGN (Lahat AGN) | muling hinihingi ang buong serye |
| Roger (Natanggap) | kinukumpirma ang hanay; sa CW at SSB, kusa itong ipinapadala sa Enter sa numero |
| OK | sa RTTY: tama na ang dilaw na hanay |
| Salva (I-save) | inilalagay ang mga QTC sa log |

Sa **CW** at **SSB**, isulat ang idinidiktang hanay at pindutin ang **Enter** sa numero: ipinapadala ang roger (sa CW, `R` lamang) at lumilipat ang cursor sa susunod na hanay. Sa SSB, sinasabi ang roger sa boses, o pinatutugtog ito mula sa WAV file na pinili sa right-click sa button. Sa **RTTY**, kusang napupunan ang mga hanay mula sa natanggap na teksto (tingnan ang kabanata ng RTTY).

**Pagpapadala.** Sa pagbukas, handa na ang mga hanay, laman ang mga pinakalumang QSO na hindi pa naipapasa: hanggang 10 bawat istasyon, hindi kailanman ang mga QSO ng istasyon mismo.

| Button | Ginagawa |
|---|---|
| Pronto? (Handa na?) | itinatanong kung handa na ang kabila (`QRV QTC?`, sa RTTY `R U QRV BK`) |
| Manda intest. (Ipadala ang header) | ipinapadala, o inuulit, ang header |
| Manda 1 … Manda 10 (Ipadala ang 1 … 10) | ipinapadala, o inuulit, ang hanay na iyon; ✓ = naipadala na |
| Manda tutto (Ipadala lahat) | sa RTTY lamang: ang header, lahat ng hanay at ang paghingi ng kumpirmasyon |
| Manda scelte (Ipadala ang mga napili) | inuulit ang mga hanay na pinili sa mga numero sa kaliwa |
| Prepara dal log (Ihanda mula sa log) | muling binubuo ang serye |
| Salva (I-save) | inilalagay ang mga QTC sa log |

Sa CW at SSB, isa-isang hanay ang takbo: ipinapadala ng Enter ang hanay at lumilipat sa susunod, at hinihintay mo ang roger. Sa SSB, binabasa mo ito sa boses; kung mayroon kang mga WAV file ng mga titik at numero, ang programa ang gumagawa nito.

Sa RTTY, lumalabas ang bawat QTC **sa sarili nitong linya**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Pag-save.** Sa «Salva» (I-save) lamang pumapasok ang mga QTC sa log at tumataas ang iskor: 1 puntos bawat QTC, para sa magkabilang panig. Bago nito, sinusuri ang call sign, serye, mga oras, mga numero, mga duplicate at ang limitasyong 10 bawat istasyon. Kung mas kaunti ang mga hanay kaysa sa inanunsyo, nagbababala ang programa; pindutin muli ang «Salva» para panatilihin ang mga nakopya. Sa Cabrillo, lumalabas ang mga ito bilang mga linyang `QTC:`.

Ang mga teksto ng roger, AGN, handa at pagtatapos ay binabago sa right-click sa kani-kanilang button.

**Mga QTC sa log.** May sariling hanay sa log ang bawat QTC, ayon sa pagkakasunod ng oras at sa ibang kulay: nasa column na Modo (Mode) ang «RQTC» (natanggap) o «SQTC» (naipadala), gaya sa N1MM, nasa Nominativo (Call sign) ang istasyong kapalitan mo nito, nasa mga column ng palitan ang serye, oras, call sign at numero, at nasa dulo ang «QTC ricevuto» (natanggap na QTC) o «QTC mandato» (naipadalang QTC). Mag-double-click o mag-right-click para itama ito, Del para burahin; ina-undo ng Ctrl+Shift+Z ang pagbabago.

**QTC window (Alt+Q).** Nagbubukas ng hiwalay na window para sa callsign sa field o, kung walang laman, para sa huling QSO. Bilang Europeo, bumubukas ito sa **Ricezione** (Pagtanggap): may bilang na ng mga posibleng linya ang serye (hal. «/10», o «/3» kung nakatanggap ka na ng 7) at nasa numero ng serye ang cursor, na ibinibigay ng nagpapadala; naka-off ang mga linyang lampas sa limitasyong 10 QTC bawat istasyon. Sa CW at SSB, isulat ang mga idinidiktang linya (Enter sa numero = susunod na linya); sa RTTY, i-click ang mga linya ng natanggap na teksto o i-paste ang mga ito sa field na «Riga» (Linya). Itinatala ng **Ctrl+Enter** ang serye. Mula sa labas ng Europe (o kapag pinili mo ang «Invio» (Pagpapadala)), inihahanda ng window ang susunod na serye mula sa **pila** ng mga QSO na hindi pa naipapasa: hanggang 10, hindi kailanman ang mga QSO ng istasyon mismo, sa loob ng mga QTC na natitira sa kanya, na may numero ng serye na kasunod ng huling naipadala; ipinapadala ito ng **Trasmetti serie** (Ipadala ang serye) (`QTC 3/10 3/10 1234 DL1ABC 567 …`), itinatala ito ng **Segna come passati** (Markahan bilang naipasa) at inihahanda ang kasunod.

**Paalala.** Pagkatapos ng QSO sa isang istasyong maaari pang magbigay sa iyo ng QTC, lumalabas ang «QTC? 3 ancora possibili con W1AW» (3 pa ang posible kay W1AW); nagpapadala ang **Shift+Alt+Q** ng «QTC?» sa CW o RTTY (sa phone, itinatanong sa boses). Habang nagsusulat ng callsign, sinasabi ng linya sa ilalim ng mga field ang «QTC: 7 ricevuti, 3 ancora possibili» (7 natanggap, 3 pa ang posible).

**Direksyon ng mga QTC.** CW at SSB: mula lamang sa mga hindi Europeo papunta sa mga Europeo. RTTY: sinasabi ng patakaran ng DARC (§12) na «Only QTC traffic must be performed between different continents», ibig sabihin sa pagitan ng mga istasyon sa magkaibang kontinente; para sa isang Europeo, pareho ito ng «sa ibang bahagi lamang ng mundo». Kaya sa RTTY, maaaring makipagpalitan ng mga ito ang isang Europeo sa buong mundo sa labas ng Europe, ngunit pinapayagan din ng regulasyon ang, halimbawa, Japan–Estados Unidos: sinusunod ng programa ang regulasyon.

**Bigat ng mga multiplier.** Sa WAE, ang bagong bansa ay may halagang ×4 sa 80 m, ×3 sa 40 m at ×2 sa 20, 15 at 10 m: ipinapakita ito ng linya sa ilalim ng mga field at ng band map («+4 molt.»). Para sa mga Europeo, ang W, VE, VK, ZL, ZS, JA, BY, PY at Asiatic Russia ay binibilang ayon sa call area: ang portable na K1ABC/6 ay may halaga ng area pagkatapos ng slash (W6).

## 10. Radyo, PTT, TUNE, mga radyo sa network, amplifier, rotator

Lahat ay itinatakda sa **Impostazioni › Radio, keyer e audio…** (Mga setting › Radyo, keyer at audio…); sa OK, agad na muling nagsisimula ang koneksyon. Bawat kahon ay inilalarawan sa kabanata 15.

### Koneksyon ng radyo

| Koneksyon | Gamit |
|---|---|
| nessuna radio | mano-manong binabago ang frequency at mode |
| porta COM / USB (Hamlib) | Hamlib sa loob ng YA-CONTEST. Gamit ang **Porta condivisa** (Pinagsasaluhang port), binubuksan ng YA-CONTEST ang port at dumadaan ang Hamlib sa panloob na tulay: maaaring nasa iisang port ang CAT, PTT, CW at FSK (hal. IC-7300) |
| Icom in rete LAN | protocol ng RS-BA1, tulad ng wfview: ang YA-CONTEST ang gumagawa ng UDP login at nagsasalita ang Hamlib ng CI-V mula sa lokal na tulay |
| Kenwood TS-890 / TS-990 in rete LAN | KNS: ang YA-CONTEST ang gumagawa ng login at nagsasalita ang Hamlib ng CAT mula sa lokal na tulay |
| rigctld esterno | ang daemon ng Hamlib, sa isinulat na address (default 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) | ang radyo ng istasyon sa pamamagitan ng isang IP-TRX-CTRL server sa tabi ng radyo: CAT, PTT, CW at audio na naka-encrypt sa network (tingnan ang «Remote na istasyon gamit ang IP-TRX-CTRL») |

Ang listahan ng mga radyo ay galing sa naka-load na Hamlib library (kung wala, mula sa `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache sa itaas, pagkatapos ang ibang tatak. Isulat ang mga unang titik para maghanap. Ang numero sa panaklong ay ang Hamlib model.

Kung hindi sumasagot ang radyo, kusang sumusubok muli ang programa. Ang nabasang frequency ay napupunta sa strip; binabago ng mode ng radyo ang mode ng programa (sa contest na FT8/FT4 lamang, o kapag aktibo ang WSJT-X, ang DATA/USB ay itinuturing na FT8/FT4). Tinatandaan ng programa ang huling frequency sa bawat banda at mode.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (hanggang ±9900 Hz), ipinapakita sa kalagayan ng radyo.

**Nakalaang filter para sa bawat mode.** Kapag nagbago ang mode, mula sa programa o sa radyo, ipinapadala ng YA-CONTEST sa radyo ang lapad ng filter para sa mode na iyon: bilang default, 600 Hz sa CW, 250 Hz sa RTTY, 2400 Hz sa SSB. Ang **Ctrl+Shift+F** (o click sa «Filtro … Hz» (Filter … Hz) sa bar sa ibaba) ay lumilipat mula makitid patungong malapad at pabalik; kung papalitan mo ang filter mula sa radyo, mananatili ang pinili mo hanggang sa magpalit ng mode. May sariling mga lapad ang bawat radyo: kung pumili ito ng mas makitid kaysa sa hiniling, sinusubukan ng programa ang kasunod na lapad. Hindi ginagalaw ang filter habang nagta-transmit; sa AM at FM, nananatili ang filter ng radyo. Gumagana ito sa Hamlib (cable at network), rigctld at IP-TRX-CTRL, kung pinapayagan ng radyo.

**RTTY filter at mga tono.** Sa FSK (nasa RTTY mode ang radyo), ang radyo mismo ang nagsesentro ng filter sa sarili nitong mark. Sa AFSK, nasa LSB data ang radyo at nakasentro ang filter nito sa 1500 Hz: kapag 2125 ang mark, mapuputol ng 250 Hz na filter ang mga tono, kaya hinihiling ng programa ang lapad na sumasaklaw sa mga ito (1700 Hz). Para talagang magkaroon ng 250 Hz sa AFSK, gamitin ang mark na **1415** na may shift na 170: papatak ang mga tono sa gitna ng filter.

### Mga radyo sa network na may LAN audio

Para sa Icom at Kenwood sa network, isulat ang IP address, port (0 = standard: Icom 50001, Kenwood 60000), user at password ng radyo. Gamit ang **Audio dalla rete** (Audio mula sa network), ang pagtanggap (CW, RTTY, waterfall) at ang pagpapadala ng AFSK, ng mga voice message at ng TUNE ay dumadaan sa LAN, walang sound card. Icom: audio stream ng radyo (port 50003). Kenwood: VoIP KNS (UDP port 60001; sa menu ng radyo, dapat nasa LAN ang pinagmumulan ng modulation).

> ⚠ Pansin: Sinusubok pa ang audio sa network: ang mga format ay kinuha mula sa wfview at open890. Sa Kenwood, kung may ibang programa (ARCP-890) na nakakonekta sa radyo, tinatanggihan ng radyo ang koneksyon.

**Gaya ng sa IP-TRX-CTRL.** Ang direktang koneksyon sa mga radyong nasa network ay gumagamit ng ilang solusyon mula sa IP-TRX-CTRL (ni IC8TEM):
- Icom: sa kahilingan ng mga stream ay laging kasama ang buong identifier ng radyo (16 byte), gaya ng IP-TRX-CTRL at MSHV-IC8TEM: kailangan ito ng IC-7300MK2;
- Icom: hindi kailanman hinihingi ang audio sa 24 kHz (tinatanggap ng mga radyo ang kombinasyong iyon pero hindi na nagpapadala ng audio): 16 o 48 kHz ang ginagamit;
- Icom: ang **scope ng radyo** (CI-V command 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) ay dumarating sa CI-V stream ng network at nagiging panadapter: sa **Impostazioni › Radio › Panadapter › Sorgente** (Mga setting › Radyo › Panadapter › Pinagmulan) piliin ang «Spettro della radio» (Spectrum ng radyo). Hindi umaabot sa Hamlib ang mga linya ng scope. Kung tumigil ang radyo sa pagpapadala ng mga ito (mga pagbabago sa setting ng scope), muling binubuksan ng programa ang mga ito pagkalipas ng 5 segundo;
- Kenwood TS-890S: ang audio papunta sa radyo ay nagsisimulang pinahina (0,09, sukat ng open890rc na kinuha ng IP-TRX-CTRL), dahil umaabot ang radyo sa full scale nang mas maaga kaysa sa buong PCM. Suriin ang ALC sa unang pagkakataon.

### Remote na istasyon gamit ang IP-TRX-CTRL

Gamit ang **IP-TRX-CTRL** (programa ni IC8TEM), ang isang PC sa tabi ng radyo ay nagsisilbing **server**: kinokontrol nito ang radyo (Hamlib, Icom o Kenwood sa network, TCI) at ipinapadala ang audio nito. Sa koneksyong **IP-TRX-CTRL (server remoto)** (remote na server), pinapalitan ng YA-CONTEST ang graphical client ng IP-TRX-CTRL: direkta nitong sinasalita ang protocol nito, kaya **hindi kailangan ng mga virtual na serial port** o mga programang nasa gitna. Ang logger ay nasa PC ng operator, ang radyo ay nasa bahay o sa club.

**Ano ang dumaraan.**
- **CAT**: frequency, mode, split (VFO B). Ang frequency ng remote na radyo ang normal na frequency ng programa: sinusundan ng band map, log, cluster at RadioInfo UDP papunta sa mga band decoder ang remote na radyo.
- **PTT**: mula sa programa (mga macro, voice message, TUNE, manu-manong PTT); nire-renew ito ng YA-CONTEST bawat 250 ms at kusa itong tinatanggal ng server pagkalipas ng 1 segundo nang walang renewal (naputol ang koneksyon habang nagpapadala). Hindi mahalaga rito ang PTT method ng PC (DTR/RTS, VOX): laging dumaraan sa server ang PTT.
- **CW**: ang mga macro at itinipang teksto ay ipinapadala bilang teksto, sa bilis ng YA-CONTEST. Ipinapadala ito ng server gamit ang method na pinili roon (keyer ng radyo sa CAT o keying sa DTR/RTS): hindi ito kailangang malaman ng YA-CONTEST. Sa bar sa ibaba (tooltip ng «Remoto…») at sa mga setting makikita kung paano gumagana ang server, halimbawa «PTT CAT · CW via CAT».
- **Audio sa headphone**: dumarating ang reception nang naka-compress (Opus, 16 kbit/s, 8 kHz) at napupunta sa mga CW at RTTY decoder, sa waterfall at sa **headphone na nakakonekta sa PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC — Mga setting › Radyo › IP-TRX-CTRL › Headphone ng PC). Kapag naka-on ang noise reduction (Ctrl+Shift+N), dumaraan ito sa RNNoise sa SSB, AM at FM.
- **Mikropono at mga mensahe**: sa SSB, AM at FM, habang naka-PTT, napupunta sa radyo ang mikropono ng PC; ang mga voice message (WAV), AFSK at TUNE ay dumaraan sa audio ng network at may prayoridad sa mikropono.
- **Panadapter** (wideband stream, opsyonal): ang spectrum ng radyo, kung ibinibigay ito ng server (sa server: Impostazioni › Panadapter). Pinagmulan ng panadapter: «Spettro della radio» (Spectrum ng radyo).

> ⚠ Mahalaga: Ang audio ng remote na radyo ay maririnig lamang sa headphone o speaker na **nakakonekta sa PC**. Malayo ang radyo: ang headphone jack at speaker nito ay nasa istasyon.

**Mga kontrol ng remote na radyo.** Sa panel sa ilalim ng strip ng radyo, habang nakakonekta ang server, naroon ang:
- **ATU**: antenna tuner ng radyo, naka-on o naka-off (server 0.6.3 o mas bago; hindi magagamit kung hindi ito inihahayag ng radyo);
- **FIL**: ang totoong lapad ng filter sa radyo; i-click para palitan;
- **I-unlock ang SWR**: lumalabas kapag pinahinto ng server ang pagpapadala dahil sa mataas na SWR. Suriin ang antenna, saka i-unlock.

Kung available ang antenna tuner, sinisimulan ng button na **TUNE** ang pag-tune ng remote na radyo. Sa server na **0.6.3**, maaaring harangin ng pag-tune ang pagpapadala nang ilang minuto: i-update ang server sa 0.6.4. Ang mga rotator ng remote na istasyon ay nasa seksyong «Mga rotator» (server 0.6.5 o mas bago).

**Walang QSY habang nagpapadala.** Habang nagpapadala (PTT ng programa o radyong nagpapadala ayon sa server), hindi nagbabago ang frequency, mode at split: sinasabi ito ng programa sa isang babala. Tinatanggihan din ito ng server (opsyong «walang pagbabago ng frequency habang nagpapadala» ng IP-TRX-CTRL).

**Ihanda ang server (minsan lang).**
1. Sa PC ng radyo, i-install ang IP-TRX-CTRL (bersyon 0.3.6 o mas bago; nasubok ang 0.5.4) at i-set ito bilang **server** na may radyo at audio.
2. Sa **Impostazioni › PORTE APERTE SUL ROUTER** (Mga setting › Mga port na bukas sa router), pumili ng dalawang nakapirming port, **Controllo** (Kontrol, TCP) at **Audio** (TCP at UDP), at pindutin ang **Usa queste porte** (Gamitin ang mga port na ito). Kung walang nakapirming port, pipili ang server ng mga bago sa bawat pagsisimula at hindi ito malalaman ng YA-CONTEST.
3. Mula sa labas ng bahay: i-forward ang dalawang port sa router ng istasyon papunta sa PC ng server (o gumamit ng VPN). Sa lokal na network, walang kailangan.

**Ikonekta ang YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Mga setting › Radyo, keyer at audio › Koneksyon): «IP-TRX-CTRL (server remoto)».
2. Tab na **IP-TRX-CTRL**: address ng server (IP, pangalan o VPN address), control port at audio port.
3. **Abbinamento** (Pagpapares), minsan lang: sa server buksan ang «Abbina un nuovo client» (Ipares ang bagong client) at isulat sa YA-CONTEST ang **10-digit na numero** (balido nang 10 minuto), pagkatapos ay **Abbina** (Ipares). Bilang alternatibo, ang **nakapirming 12-digit na code** ng server, kung aktibo (ang mga client na naipares nang ganito ay karaniwang nagsisimula sa **pakikinig lamang**: pinapagana sila sa server). Ihambing ang ipinakitang fingerprint (hal. «BA7E 5C3B AB82 5F24») sa fingerprint ng server, pagkatapos ay **OK**.
4. Piliin ang headphone at mikropono ng PC at ang **Flusso a banda larga** (Wideband stream).

Ang awtomatikong paghahanap ng server sa mga MQTT broker, ang pag-ikot ng mga port at ang UPnP ng graphical client ng IP-TRX-CTRL ay wala sa YA-CONTEST: isinusulat nang mano-mano ang address at mga port.

**Flusso a banda larga: Automatico / Sempre / Mai.** (Wideband stream: Awtomatiko / Palagi / Hindi kailanman) Laging dumaraan ang mga command at audio sa headphone; ang panadapter (at bahagyang mas magandang audio papunta sa radyo, Opus 24 sa halip na 16 kbit/s) ay kung kaya lang ng linya.
- **Automatico** (Awtomatiko, inirerekomenda): bawat 2 segundo sinusukat ng programa ang delay (ping), jitter at pagkawala ng audio, at kung gaano karami sa inaasahang audio ang dumarating. Kung sa dalawang magkasunod na sukat ay lumampas ang pagkawala sa 3 %, ang jitter sa 40 ms, ang delay sa 400 ms, o mas mababa sa 85 % ng audio ang dumating, **sinususpinde** ang wideband: command at audio sa headphone na lang ang natitira. Bumabalik ito pagkalipas ng 10 segundo ng magandang linya (pagkawala sa ilalim ng 1 %, jitter sa ilalim ng 20 ms, delay sa ilalim ng 250 ms); bawat bagong pagsuspinde ay dinodoble ang paghihintay (hanggang 2 minuto), para hindi papalit-palit ang panadapter. Ito rin ang mga threshold ng IP-TRX-CTRL 0.6.0.
- **Sempre** (Palagi): dumaraan ang panadapter kahit masama ang linya (maaaring kumuha ng bandwidth sa audio).
- **Mai** (Hindi kailanman): command at audio sa headphone lamang (mabagal na mobile na linya, binabayaran ayon sa gamit).

Sa **bar sa ibaba** lumalabas ang «Remoto: banda larga» (wideband) o «Remoto: solo comandi e audio» (command at audio lamang, naka-highlight), na may mga sukat sa tooltip; sa panadapter, habang hindi pa dumarating ang spectrum, ang dahilan («banda larga sospesa, collegamento instabile»: suspendido ang wideband, hindi matatag ang koneksyon).

**Ibang client.** Ang IP-TRX-CTRL server ay nagpapahintulot na isang operator lang ang magpadala sa isang pagkakataon. Kung may tao na, tatanggap ang YA-CONTEST ng «server occupato» (abala ang server) at kusang susubok muli bawat 30 segundo, o papasok sa **pakikinig lamang** (audio at radyo, walang pagpapadala). Kung nagpapadala ang lokal na operator sa radyo, hinaharangan ng server ang remote na pagpapadala nang ilang minuto at sinasabi ito.

**Seguridad.**
- Lahat ng trapiko (command, audio, spectrum) ay naka-encrypt gamit ang **AES-256-GCM**; bawat session ay may bagong mga key (ECDH P-256 exchange na na-authenticate gamit ang key ng pagpapares: ang magnanakaw ng key ay hindi makaka-decrypt ng mga session na na-record dati).
- Ang **key ng pagpapares** ay nasa mga setting ng YA-CONTEST (impostazioni.json) gaya ng mga password ng mga radyo at serbisyo: huwag ibigay ang file na iyon sa iba. Para bawiin ang access: sa server «togli l'accesso» (bawiin ang access) para sa client na iyon, sa YA-CONTEST «Dimentica» (Kalimutan).
- Ang mga numero at key ay hindi kailanman napupunta sa mga log: sa `diagnosi/remoto.log` ay mga estado at sukat lamang ng linya.
- Ang **nakapirming code** ng server ay maginhawa pero hindi kasing-ligtas ng pansamantalang numero: ibigay lang ito sa mga taong pinagkakatiwalaan. Sinususpinde ng server ang pagpapares pagkatapos ng sobrang daming maling code.
- Ang mga port ng server na bukas sa internet ay tumatanggap lamang ng mga naipares na client; sa VPN, hindi kailangang buksan ang mga ito.
- Ang CW at PTT ay laging pinagpapasyahan ng server: pinakamahabang oras ng pagpapadala, proteksyon sa SWR (naharang ang pagpapadala kapag mataas ang SWR, pag-unblock mula sa server), prayoridad ng lokal na operator.

### SDRplay sa pagtanggap ng CW at diversity

Gaya ng sa NBMODES-IC8TEM, puwedeng samahan ng isang SDRplay receiver (RSP1A, RSPdx, RSPduo…) ang radyo sa pagtanggap ng CW. Kailangan ang API ng SDRplay, na ini-install mula sa website ng SDRplay: hindi ito kasama sa YA-CONTEST. Binubuksan ito sa **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Mga setting › Radyo, keyer at audio… › SDRplay sa pagtanggap ng CW), na nakabukas ang CW decoder.

- Kusang sinusundan ng SDR ang frequency ng radyo. Ang gitna nito ay nasa 25 kHz sa gilid ng signal, para hindi ito matakpan ng ingay sa gitna.
- **LO lock** (nakabukas bilang default, gaya ng button na LO LOCK ng SDRuno): nananatili ang gitna (LO) ng SDR at ang channel lang ang gumagalaw; muling nagse-center lang kapag lumabas ang frequency sa natatanggap na banda. Nakasara: muling nagse-center din kapag lumapit ang signal sa gitna.
- Mula sa IQ kinukuha ang CW channel, na may filter na kasinlapad ng sa radyo at nasa parehong nota (pitch).
- **Diversity** nakabukas: magkasamang gumagana ang radyo at SDR. Patuloy na sinusukat ng programa ang delay ng dalawa (sound card laban sa USB) at binabayaran ito; bawat 10 ms pinakikinggan ng decoder ang receiver na may mas magandang signal, at lumilipat sa loob ng wala pang ikalimang bahagi ng segundo kapag nag-fading ang isa sa dalawa. Sa linya ng CW makikita kung alin ang tumatanggap, ang signal-to-noise ratio ng dalawa at ang delay.
- Diversity nakasara: SDR lang ang pinakikinggan ng decoder.

> ℹ Paalala: Gumagana ang diversity sa audio ng radyo mula sa sound card. Sa mga radyong nasa network (LAN audio) puwedeng gamitin ang SDR nang mag-isa.

**TCI at ExtIO.** Apat ang pinagmumulan ng I/Q para sa panadapter at sa mga skimmer: SDRplay, IC-7610 (nasa ibaba), TCI at ExtIO. Pinipili ang mga ito sa **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Mga setting › Radyo, keyer at audio… › Panadapter › Pinagmumulan ng I/Q).

- **TCI (SunSDR at mga katugma)**: dumarating ang I/Q mula sa ExpertSDR sa pamamagitan ng network, nang walang ibang programa. I-enable ang TCI sa ExpertSDR, suriin ang **Indirizzo TCI** (TCI address), pagkatapos ay piliin ang **TCI: ricevitore** (TCI: receiver; 0 = ang una) at ang **TCI: larghezza dell'I/Q** (TCI: lapad ng I/Q; 48, 96, 192 o 384 kHz). Ang gitna ng spectrum ay ang sa ExpertSDR; inililipat lamang ito ng YA-CONTEST kung lumabas ang frequency ng radyo sa natatanggap na banda. Kung maputol ang koneksyon, kusa itong sumusubok muli.
- **ExtIO (mga DLL ng Winrad/HDSDR, Windows lamang)**: isulat sa **ExtIO: DLL del ricevitore** (ExtIO: DLL ng receiver) ang path ng DLL na bigay ng gumawa, 32-bit o 64-bit. Hindi kasama ang DLL sa YA-CONTEST at tumatakbo ito sa hiwalay na programa: kung mag-hang ito, tuloy pa rin ang log. Ipinapakita ng **ExtIO: finestra della DLL** (ExtIO: window ng DLL) ang mga kontrol nito (gain, antenna, sample rate); natatandaan ang mga setting nito para sa susunod.

**Panadapter.** Binubuksan ng **Visualizza › Panadapter (SDRplay / IC-7610)…** (View › Panadapter (SDRplay / IC-7610)…) ang isang hiwalay na window (puwedeng ilipat sa ibang screen) na may spectrum (sa itaas) at waterfall (sa ibaba) ng buong bandang tinatanggap ng SDR (192 kHz bilang default), pati sa labas ng CW: kung hindi pa nakabukas ang SDR, binubuksan ito para sa panadapter. Bumubukas lang ang window kapag pinili mo: kung wala ang napiling pinagmulan, ginagamit nito ang spectrum ng radyo o, kung wala rin, ang audio ng radyo.

- nasa tunay na frequency ang scale sa itaas, pati may transverter (ng radyo o ng SDR);
- ang **kulay-kahel na linya** ay ang frequency ng radyo; sa ilalim ng mouse, may putol-putol na linyang nagsasabi ng frequency ng puntong iyon;
- **click** sa isang signal: lilipat ang radyo sa frequency na iyon (kapag may transverter ang radyo, sa tamang IF);
- **zoom**: pinakikipot ng menu ng lapad (**lahat**, 100, 50, 20, 10, 5 o **3 kHz**) ang spectrum sa paligid ng frequency ng radyo; puwede rin sa **+ / −** o **Ctrl + gulong**. Mas mababa sa mga 30 kHz, gamit ang SDR o ang I/Q ng IC-7610, muling kinakalkula nang mas pino ang spectrum at hiwalay na makikita ang dalawang istasyong CW na 50 Hz ang pagitan; kung spectrum na gawa na ng radyo ang natatanggap, ang drawing lang ang pinalalaki. Sinusundan ng view ang radyo at nananatili ang piniling lapad;
- **gulong ng mouse**: dynamic range ng scale (mula 20 hanggang 100 dB); **Shift + gulong ng mouse**: base level;
- kapag nakabukas ang **LO lock**, nananatili ang window habang gumagalaw ang radyo sa loob ng tinatanggap na banda; gumagalaw lang ito kapag lumabas ang frequency sa mga gilid.

**Split mula sa panadapter.** **Right-click** sa isang punto ng spectrum: nagta-transmit ang radyo sa frequency na iyon at nananatiling tumatanggap kung nasaan ito (split gamit ang VFO B, sa pamamagitan ng Hamlib o rigctld). Ang frequency ng pag-transmit ay ang **pulang putol-putol na linya** (may «TX» at ang frequency sa ibaba at sa itaas na bar). Para patayin ang split: **right-click sa pulang linya** o ang button na **Split off**. Kung naka-block ang pag-transmit sa mga segment ng beacon (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Mga setting › Radyo, keyer at audio… › Transverter › Beacon)), tinatanggihan nang may babala ang split sa mga segment na iyon; sa split, ang frequency ng pag-transmit ang sinusuri ng block ng beacon, hindi ang sa pagtanggap. Walang split habang nagta-transmit.

**Mga spot sa spectrum.** Lumalabas ang mga spot ng cluster sa itaas ng spectrum sa kanilang frequency, gaya sa band map: call sign na may kulay ayon sa status (multiplier, dupe na may guhit, bago), mga label na nakaayos sa ilang linya para hindi magpatong (ang mga walang puwang ay nananatiling gitling sa frequency). **Click sa call sign** = QSY, call sign sa field at S&P, gaya sa band map; sinasabi ng mouse sa ibabaw ng label kung sino ang nag-spot at ang komento. Itinatago sila ng kahong **Spot** sa bar.

**Mga VHF contest: chat ng ON4KST at cluster.** Kapag nakabukas ang module na **YA-CONTEST-VHF** at nakakonekta sa chat ng ON4KST, ang mga mensaheng may frequency sa banda ng contest («QRV 144.300», «cq 144,050 cw», «144300», pati ang daglat na «.370», na umiiral sa kasalukuyang banda) ay umaabot sa panadapter: lumalabas ang istasyon sa spectrum na may **lilang** label at kahon. Sa mga VHF contest (mga banda mula 50 MHz pataas) may **kolum** sa kanan na may mga mensahe ng ON4KST na may frequency (may markang KST) at ang mga spot ng cluster sa banda, ang pinakabago sa itaas; click sa isang linya = QSY at call sign sa field. Ipinapakita o itinatago ito ng kahong **Elenco** (Listahan). Kung ayaw mong ilipat ng teksto ng chat ang mga istasyon, sa mga setting ng VHF module ay i-off ang **Kilalanin ang mga frequency na inaanunsiyo sa mga mensahe**.

**Bilis, average at mga kulay.** Sa bar ng panadapter, at sa **Impostazioni › Radio, keyer e audio… › Panadapter** (Mga setting › Radyo, keyer at audio… › Panadapter):

- **righe/s** (linya/s): bilis ng waterfall (mula 2 hanggang 40 linya bawat segundo);
- **media** (average): average ng spectrum sa humigit-kumulang N linya (1 = wala): mas kalmadong linya ang nagpapakita nang mas mabuti sa mahihinang signal;
- **colori** (mga kulay) ng waterfall: **blu notte** (asul ng gabi) (default) at **NBMODES default**, katulad ng sa NBMODES-IC8TEM, pagkatapos klasiko, apoy, abo, phosphor, bahaghari; berde ang linya ng spectrum gaya sa NBMODES-IC8TEM.
- **scala fissa** (nakapirming scale) (hindi kusang umaangkop): ang **base level** (dB) ang pinakamadilim na kulay ng waterfall at ang ilalim ng spectrum, ang **dynamic range** (dB) ay mula sa base level hanggang sa pinakamaliwanag na kulay. Inililipat ng **base − / base +** (o **Shift + gulong ng mouse**) ang base level, binabago ng **gulong ng mouse** ang dynamic range; inilalagay ng **base = rumore** (base = ingay) nang isang beses ang base level sa ilalim lamang ng kasalukuyang ingay, pagkatapos ay nananatili itong nakapirmi. Pinasusunod ng kahong **Auto** (patay bilang default) ang base level sa ingay. Nananatiling naka-save ang level at dynamic range.

Sa pagbukas, napupuno ang waterfall mula sa itaas: sa ilalim ay ang pinakamababang kulay ng palette hanggang umabot sa ibaba ang kasaysayan. Kapag may tsek ang **Laging nakikita**, kusang bumubukas muli ang panadapter kasama ng programa, sa parehong puwesto, at nananatili sa ibabaw ng pangunahing window. Inaayos ng **View › Log sa itaas, spectrum sa ibaba** ang dalawang window nang magkapatong sa buong screen (kailangan ng screen na hindi bababa sa 1000 point ang taas).

**CW skimmer.** Sa HF at sa VHF, sa mga contest na may CW at sa alinman sa apat na pinagmumulan ng I/Q, habang tumatanggap ang SDR (bukas ang panadapter o may pagtanggap ng CW mula sa SDR), kusang dine-decode ng YA-CONTEST ang CW ng buong natanggap na banda: hinahanap nito ang makikitid na carrier sa itaas ng ingay (ang pinakamalalakas muna, hanggang 24 nang sabay bilang default), dine-decode ang bawat isa gamit ang klasikong decoder at kinukuha ang mga call sign. **Hindi kailangang tumatawag ito ng CQ:** ipinapakita rin ang mga call sign na nabasa sa loob ng isang QSO, kahit isa lamang sa dalawa ang naririnig mo dahil nakaharap sa iba ang antenna. Sa ganitong paraan, maaari mong ipihit ang antenna at subukang kontakin ang isa sa kanila. Ang tumatawag ng CQ ay may diyamanteng **puno** at salitang «CQ»; ang nasa QSO ay may diyamanteng **hungkag** at «in QSO» (nasa QSO) (hindi laging alam kung sino sa dalawa ang nagpapadala: ang «IK1ABC 599012» ay ipinapadala ng kausap ni IK1ABC). **Bineberipika** ang bawat call sign: kung kilala ito (MASTER.SCP, mga database ng locator, log, band map, chat ng ON4KST), pumapasok ito kaagad; kung hindi kilala, pumapasok lamang ito kung dalawang beses nang nabasa o tumatawag ng CQ, at may «?» ito hanggang marinig itong muli matapos ang mahigit isang minuto. Itinatapon ang mga maling kopya ng istasyong beripikado na sa parehong frequency. Ang locator na ipinadala kaagad pagkatapos ay inilalagay sa tabi (SKM JN45). May **mapusyaw na asul na diyamante** (puno o hungkag) ang mga spot ng skimmer sa harap ng call sign at «SKM» na may bilis sa kanan; sa panadapter, may putol-putol na kahon ang label at sa kolum sa gilid ang markang SKM. Ang frequency ay ang tunay na frequency ng carrier (kasama ang mga transverter). Ang mga call sign na nagtatapos sa **/B** ay mga **beacon**, gayundin ang lahat ng decode sa mga segment ng beacon (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): kulay **amber**, naka-italic, may salitang «beacon»; hindi sila bago at hindi multiplier, nilalaktawan sila ng Ctrl+Up/Down at dinadala lamang ng click ang radyo para pakinggan sila, nang walang call sign sa field. Kung patay ito, **kusa itong bumubukas** kapag may nakikitang signal na CW sa spectrum (**Kusang CW skimmer** sa mga setting); kapag manu-mano mo itong pinatay, mananatili itong patay hanggang sa susunod na pagbukas. Ino-on o ino-off ito ng kahong **Skimmer CW** (CW skimmer) sa bar ng panadapter (sa tabi: mga bukas na channel at mga nahanap na call sign); sa **Impostazioni › Radio, keyer e audio… › Panadapter** (Mga setting › Radyo, keyer at audio… › Panadapter) naroon din ang bilang ng mga **channel** at ang **minimum na SNR** (10 dB bilang default, sinusukat sa channel na humigit-kumulang 100 Hz). Mahusay ang pag-decode sa mga signal mula humigit-kumulang 6 dB sa itaas ng ingay sa 500 Hz; sa ibaba nito, o kapag malakas ang QSB at hindi regular ang manu-manong pag-key, maaari itong mawalan ng mga character o magkamali: ang call sign na may «?» sa band map ay maaaring mali (wala ito sa MASTER.SCP pero may kahawig).

**Mga boses sa SSB.** Kapag bukas ang panadapter, sa mga contest na may SSB, nakikilala ng programa mula sa spectrum kung saan may nagsasalita, nang hindi pinakikinggan ang boses, at naglalagay ng **SSB?** sa band map sa frequency na iyon. Kapag umabot sa 1500 Hz ang nasasakop, itinatalaga sa SSB ang frequency: nagiging **SSB** ang marka, kasama ang lapad sa tabi, at makikita sa spectrum ang nasasakop na bahagi. Isang click (o Ctrl+Up/Down) at pupunta roon ang radyo, nang walang isinusulat sa field. Hindi sinasabi ng marka kung sino iyon: lumalabas din ito sa frequency ng istasyong nakontak na, dahil maaaring iba iyon. Nawawala ito 20 segundo pagkatapos ng huling boses at bumabalik kapag may nagsalita ulit. Ino-off ito sa **Mga filter › Markahan ang mga boses na nakikita sa panadapter (SSB?)**; ang bilang ng segundo ay binabago sa **Mga setting › Network… › Band map**. Kailangan ng mga signal na mga 6–10 dB sa ibabaw ng ingay at spectrum na hindi bababa sa 12 kHz ang lapad; tama ang frequency sa loob ng mga 100–200 Hz. Gumagana rin mula sa panadapter ng VHF module.

**RTTY skimmer.** Gamit ang apat na pinagmumulan ding iyon, sa mga contest na may RTTY, hinahanap nito ang mga pares ng tono na 170 Hz ang pagitan at nagde-decode ng hanggang 8 istasyon nang sabay sa 45,45 Bd. Pumapasok ang mga call sign sa band map ayon sa parehong mga patakaran ng CW skimmer at may komentong «RTTY». Ang frequency ng spot ay ang sa **mark**: sa isang click, napupunta ang radyo sa tamang lugar, sa FSK man o sa AFSK sa LSB. Hiwalay itong ino-on at ino-off gamit ang kahong **Skimmer RTTY** (RTTY skimmer), sa bar ng panadapter o sa mga setting.

**Spectrum ng radyo sa Kenwood at Yaesu.** Sa pinagmulang «Spettro della radio» (Spectrum ng radyo), ipinapakita rin ng panadapter ang scope ng radyo sa mga modelong ito. Gumagana pa rin ang CAT gaya ng dati.

- **Kenwood TS-890S at TS-990S sa network**: sapat na ang koneksiyong LAN. Ito ang pinakamabilis na paraan.
- **Kenwood TS-890S at TS-990S sa USB**: kailangan ang pinagsasaluhang port (panloob na tulay) at 115200 baud, sa radyo at sa mga setting. Ang TS-890S ay nagpapadala ng mga isang linya bawat segundo: ayos ito para sa pagtingin sa band, hindi para sa skimmer. Dapat naka-on ang spectrum sa radyo; sa TS-890S, i-off ang EXPAND.
- **Yaesu FT-710**: lumalabas ang spectrum sa parehong USB cable, pero kailangan ang mga library na **D2XX** at **LibFT4222** ng FTDI. I-download ang mga ito sa site ng FTDI (hindi kasama sa YA-CONTEST) at isulat ang folder sa **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: mga library ng FTDI). Sa radyo, itakda ang **SCU-LAN10** sa ON (OPERATION SETTING › GENERAL), patayin ang radyo, buksan muli, saka hugutin at isaksak ulit ang USB cable. Mga 11 linya bawat segundo ang dumarating.
- **Yaesu FTDX10 at FTDX101**: hindi lumalabas ang spectrum sa USB cable. Kailangan ng adapter sa ACC socket sa likod, gaya ng sa proyektong Yaesu_ACC_Spectrum ni MM5AGM. Piliin ang port nito sa **Yaesu: porta dell'adattatore** (Yaesu: port ng adapter): iba ito sa port ng CAT. 25 linya bawat segundo ang dumarating; sa FTDX101, ang Main receiver ang makikita.
- **Yaesu FTX-1 at FT-991**, **Kenwood TS-590**: hindi nagpapadala ng spectrum sa PC. Hindi suportado ang network box na SCU-LAN10.

> ⚠ Pansin: nasubok ang mga pinagmulang ito gamit ang mga kunwaring radyo at, para sa Yaesu, gamit ang mga recording mula sa totoong radyo, pero hindi pa sa nakakonektang radyo. Tiyaking lumalabas sa tamang puwesto ang isang signal na alam ang frequency.

**CW skimmer mula sa scope (beta).** Para sa mga radyong nagpapakita ng spectrum pero hindi ito ipinaririnig, gaya ng IC-7300. Kahit walang SDR, binabasa nito ang CW mula sa mga linya ng scope: mga Icom na may scope sa USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom sa network, IP-TRX-CTRL o ang mga radyong Kenwood at Yaesu na nakalista sa itaas. Piliin ang pinagmulang «Spettro della radio» (Spectrum ng radyo): kusang nag-o-on ang skimmer kapag mas malapad sa 3 kHz ang spectrum, at ino-off ito gamit ang kahong **Skimmer CW dallo scopio (beta)** (CW skimmer mula sa scope (beta)). Sa mga Icom na naka-USB, kailangan ang pinagsasaluhang port (panloob na tulay), 115200 baud, at sa radyo ay nakatakda ang **CI-V USB Port** sa «Unlink from [REMOTE]». Sa DeepCW, ang pinakamabilis na nababasa ay humigit-kumulang isang salita bawat minuto sa bawat isang linya bawat segundo (sa 25 linya, mga 25 salita bawat minuto); sa klasikong decoder, ang tanging mayroon sa Windows 7, mga kalahati nito. Sa tabi ng kahon makikita ang dumarating na mga linya bawat segundo at ang pinakamabilis na bilis.

**SDR sulla presa IF della radio** (SDR sa IF output ng radyo). May ilang radyong may IF output para sa SDR: ang Elecraft K3 sa 8215 kHz. Piliin ang SDRplay o ExtIO bilang pinagmulan, lagyan ng tsek ang **SDR sulla presa IF della radio** (SDR sa IF output ng radyo) at isulat ang frequency sa **IF della radio (kHz)** (IF ng radyo, kHz). Nananatili ang SDR sa IF kahit mag-QSY ka: ang programa ang nagkakalkula ng mga tunay na frequency. Ang isang click sa spectrum ay naglilipat sa radyo ng tamang pagkakaiba, at taglay ng mga spot ng skimmer ang tunay na transmit frequency ng mga istasyon.

- **Verso dello spettro sulla IF** (Direksiyon ng spectrum sa IF): kung ang istasyong mas mataas kaysa sa radyo ay lumalabas sa ibaba, piliin ang kabaligtarang direksiyon;
- **Tara qui** (I-calibrate rito): bahagyang inililipat ng radyo ang IF depende sa mode at sa filter. Itono nang mabuti ang isang malakas na istasyon (sa SSB at RTTY, isang carrier, sa zero beat) at pindutin ang **Tara qui** sa bar ng panadapter: sinusukat ng programa ang pagkakaiba at sine-save ito para sa mode na iyon. Maaari ring isulat nang mano-mano ang mga pagwawasto sa mga setting.

**12 kHz IF ng mga Icom (beta).** Kayang magpadala ng IC-7300, IC-7300MK2, IC-705 at IC-9700 sa USB cable ng IF na 12 kHz sa halip na audio. Sa pinagmulang «IF 12 kHz di una Icom sul cavo USB» (12 kHz IF ng Icom sa USB cable), nakikita at nade-decode ang humigit-kumulang 10 kHz sa paligid ng radyo. Ang output na ito ay pagkatapos ng filter, na makitid sa CW: kaya tumatanggap ang radyo sa **AM** at bumabalik sa **CW** sa bawat mensahe, pagkatapos ay AM muli. Kaya may kaunting pagkaantala bago umalis ang mensahe. Sa headphone ng PC pinakikinggan ang CW, hindi sa radyo. Kapag umalis sa CW o isinara ang panadapter, bumabalik ang radyo sa dati.

**Bumubukas at namamatay ang IF kasabay ng mode.** Kapag lumipat ka sa CW, binabasa ng programa sa radyo kung nasa IF na ang USB output at binabago lang ito kung kailangan. Kapag umalis ka sa CW, ibinabalik ito sa audio (AF) at tinitiyak na ginawa ito ng radyo. Pagbalik sa CW, kusang bumubukas muli ang IF. Kung hindi maayos na nagsara ang programa at naiwan sa AM ang radyo, sa susunod na pagbukas ay ibinabalik ito sa CW at ipinapaalam sa iyo. Sa **Icom IF 12 kHz: anche in RTTY (beta)**, lahat ng ito ay para rin sa RTTY.

**Sino ang tumatawag sa iyo sa split.** Sa HF, sa RUN at naka-on ang split, ipinapakita ng column na **Elenco** ng panadapter kung sino ang tumatawag sa iyo: callsign, frequency at lakas. Una ang mga multiplier at bago; kulay-abo sa dulo ang mga nagawa na. Sa isang click ay makikinig ka roon at papasok ang callsign sa field; mananatili ang transmit sa kinalalagyan nito. Dapat naka-on ang skimmer.

**Audio ng radyo.** Ipinapakita lamang ang humigit-kumulang 3 kHz ng filter. Ito ang panghaliling paraan kapag wala na ang lahat ng iba; dito gumagana ang audio skimmer (kabanata 7).

**Kung wala o huminto ang napiling pinagmulan**, kusang lumilipat ang panadapter sa panghalili. Kapag bumalik ang pinagmulan, nagbibigay ng abiso ang programa at pinahihinto ang panadapter: pindutin ang **Riapri con…** (Buksang muli gamit ang…) sa bar kapag maginhawa sa iyo.

> ⚠ Pansin: Ang IF output at ang 12 kHz IF ay nasubukan lamang sa mga simulated na signal at radyo. Sa unang pagsubok, tiyaking lumalabas sa tamang lugar ang isang istasyong alam ang frequency.

Kapag isinara ang window, pinapatay ang SDR kung hindi ito kailangan sa CW.

### IC-7610: I/Q mula sa USB 3 port para sa panadapter at skimmer

May **USB 3** na saksakan sa likod ng IC-7610 na nagpapadala ng I/Q ng receiver: 1,92 milyong sample bawat segundo, ibig sabihin mga **±960 kHz** sa paligid ng frequency ng radyo. Magagamit ito ng YA-CONTEST sa halip na SDRplay bilang pinagmumulan ng **panadapter** at ng mga **CW at RTTY skimmer**: parehong spectrum, waterfall, mga label ng spot, click = QSY, right-click = split, zoom. Sa HF halos buong banda ang nakikita; sa VHF, kapag ang radyo ay nasa IF ng transverter, ipinapakita ng iskala ang totoong mga frequency (144 MHz, hindi 28 MHz) dahil sa transverter ng radyo (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio**, Mga setting › Radyo, keyer at audio… › Transverter › Sa radyo). Gamit ang IC-7610, gumagana ang mga skimmer sa mga ±200 kHz sa paligid ng frequency ng radyo (ibinababa sa 480 kS/s ang I/Q para sa mga ito para hindi mabigatan ang PC). Ang CW channel sa diversity ay nananatiling sa SDRplay lamang.

**Ang kailangan.**

- Ang **D3XX driver ng FTDI** (ang USB 3 na saksakan ng IC-7610 ay isang FTDI FT60x chip, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Ang user ang nag-i-install nito mula sa site ng FTDI (pahinang «D3XX drivers»): sa Windows FTD3XX.dll, sa Linux libftd3xx.so, sa macOS libftd3xx.dylib. **Hindi ito kasama sa YA-CONTEST** at nilo-load lang ito ng programa kung naroon; kung wala, sinasabi ng IC-7610 panadapter na kulang ito at gumagana ang natitirang bahagi ng programa gaya ng dati. Ipinamamahagi rin ng Icom ang driver sa sarili nitong I/Q package para sa HDSDR (suriin sa naka-install na bersyon).
- Isang **mahusay na USB 3 cable** na nakakonekta **direkta** sa PC, walang hub. Kung mawala ang device pagkaraan ng ilang sandali, ikonekta muli ang cable o patayin at buhayin muli ang radyo.
- Ang CAT ng radyo na nakakonekta gaya ng dati (USB 2, LAN o COM): ang gitna ng spectrum ay ang frequency na nababasa sa CAT.
- Walang ibang programa (HDSDR o katulad) ang dapat magbukas ng I/Q port sa parehong oras.

**Mga setting** (**Impostazioni › Radio, keyer e audio… › Panadapter**):

- **Sorgente I/Q** (Pinagmumulan ng I/Q): piliin ang **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: D3XX library): walang laman = hahanapin ang library sa mga karaniwang path; kung hindi, ang file (hal. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) o ang folder na naglalaman nito. Nakasulat sa tabi kung natagpuan ang library;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: paglipat ng gitna) at **IC-7610: spettro invertito** (IC-7610: baligtad na spectrum): tingnan sa ibaba.

Sa pagbukas ng panadapter, binubuksan ng YA-CONTEST ang USB 3 na saksakan, binubuksan ang I/Q output ng radyo (CI-V command 1A 0B 01) at palagi itong pinapatay sa pagsara (1A 0B 00), pati kapag lumalabas sa programa. Kung wala ang radyo o natanggal ang cable, isinusulat ito ng panadapter at kusang sumusubok muli bawat 3 segundo. Kapag nagpalit ng frequency ang radyo, sinusundan ito ng gitna ng spectrum at dumudulas pagilid ang waterfall sa halip na magsimula muli.

**Susuriin sa unang pagsubok sa radyo.** Dalawang bagay ang hindi nasubukan nang walang IC-7610:

1. **Nasaan ang gitna.** Itinuturing ng YA-CONTEST na gitna ng I/Q ang frequency ng radyo na nababasa sa CAT (VFO MAIN). I-tune ang isang kilalang signal (isang beacon, carrier ng calibrator, istasyon sa CW na zero beat) at tingnan kung tumatama ang kulay-kahel na linya ng radyo sa signal. Kung lumilitaw na nailipat ang signal nang isang takdang halaga, isulat ang diperensya sa **spostamento del centro (Hz)** (positibo kung ang gitna ng I/Q ay nasa itaas ng frequency ng radyo). Suriin din kung sinusundan ng I/Q ang receiver na MAIN o SUB at ang frequency na ipinapakita ng radyo (halimbawa sa CW o may RIT); kung sinusundan nito ang SUB, panatilihin ang frequency ng trabaho sa MAIN.
2. **Baligtad na spectrum.** Itaas nang ilang kHz ang frequency ng radyo: dapat lumipat pakaliwa ang mga signal sa spectrum. O ilagay ang radyo nang ilang kHz sa ibaba ng isang kilalang signal: dapat itong lumabas sa kanan ng kulay-kahel na linya. Kung baligtad, lagyan ng tsek ang **spettro invertito**.

**Linux: mga pahintulot sa USB device.** Kung walang pahintulot, lumalabas ang IC-7610 pero hindi nabubuksan (sinasabi ito ng panadapter). Bilang administrator, gumawa ng file na `/etc/udev/rules.d/60-ic7610.rules` na may isang hanay na nagbibigay ng access sa grupo ng iyong user, hindi sa lahat (walang `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Pagkatapos ay `sudo udevadm control --reload-rules && sudo udevadm trigger`, suriin na kasapi ka ng grupo (`groups`; kung hindi: `sudo usermod -aG plugdev $USER` at mag-login muli) at ikonekta muli ang cable. Sa halip na `plugdev` maaari kang gumamit ng sariling grupo na ang user mo lang ang kasapi.

> ℹ Paalala: Ang protocol ng USB 3 na saksakan (mga CI-V command sa pipe 0x02, mga sagot sa 0x82, 16-bit na I/Q sa 0x84) ay ang idinokumento ng ic7610ftdi ni Christoph Berg DF7CB (lisensyang MIT). Kapag may YA_FAKE_IC7610=1 sa environment, gumagamit ang IC-7610 panadapter ng simulated na radyo, para masubukan ang interface nang walang radyo.

### Transverter

Sa **Impostazioni › Radio, keyer e audio… › Transverter** (Mga setting › Radyo, keyer at audio… › Transverter):

- **Sulla radio** (Sa radyo): gumagana ang radyo sa intermediate frequency (hal. 28 MHz) at dinadala ito ng transverter sa banda (hal. 144 MHz na may oscillator sa 116 MHz). Ipinapakita, itinatala at ipinapadala ng programa sa cluster ang tunay na frequency; kapag nagpalit ka ng frequency (band map, field ng callsign, macro) ang tamang intermediate frequency ang dumarating sa radyo.
- **SDR sulla IF della radio** (SDR sa IF ng radyo) (nakabukas bilang default): ang SDR na nakakonekta sa intermediate frequency ng transverter ng radyo ay gumagawa ng parehong pagbabawas, RF − oscillator: sa 144,350 MHz at oscillator na 116 MHz pupunta ang SDR sa 28,350 MHz, hindi sa 144,350.
- **Sull'SDR** (Sa SDR): isang SDR na tumatanggap sa likod ng sarili nitong transverter (nangingibabaw sa kahon sa itaas).
- **Oscillatore sopra** (Oscillator sa itaas): para sa mga transverter na ang tunay na frequency ay oscillator bawas IF.

### Mga beacon

Sa **Impostazioni › Radio, keyer e audio…** (Mga setting › Radyo, keyer at audio…) hinaharangan ng kahong **Beacon** (nakabukas bilang default) ang pag-transmit sa mga segment ng beacon: 144,400–144,500, 432,400–432,490 at 1296,800–1296,994 MHz (tunay na frequency, pati may transverter). Puwede kang pumunta roon para makinig at subukin ang frequency; kung susubukan mong mag-transmit (macro, CW, boses, TUNE) may lalabas na babala at hindi magta-transmit ang radyo.

### PTT at mga antala

| PTT | Paano |
|---|---|
| cat | CAT command sa radyo |
| dtr / rts | linya ng **Porta PTT** (PTT port); walang laman = ang port ng CW kung ang CW ay nasa DTR/RTS (hal. DTR = CW, RTS = PTT), kung hindi ay ang port ng CAT |
| vox | walang command mula sa programa |

| Antala | Default | Ginagawa |
|---|---|---|
| Ritardo PTT → CW | 50 ms | paghihintay sa pagitan ng PTT at unang CW na tanda (radyo at relay ng amplifier) |
| Ritardo PTT → RTTY | 150 ms | tono ng mark (AFSK) o PTT na sarado sa mark (FSK) bago ang unang karakter |
| Ritardo PTT → voce | 100 ms | sa window ng mga macro; binibilang ang bahaging hindi pa nahintay ng PTT |
| Coda del PTT | 30 ms | nananatiling sarado ang PTT pagkatapos ng dulo ng mensahe |

### TUNE

Ang button na **TUNE** ay nagpapadala ng carrier sa loob ng mga segundo ng **TUNE (secondi)** (TUNE sa segundo, default 5, mula 1 hanggang 60). Pindutin muli ang TUNE, o Esc, para huminto.

| Mode | Ano ang ipinapadala |
|---|---|
| CW, SSB | lumilipat ang radyo sa CW na nakapindot ang key; gamit ang audio keyer, tuloy-tuloy na tono sa pitch ng CW, nananatili ang radyo sa SSB |
| CW sa pamamagitan ng CAT lamang | nakapirming carrier sa RTTY, sa mark, may PTT |
| RTTY | sa AFSK, ang tono ng mark lamang; sa FSK, sarado ang PTT at nakapahinga ang linya sa mark |

Sa dulo ng pag-tune, bumabalik ang radyo sa dating mode.

### Mga amplifier

Seksyong **Amplificatore** (Amplifier) ng window ng radyo:

| Model | Koneksyon |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM serye S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, o network |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, o network |
| FlexRadio PowerGenius XL | network |

Lumalabas ang kalagayan sa ibabang bar: OPER/STBY/TX, banda, power, SWR, temperatura at anumang sira (may ⚠, sa kulay ng alarma). **Click** sa kalagayan: OPER/STBY. **Ctrl+click**: reset ng mga alarma. Gamit ang **Banda automatica** (Awtomatikong banda), sinusundan ng amplifier ang banda ng radyo, hindi kailanman habang nagpapadala.

> ⚠ Pansin: Ang mga protocol ng mga amplifier ay sinubok gamit ang mga simulator na binuo mula sa mga opisyal na dokumento, hindi sa totoong amplifier. Mga detalye sa `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Mga banda ng amplifier

Gumagana lang ang amplifier sa mga **pinapayagang** banda: ang mga sakop ng modelo, bawas ang mga ibinubukod mo sa **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Mga setting › Radyo, keyer at audio… › Amplifier › Mga bandang hindi isinasama para sa amp) (halimbawa ang 6 m na walang antena, o ang 60 m kung ayaw mo ng amp doon: sa Italab dumaraan ang 60 m sa filter ng 40 at ikaw ang magpapasya).

| Modelo | Mga sakop na banda |
|---|---|
| ACOM serye S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, kasama ang 60 m |
| ACOM 2000A | 160–10 m, wala ang 60 at 6 m |
| PowerGenius XL | 160–6 m, wala ang 60 m |

Kapag lumipat ang radyo sa bandang hindi pinapayagan, ayon sa **Fuori dalle bande ammesse** (Labas sa pinapayagang banda):

- **STBY automatico** (Awtomatikong STBY) (default): napupunta ang amp sa STBY at nagta-transmit nang wala ito; walang band command papunta sa bandang iyon. Bago ang bawat transmission ng programa (CW, RTTY, boses, CW keyboard) hinihintay ng programa na kumpirmahin ng amp ang STBY: kung hindi ito makumpirma sa loob ng isang segundo, hindi magta-transmit.
- **Blocca la trasmissione del programma** (Harangan ang transmission ng programa): walang PTT hanggang hindi ka bumabalik sa pinapayagang banda.
- **Solo avviso** (Babala lang).

Sa **Rimetti OPER** (Ibalik ang OPER) kusang bumabalik ang amp sa OPER pagbalik sa pinapayagang banda, pero kung ang programa lang ang naglagay ng STBY, walang alarma at pagkatapos makumpirma ng amp ang tamang banda. Hindi kailanman nagpapadala ng band, STBY o OPER command habang nagta-transmit.

Ang mga banda ng contest ay **hindi kailanman humaharang** sa amplifier: sa labas ng contest nag-o-operate din para sa mga award, kasama ang WARC at 60 m. Sa **Avvisa quando la banda non è del contest aperto** (Magbabala kapag ang banda ay hindi sa nakabukas na contest) babala lang ang lumalabas.

> ⚠ Pansin: Kinokontrol lang ng programa ang mga transmission na dumaraan dito. Ang PTT na pedal, VOX o key na nakakonekta sa radyo, at ang mga amplifier na kusang sumusunod sa radyo (CAT, BCD, Flex), ay nakakalusot sa kontrol: ang kaya lang ng programa ay ilagay ang amp sa STBY. Para sa tiyak na pagharang kailangan ng hardware (halimbawa ang INHIBIT line ng KPA500 at KPA1500).

#### ACOM 2000A: pag-init, mataas na boltahe at «non risponde» (hindi sumasagot)

Sa pag-on, umiinit ang mga tubo ng 2000A nang **2 at kalahating minuto** (manwal ng ACOM, par. 4.1; mas maikli kung bubuksan mo ulit sa loob ng isang minuto mula sa pag-off). Sa panahong ito nananatili ang amplifier sa STBY at radyo lang ang nagpapadala.

- Sa bar sa ibaba lumalabas ang **RISCALDAMENTO 2:13** (pag-init) na may countdown. Nagsisimula ang countdown sa mensaheng «accensione eseguita» (naka-on na) ng amplifier, o sa pulse ng pag-on na ipinadala ng programa.
- **Nananatiling naka-lock ang OPER** hangga't hindi kinukumpirma ng amplifier ang mataas na boltahe: mensaheng «HV ON», paglipat sa OPERATE, o sukat ng mataas na boltahe na higit sa 1000 V. Kung umabot sa zero ang countdown nang walang kumpirmasyon, ipinapakita ng bar ang **RISCALDAMENTO: attesa alta tensione** (pag-init: naghihintay ng mataas na boltahe) at naka-lock pa rin ang OPER. Ipinapakita ng click sa OPER ang dahilan.
- Kung kumonekta ang programa sa isang 2000A na naka-on na, dumarating ang mataas na boltahe sa loob ng ilang segundo mula sa mga sukat (pares na «pl» sa default na mga sukat). Hangga't hindi ito dumarating, ipinapakita ng bar ang **HV non confermata** (hindi kumpirmado ang HV).
- Pagkatapos i-off (command o button ng remote) lumalabas ang **RAFFREDDAMENTO** (pagpapalamig) na may lumipas na minuto: umiikot ang mga fan hanggang kusang mamatay ang amplifier.

**Amplificatore non risponde: è acceso?** (Hindi sumasagot ang amplifier: naka-on ba?) Kung walang ipinapadala ang amplifier (ACOM S o 2000A) nang 5 segundo, lumalabas ang babalang ito. Kung kaya itong i-on ng programa (mga linyang DTR/RTS, default ang dalawa), may button ang babala na **Accendi** (I-on): nagpapadala ito ng pulse sa mga linyang DTR/RTS ng port (3 segundo para sa 2000A, 1 para sa S). Walang command sa pag-on ang protocol ng 2000A: kailangan ang cable na nagdadala ng DTR/RTS sa input ng pag-on. Habang tahimik ang amplifier, ang **click sa estado** ng amplifier ay nag-o-on din nito sa halip na OPER/STBY. Pagkatapos ng iniutos na pag-off hindi lumalabas ang babala, pero nananatili ang click para mag-on.

**Mga mensahe ng error ng 2000A.** Ipinapadala ng amplifier ang mga error bilang numero (Exx) at parameter. Hindi sinasabi ng protocol o ng opisyal na manwal kung aling teksto ang katumbas ng bawat numero, kaya ipinapakita ng bar ang «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Error Exx, parameter yy: nasa display ng remote ng ACOM ang mensahe). Nasa display ang totoong teksto. Sa ibaba, ang mga mensahe ng talahanayan 8-1 ng manwal ng ACOM 2000A (Hulyo 2020), isinalin, kasama ang inirerekomendang lunas. Ang mga babalang V1–V4 (alisin ang drive, sobrang taas na drive, nawalang data ng user, babala sa baterya) ay may sarili nang pangalan.

| Mensahe sa display | Sa Tagalog | Ano ang gagawin |
|---|---|---|
| ADC - OVERFLOW | lampas sa scale ang A/D converter | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | sira ang antenna control unit | suriin ang cable sa pagitan ng INTERFACE socket at ng antenna unit |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | sarado (o bukas) ang antenna relay kung kailan hindi dapat | CTR |
| ARC FAULT | arc (kislap) | subukan ulit; suriin ang cable, switch, antenna at ground (maluwag na contact, insulation) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | awtomatikong proteksyon: inalis ang drive | hindi inalis ang drive sa loob ng 10 s pagkatapos ng «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | sira ang band switch | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | sira o sobrang baba ng bias voltage | SP5; CTR |
| CAT CONNECTION FAULT | sira ang koneksyong CAT | suriin ang CAT cable at ang mga CAT setting ng amplifier at radyo |
| COVER INTERLOCK OPEN | bukas ang safety switch ng takip | suriin ang takip; SP5 |
| DETECTED RF POWER AT WRONG TIME | may RF sa maling sandali | power na na-induce ng kalapit na transmitter? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | nasa labas ng saklaw ang frequency ng drive | suriin ang frequency ng radyo; SP5 |
| DRIVE POWER TOO HIGH | sobrang taas ng drive | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | sobrang current ng screen grid / plate | RPA |
| FREQUENCY VIOLATION | hindi pinapayagang frequency | kailangan ang pag-enable ng dealer para sa bandang iyon (lisensya) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | sobrang init ng hanging lumalabas sa harap / likod na tubo | malinis ang mga pasukan ng hangin (likod) at labasan (sa ibabaw ng mga tubo); RPA |
| G1: EXCESSIVE GRID CURRENT | sobrang current ng control grid | RPA |
| G2: CURRENT TOO HIGH | sobrang taas ng current ng screen grid | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | sira ang circuit ng screen grid | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | sobrang taas / baba ng boltahe ng screen grid | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | current / boltahe ng filament na lampas sa limitasyon | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | naka-on ang filament bago magsimula ang oras ng paghihintay | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | sobrang taas / baba ng mataas na boltahe | RETE |
| HV TOO LOW AT POWER ON | sobrang baba ng mataas na boltahe sa pag-on | suriin ang koneksyon ng transformer (manwal ng ACOM, par. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | may current ng screen grid / control grid / plate kahit dapat ay zero | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | sarado ang input relay kahit dapat ay bukas | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | sira ang LOAD / TUNE capacitor | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | nawala ang naka-save na data: suriin ang baterya | manwal ng ACOM, par. 8.2 |
| LOW BATTERY DATA IS IN DANGER | mahina ang baterya, nanganganib ang data | manwal ng ACOM, par. 8.2 |
| LOW AIRFLOW | kulang ang daloy ng hangin | malinis ang mga pasukan ng hangin; RPA |
| LOW GAIN | mababang gain | RPA; suriin ang cable sa pagitan ng output ng radyo at input ng amplifier |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | conflict ng microprocessor / sira ang QSK | SP5 (para sa QSK, CTR din) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | sobrang taas / baba ng boltahe ng mga motor | RETE (kung sobrang baba: suriin din ang transformer) |
| REFLECTED POWER TOO HIGH | sobrang taas ng reflected power | suriin ang cable, switch, antenna at ground; i-adjust ang antenna para sa pinakamababang SWR o gumamit ng tuner; subukan ang ibang antenna; RF na na-induce ng kalapit na transmitter? |
| REMOVE AND REDUCE DRIVE POWER | alisin at bawasan ang drive | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF sa plate / sa grid kahit dapat ay zero | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | may screen voltage bago matapos ang paghihintay | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | panloob na supply na lampas sa limitasyon | RETE |

Mga daglat: **SP5** = i-off ang amplifier nang 5 minuto at subukan ulit; **RPA** = bawasan ang drive ng radyo at gawin ang AUTO TUNE; **RETE** = suriin ang boltahe ng mains at kung tugma ito sa voltage selector; **CTR** = suriin ang control cable mula sa radyo papunta sa input na KEY-IN.


### Mga rotator

Isa hanggang apat na rotator, sa **Mga setting › Mga antenna rotator…**. Kusang nagiging rotator 1 ang rotator na na-configure sa mga naunang bersyon. Kung walang rotator, mananatiling tulad ng dati ang pangunahing window.

| Uri | Koneksyon |
|---|---|
| YA-ROT sa PC na ito | mga UDP command sa port 12000 at ibinabalik na posisyon sa 12001 (sa YA-ROT dapat naka-on ang pakikinig na «PstRotator») |
| YA-ROT server sa network | rotctld protocol: port 4533 para sa unang rotator, 4534 para sa ikalawa… |
| Remote na istasyon (IP-TRX-CTRL) | rotator 1–4 ng server, o lahat nang sabay-sabay, sa koneksyon din ng radyo (server 0.6.5 o mas bago) |
| Hamlib | Hamlib model ng rotator at port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | serial port |
| PstRotator | mga UDP command (default 127.0.0.1:12000) |
| N1MM format | UDP, port 12040 |

**Para sa bawat rotator**: pangalan, kulay (karayom at lobe sa mapa), **mga bandang sakop** (walang tsek = lahat), lapad ng lobe, antenna na dalawang direksyon, pagtatama ng basa, **offset** kapag sabay-sabay na iniikot (180 = antenna na baligtad ang pagkakabit), elevation (kung mayroon ang rotator). Pinaaandar at pinahihinto nang dahan-dahan ng **Rampa ng bilis** ang rotator: 50% ng bilis, saka 75%, saka 100%, at baligtad bago makarating, na ikaw ang pumipili ng segundo ng bawat bahagi. Gumagana sa Yaesu GS-232B at rotctld (YA-ROT server): walang utos sa bilis ang ibang controller.

**Panel.** Isang linya sa ilalim ng strip ng radyo: sa kaliwa ang rotator na kinokontrol (**Lahat** = mga rotator ng ginagamit na banda), ang mga degree na manu-manong itina-type (kung may elevation: `120/35`), **±°** (mga hakbang na 1, 2, 5 at 10 degree sa dalawang panig: nadaragdag ang sunud-sunod na click), **→ DX**, **LP** (long path), **⟲** at **⟳** (malayang pag-ikot) at **STOP**; pagkatapos ay isang kahon bawat rotator na may compass rose, posisyon, destinasyon at, kung mahigit sa isa, ang sariling **→ DX** at **STOP** nito. Ino-off ito mula sa tab na **Mga opsyon**. Sa **malayang pag-ikot**, iikot ang antenna sa panig na iyon hanggang pindutin mo ang STOP, o hanggang dulo ng ikot o gilid ng ipinagbabawal na sektor; kailangan ng rotator na nagsasabi ng posisyon nito. Mula 50 MHz pataas, sa tabi ng STOP ay lumalabas ang babala kapag wala sa beam ang na-type na istasyon, o kaya ang direksiyong ipinapayo ng VHF module: dinadala ng **Ipihit** ang antenna roon. Kapag naka-on sa mga opsyon ang **Malakas na hangin** (naka-off bilang default), binabasa ng programa ang hangin mula sa Open-Meteo tuwing 15 minuto at, kapag lampas sa hangganan, iminumungkahing ihanay ang antenna sa hangin; hindi nito ito ginagalaw nang kusa.

| Key | Ginagawa |
|---|---|
| Alt+L / Alt+Shift+L | iniikot ang mga rotator ng banda papunta sa istasyon sa field ng call sign / long path |
| Ctrl+Shift+B | **pinahihinto ang lahat ng rotator** |

**Mga bawal na sektor.** Isinusulat sa degree, pakanan (clockwise) at pinaghihiwalay ng «;»: `300-20; 90-110`. Hindi pumupunta roon ang rotator at, kung direktang kinokontrol, pumipili ito ng daang hindi tumatawid doon; kung wala, hindi ito gagalaw at sasabihin ito ng programa. Sa YA-ROT, PstRotator, N1MM format at remote na server, destinasyon lang ang sinusuri, dahil sila ang nagpapasya sa daan.

**Kaligtasan.** Kung inutusan ang rotator ngunit hindi nagbago ang posisyon sa loob ng 10 segundo, o mahigit 120 segundo na itong umiikot, pinahihinto ito ng programa at nagbababala (**Naka-stuck na rotator** at **Pinakamatagal na ikot**, 0 = naka-off ang pagsusuri). Kailangan ng rotator na nagsasabi ng posisyon nito.

Kung hindi man lang umandar ang rotator, maaaring nawala ang command: inuulit ito ng programa nang dalawang beses, na may babala, bago ito pahintuin. Pareho pa rin ang kabuuang oras bago huminto.

> ⚠ Mahalaga: Ang STOP at mga pagsusuri ng programa ay hindi kapalit ng mga limit switch ng rotator.

**Awtomatikong pag-ikot** (tab na **Mga opsyon**): magkahiwalay na pinipili para sa HF, para sa 50 at 70 MHz, at mula 144 MHz pataas, sa pagitan ng **hindi kailanman**, **kung wala lang sa beam**, at **palagi**. Sa HF, **hindi kailanman** ang default, at ang dating naka-on nito ay naka-on pa rin mula 50 MHz pataas. Kapag kilala ang locator ng istasyon sa field ng call sign (tina-type, mula sa call history o mula sa KST chat), pagkalipas ng 1,2 segundo nang walang pagta-type, iikot ang rotator patungo rito; hindi ito gumagalaw para sa pagkakaibang mas mababa sa 3°. Sa mga contest via Buwan, hindi ito kailanman umiikot nang kusa: naroon ang **Buwan** sa panel ng rotator. Sa isang click, susundan ng antenna ang Buwan, sa azimuth at, kung mayroon ang rotator, sa elevation, at lumilipat tuwing 2° (nasa mga opsyon ang hakbang at pinakamababang elevation); kung mababa ang Buwan, hinihintay itong sumikat. Pinapatay ng STOP, o ng anumang ibang utos sa rotator, ang pagsubaybay. Lumalabas ang button sa mga contest na may EME o MOON sa pangalan, gaya ng ARRL EME.

**Saklaw ng ikot at overlap.** Bilang default, mula 0 hanggang 360° ang simula at dulo ng saklaw ng ikot. May mga rotator na umiikot nang higit sa isang buong ikot, hanggang 450° (hal. Yaesu G-450/G-800/G-1000 na may GS-232, maraming SPID): kapag lampas sa 360 ang **Dulo ng saklaw ng ikot**, kinukuha ng programa ang **pinakamaikling daan** mula sa kasalukuyang posisyon. Kung nasa 400° ang antenna (ibig sabihin 40° sa overlap) at humingi ka ng 30°, pupunta ang rotator sa 390° sa halip na bumalik nang 370°; mula 350° papuntang 10° dumaraan ito sa hilaga at humihinto sa 370°. Para ito sa GS-232, SPID, EasyComm at Hamlib (tiyaking tumatanggap ang modelo ng higit sa 359°). Ang **Hangganan ng ikot sa Timog** ay para sa mga rotator na tumatawid sa hilaga. Kusang hinahawakan ng YA-ROT, PstRotator at remote na server ang saklaw ng ikot.

### SO2R: OTRSP na device

Kinokontrol ng YA-CONTEST ang mga SO2R switch gamit ang protocol na **OTRSP** (Open Two Radio Switching Protocol ni K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI at mga katulad. Itinatakda ito sa **Impostazioni › Radio, keyer e audio › SO2R** (Mga setting › Radyo, keyer at audio › SO2R).

| Kahon | Default | Ginagawa |
|---|---|---|
| Dispositivo | wala | OTRSP |
| Porta COM del dispositivo | | serial port (pati virtual) ng switch |
| Velocità | 9600 | 9600 8N1 ayon sa protocol |
| Cuffie | ang radyong may focus lamang | mono (RX1/RX2), stereo na nasa kaliwa ang radyo 1 (RX1S/RX2S), baligtad na stereo (RX1R/RX2R) |
| Banda al dispositivo | naka-off | sa bawat pagpapalit ng banda nagpapadala ng BAND1 at AUX1 na may BCD code ng Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), para sa mga auxiliary output na ginagamit bilang band decoder |

Ano ang ginagawa ng programa:

- Sa pagsisimula hinihingi nito ang pangalan at firmware (**?NAME**, **?FW**) at ipinapakita sa bar; may mga device na hindi sumasagot, at ipinapadala pa rin ang mga command. Pagkatapos ay ipinapadala ang **TX1** at ang pagpili ng headphone para sa radyong may focus.
- **Bago ang bawat pagpapadala** ng programa (CW, RTTY, boses, TUNE) inililipat nito ang transmit focus sa radyong nagpapadala (TX1/TX2) at naghihintay ng 20 ms para sa mga relay. **Hindi kailanman habang nagpapadala**: tinatanggihan ang command.
- Sinusundan ng headphone ang radyong may focus, sa napiling paraan. Kung hindi kaya ng device ang stereo, o ang baligtad, ginagamit nito ang kaya nito (patakaran ng protocol).
- Kung humiling ang device na putulin ang pagpapadala (event na **$AB**, halimbawa dahil nagpalit ka ng radyo mula sa panel nito habang naka-PTT), pinuputol ito ng programa.
- Maaaring dumaan ang PTT at CW sa mga linyang RTS (PTT) at DTR (CW) ng parehong port: piliin ang port na iyon para sa PTT (rts) at sa CW (dtr) sa tab na **Trasmissione** (Pagpapadala).

**Prova manuale** (Manu-manong pagsubok): ang button na **Prova manuale…** (Manu-manong pagsubok…) ay nagbubukas ng panel na may TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, ang output na AUX1 at ang mga query na «?» (ping), ?NAME, ?FW, ?TX at ?RX. Sa ilalim ay ang log ng dumaraan sa port. Ginagamit nito ang device na naka-on na, o binubuksan ang port na pinili sa window.

> ⚠ Pansin: Sa ngayon **isang radyo lang** ang kinokontrol ng YA-CONTEST: laging nasa radyo 1 ang focus, at sinusubok lang ang radyo 2 mula sa manu-manong panel. Para sa kumpletong SO2R kulang pa ang ikalawang radyo (CAT), ang ikalawang entry line, ang mga key para magpalit ng focus at stereo (gaya ng Ctrl+Alt ng DXLog) at ang salitang CQ sa dalawang radyo. Sinubok ang protocol gamit ang simulated na device, hindi sa totoong switch.

## 11. Cluster at mga spot

Sa **Impostazioni › Rete…** (Mga setting › Network…), seksyong **Cluster / RBN / skimmer**, pumili ng node mula sa listahan: 58 pampublikong node na may CW/RTTY skimmer (file na `data/clusters.csv`), una ang mga RBN server, pagkatapos ang mga node sa Italya, ang mga sa Europa at ang iba pang bahagi ng mundo. Katabi ng pangalan ang uri ng skimmer. O pumili ng isa sa dalawang **indirizzi tuoi** (iyong mga address, host:port). Gamit ang **Connetti all'avvio** (Kumonekta sa pagsisimula), kumokonekta ang programa gamit ang iyong call sign; naka-off ito bilang default.

| Aktibidad | Inirerekomendang node |
|---|---|
| CW contest | malapit na node na may CW skimmer |
| RTTY contest | `telnet.reversebeacon.net:7000`, o cluster na naka-enable ang RTTY (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Sa contest, ang daloy ng RBN ay daan-daang spot bawat minuto: mas mabuti ang malapit na node na may filter sa panig ng server. Ang mga command ng filter ay nasa `docs/CLUSTER.md`.

### Ang bandmap

Ipinapakita ng panel na **Bandmap e cluster** ang mga spot ng kasalukuyang banda sa huling 30 minuto (hanggang 200) sa kani-kanilang frequency, sa isang patayong ruler gaya ng sa QARTest:

- **ruler sa kaliwa** na may mga frequency; **click sa ruler**: lilipat ang radyo sa frequency na iyon (sinasabi ng tooltip sa ilalim ng mouse kung saan);
- **kulay-kahel na linya**: ang frequency ng radyo; sinusundan ito ng band map;
- **gulong ng mouse**: ini-scroll ang banda; **Ctrl + gulong** o ang mga button na **+ / −** sa pamagat: zoom (nananatili ang napili);
- hindi nagpapatong ang magkakalapit na label: bumababa sila nang isang linya, na may guhit na nakaturo sa tunay na frequency;
- sa lahat ng awtomatikong layout, ang band map ang unang column sa kaliwa;
- **Ctrl+A**: ipinapakita o itinatago ang band map (sa malaking layout nagsasara ang column at lumalapad ang log);
- sa **Impostazioni › Rete…** (Mga setting › Network…), seksiyong **Band map**: ang **pagkakasunod** (pataas o pababang frequency mula itaas hanggang ibaba) at ang **mga bakanteng puwang**: kung naka-check ang kahon, kinukulayan ng napiling kulay ang mga bahagi ng banda na hindi bababa sa 500 Hz (CW, RTTY, digital) o 3,5 kHz (SSB, AM, FM) ang layo sa anumang spot (default na transparent na berde, #3338B000); doon binabago ang dalawang value. Kinukuwenta lang ang mga ito mula sa mga natanggap na spot: ang puwang na walang spot ay hindi tiyak na bakante sa ere;

- mga kulay gaya ng sa N1MM: berde ang may halagang hindi bababa sa dalawang magkaibang multiplier, pula ang may halagang isa, mapusyaw na asul ang mga bago, kulay-abo at may guhit ang mga dupe; malabong kulay-abo (walang guhit) ang mga istasyong hindi ka pinapayagan ng patakaran na kontakin (ARRL DX mula sa Italy: ang mga hindi W/VE). Nananatili silang nakikita, binibilang na okupadong frequency sa mga bakanteng puwang para sa CQ at nilalaktawan sila ng Ctrl+Up/Down; kinukuwenta muli ang kalagayan batay sa log sa bawat pagbabago, ayon sa banda at ayon sa mode; Litaw ang mga multiplier: callsign sa buong berde o pulang background.
- **mahalaga ang komento ng spot**: binabasa rito ng programa ang mga value ng exchange na kailangan ng bukas na contest at ginagamit ang mga ito para sabihin kung multiplier ang spot. Kinikilala nito ang mga reference ng IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), ang mga locator («JN61FW»; kapag may dalawang locator sa anyong «IO91<ES>JN70», ang ikalawa ang ginagamit, ang sa na-spot na istasyon), ang mga CQ zone («Z14», «zone 14», «CQZ 14») at ITU zone («ITU 28»), ang mga code sa mga listahan ng contest (probinsya, estado ng US, probinsya ng VE, seksyon…) kapag iisa lang ang nasa komento o naroon ang keyword («PROV NA», «STATE IN», «DOK P03»). Ang mga karaniwang salitang kahawig ng code (IN, OR, ME, NA, TO…) ay tinatanggap lang pagkatapos ng keyword. Ang sinabi ng isang spot ay nananatiling alam para sa istasyon kahit dumating ang kasunod na spot na walang komento (hal. mula sa RBN); kung walang sinasabi ang komento, ang log, call history, bansa (IOTA) at mga kilalang locator ang ginagamit;
- sa mga IOTA contest, nasa tabi ng callsign ang nabasang reference; kung nakuha na ang multiplier sa mode ng spot pero kulang pa sa kabilang mode sa parehong banda, lumalabas ang **→SSB** (o **→CW**), at pagdating ng spot ay may maikling mensahe sa ibaba («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Umiiral ito para sa lahat ng contest na ang mga multiplier ay binibilang ayon sa mode;
- hindi pumapasok ang mga spot ng mga bandang wala sa contest; hindi ipinapakita ang mga spot ng mga mode na wala sa contest (ang mode ay ang idineklara ng spot, kung wala ay hinuhulaan mula sa frequency);
- **click** sa isang spot: QSY, call sign sa field at paglipat sa S&P, tulad ng N1MM;
- **Ctrl+Up / Ctrl+Down**: naunang o susunod na spot sa banda, nilalaktawan ang mga dupe at ang mga spot na itinago ng mga filter;
- **habang nagpapadala** (CW, RTTY o voice message, CW keyboard, saradong PTT, o radyong nagsasabing nasa TX ito) ang click sa mga spot at sa ruler, Ctrl+Up/Down, ang click sa mga label at sa spectrum ng panadapter at ang mga QSY na hiniling ng VHF module ay **hindi naglilipat ng radyo**: lumalabas lang ang babalang «In trasmissione: QSY bloccato» (nagpapadala: naka-block ang QSY). Kaya ang isang pabayang click ay hindi nagpapalit ng frequency (at ng banda ng amplifier o ng band decoder) habang lumalabas ang RF.

**Mga filter.** Ang button na **Filtri** (Mga filter) sa pamagat ng band map ay nagbubukas ng menu; nananatili ang mga pinili mula sa isang pagsisimula hanggang sa susunod at umiiral din sa mga label ng panadapter (at ng panadapter ng VHF module) at sa Ctrl+Up/Down:

- **Ipakita ang mga nakontak sa kanilang frequency**: ang mga istasyong nakontak sa S&P ay nananatili sa band map kung saan mo sila nakontak, sa tagal na pinili sa **Panatilihin ang mga nakontak nang** (default na 1 oras). Kung sinasabi ng spot ng cluster na nasa iba sila, inililipat agad. Hindi minamarkahan ang mga QSO sa Run: sa iyo ang frequency doon;
- **Markahan ang mga boses na nakikita sa panadapter (SSB?)**: tingnan ang panadapter;
- **Itapon ang mga spot na FT8 at FT4**: naka-on bilang default, inaalis ang mga spot na ipinapadala nang dose-dosena sa iisang frequency ng mga FT8 skimmer ng ilang cluster. Nakikilala ang mga ito sa mode, sa komento o sa frequency. Hindi ito umiiral kung nagtatrabaho ka sa FT8 o FT4 o sa contest na digital lang;
- **Nascondi i doppi** (Itago ang mga dupe);
- **Nascondi i già collegati (banda e modo)** (Itago ang mga nakontak na, banda at mode): pati ang mga istasyong papayagan ng patakaran na kontakin ulit;
- **Solo moltiplicatori** (Mga multiplier lamang);
- **Punti minimi** (Pinakamababang puntos): ang mga spot lang na magkakahalaga ng kahit ganoong puntos (nawawala ang mga istasyong hindi makokontak);
- ang mga **pinagmulan**: mga spot ng cluster, RBN at skimmer ng cluster, skimmer ng PC na ito, ON4KST chat (panadapter lamang);
- **Mostra tutto** (Ipakita lahat) ay nag-aalis ng mga filter.
- **Magbabala kapag na-spot ako**: babala kapag lumabas ang call sign mo sa cluster habang tumatawag ka ng CQ, lalo na kung mali ang frequency o call sign. Default na naka-on. Kung ipinagbabawal ng patakaran ng kategorya mo ang cluster, huwag itong gamitin.

Kapag may naka-on na filter, naka-bold ang button at sinasabi kung ilang spot ang itinatago nito, hal. «Filtri (12)». Nananatiling nakikita ang mga kulay-abong istasyong hindi makokontak hangga't hindi sila inaalis ng filter. Ang mga nakatagong spot ay **binibilang pa rin** bilang okupadong frequency sa mga bakanteng puwesto para sa CQ: ang nakatagong dupe ay hindi nagpapalabas ng bakanteng puwesto kung saan may tao sa ere.

Kapag walang cluster, sinasabi ng panel ang «Cluster non collegato: Impostazioni › Rete.» (Hindi nakakonekta ang cluster: Mga setting › Network).

**Pagpapadala ng spot.** Ang macro na `{SPOT}` (default CW F10) ay nagpapadala ng `DX frequenza nominativo` para sa call sign sa field.

### Pagbubukas ng banda (mula sa mga spot)

Ipinapakita ng **View › Pagbubukas ng banda (mula sa mga spot)…**, para sa bawat HF band at kontinente, kung ilang magkakaibang istasyon ang narinig mula sa kontinente mo sa huling 10 minuto at ang takbo sa huling 3 oras. Kapag hindi bababa sa 5 istasyon, naka-highlight ang banda: bukas ito. Ang click sa banda ay naglilipat ng radyo roon. Kailangang nakakonekta ang cluster, mas mabuti kung may RBN.

### Saan ako naririnig (RBN)

Ipinapakita ng **View › Saan ako naririnig (RBN)…** kung aling mga skimmer ang nakaririnig sa CQ mo: sa bawat banda at kontinente, kung ilan sa huling 15 minuto, ang median na lakas ng signal at ang takbo sa huling 3 oras. Nasa ibaba ang listahan ng mga skimmer, mula sa pinakamalakas. Magagamit ito sa pagpili ng banda at antenna, o para makita kung mas mabuting lumipat ng frequency. CW at RTTY lang ang naririnig ng mga skimmer, at kailangan ng cluster node na nagpapadala ng mga RBN spot.

## 12. Multi-operator

Ang ilang kopya ng YA-CONTEST sa network ay nagsasalo sa log, na may interlock sa pagpapadala. Itinatakda ito sa **Impostazioni › Rete…** (Mga setting › Network…), seksyong **Multi-operatore (più PC in rete)** (Multi-operator, ilang PC sa network).

1. Binubuksan ng lahat ng istasyon ang parehong contest.
2. Sa isang istasyon: naka-on ang **Collega più postazioni** (Ikonekta ang ilang istasyon), **Questa postazione** (Ang istasyong ito) = principale (pangunahin).
3. Sa iba: secondaria (pangalawa), kasama ang **Indirizzo della principale** (Address ng pangunahin, hal. 192.168.1.10).
4. Ibang **Nome della postazione** (Pangalan ng istasyon) sa bawat isa (hal. RUN1, MULT; walang laman = pangalan ng PC).
5. Parehong **Porta TCP** (TCP port, default 12070) at parehong **Parola segreta** (Lihim na salita) sa lahat.
6. **Trasmettitore** (Transmitter): 1 (run) o 2 (mult / TX2).

Ang mga QSO ng bawat istasyon ay dumarating sa log ng iba; pati ang mga pagbabago at pagbura. Ang log na may laman na ay nagsisimula sa unang synchronization. Lumalabas sa ibabang bar ang kalagayan ng koneksyon at ang mga natanggap na chat message. Katabi ng log ay ang file na `.multiop.json` na may kalagayan ng pagsasalo. Sa mga contest na may serial number, ang numero ay **inirereserba mula sa pangunahing istasyon** kapag ipinadala mo ang exchange (sa phone, kapag lumipat ka mula sa callsign papunta sa exchange): iyon ang napupunta sa log, at hindi kailanman magpapadala ng parehong numero ang dalawang operator. Kung hindi matuloy ang QSO, mananatiling puwang sa serye ang numero. Kung hindi sumasagot ang pangunahing istasyon, sinasabi ng isang babala na ang counter ng PC na iyon ang ginagamit.

### Mga patakaran sa pagpapadala

Kapag ang **Regole di trasmissione** (Mga patakaran sa pagpapadala) ay nasa «Automatica (dal contest e dalla categoria)» (Awtomatiko, mula sa contest at kategorya), ang mga patakaran ay galing sa regulasyon ng bukas na contest at sa kategorya (kabanata 4):

| Kategorya | Contest | Mga patakaran |
|---|---|---|
| single-op | lahat | Multi-Single (10 minuto): isang signal sa isang pagkakataon |
| MULTI-OP, LIMITED o UNLIMITED | lahat | walang limitasyon (multi-multi): isang signal bawat banda |
| MULTI-OP, TWO | CQ WW, CQ WPX | Multi-Two ng contest: dalawang signal sa magkaibang banda, 8 pagpapalit ng banda bawat oras ng orasan bawat transmitter |
| MULTI-OP, TWO | iba pa | pangkalahatang Multi-Two (8 pagpapalit/oras bawat TX) |
| MULTI-OP, ONE | CQ WW, CQ WPX, ARRL DX | Multi-Single na may mult station sa ibang banda para lamang sa mga bagong multiplier, patakarang 10 minuto |
| MULTI-OP, ONE | IARU HF, WAE, All Asian | isang signal sa isang pagkakataon, 10 minuto bawat banda, walang mult station |
| MULTI-OP, ONE | WW Digi | isang signal sa isang pagkakataon, hanggang 8 pagpapalit ng banda bawat oras |
| MULTI-OP, ONE | iba pa | Multi-Single (10 minuto) |

Sinasabi ng window kung aling patakaran ang umiiral sa bukas na contest. Ang ibang item sa listahan ay nagpupuwersa ng isang regulasyon.

Bago ang bawat pagpapadala (macro, boses, TUNE, CW keyboard), humihingi ng pahintulot ang istasyon; kung hindi pinapayagan ng mga patakaran, hindi nagsisimula ang pagpapadala at sinasabi ng ibabang bar kung bakit. Ang istasyong TX2 ay nagpapadala lamang kung bagong multiplier ang kasalukuyang call sign, kung saan hinihingi ito ng patakaran.

> ⚠ Pansin: Ang mga patakaran ng ARRL DX, WAE, All Asian at WW Digi ay may marka sa code na dapat pang suriin laban sa kasalukuyang regulasyon.

## 13. Network: Club Log, QRZ, QLog, online na iskor, WSJT-X

Lahat ay nasa **Impostazioni › Rete…** (Mga setting › Network…); sa OK, muling nagsisimula ang mga koneksyon.

### Ibang mga programa (UDP)

**Messaggi UDP come N1MM** (Mga UDP message gaya ng N1MM) (papunta sa 127.0.0.1:12060): RadioInfo at mga spot, para sa mga programang gaya ng HamContestMap, rotator, estadistika at **band decoder sa network**. Ang mga QSO ay ipinapadala sa mga daanan ng pagpapadala. Pinaghihiwalay ng espasyo ang maraming destinasyon, hal. `127.0.0.1:12060 192.168.1.255:12060` (ang ikalawa ay ang broadcast ng network sa bahay).

Ang **RadioInfo** ay ipinapadala **agad** sa bawat pagpapalit ng banda, mode, pagpapadala (simula at katapusan ng TX), split o TX frequency, Run/S&P, at kapag gumalaw ang frequency nang higit sa threshold na **RadioInfo subito oltre (Hz)** (RadioInfo agad kapag lumampas sa, Hz) (default 1000 Hz; nagsasama-sama ang maliliit na galaw). Ang madalas na pagbabago, gaya ng mabilis na pag-ikot ng VFO, ay pinagsasama: hanggang 5 packet bawat segundo, at laging ipinapadala ang huling estado. Kung walang pagbabago, ipinapadala pa rin ito bawat 10 segundo, gaya ng N1MM. Ang packet ay may mga field ng dokumentasyon ng N1MM: `Freq` at `TXFreq` sa **sampu-sampung Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` at `FocusRadioNr` (sa ngayon 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (ang operator na naka-duty), `FunctionKeyCaption` (ang huling F key na ginamit), `RadioName` at `IsConnected` (ang radyong nakakonekta sa CAT).

**Mga band decoder sa network.** Ang mga band decoder na nagbabasa ng RadioInfo ng N1MM, gaya ng **StationLink 8** at **GhostBD** ng HRS (Ham Radio Server), ay nagpapalit ng antenna at filter batay sa `Freq` at `RadioNr`: idagdag sa destinasyon ang address ng band decoder (o ang broadcast ng network) kasama ang port na pinakikinggan nito, karaniwang 12060. Sa StationLink ang scale ay «Hz per unit = 10». Sa agarang pagpapadala, nagpapalit ang band decoder ilang saglit pagkatapos ng pagpapalit ng banda, hindi hanggang 10 segundo pagkalipas.

**Vie d'invio dei QSO** (Mga daanan ng pagpapadala ng QSO): bawat naitalang QSO ay ipinapadala sa lahat ng nakabukas na daanan, kahit ilan, bawat isa may sariling format, address at port (ilang destinasyon na pinaghihiwalay ng «;»):

| Format | Para sa | Paalala |
|---|---|---|
| N1MM (XML) | HamConnect ng HamAward (127.0.0.1:12060), N1MM at mga programang bumabasa nito | pati ang mga pagwawasto at pagbura ng QSO |
| WSJT-X ADIF | mga log ng istasyon na tumatanggap ng QSO mula sa WSJT-X (hal. Log4OM sa 2237), iba pang instance ng log | gaya ng mensaheng «Logged ADIF» ng WSJT-X |
| ADIF | mga log na tumatanggap ng QSO sa ADIF via UDP | purong ADIF text |

Ang **nominativo di stazione** (callsign ng istasyon) ng isang daanan ang pumapalit sa iyo sa daanang iyon: para ito sa isang Award sa HamAward, na humihingi ng callsign ng espesyal na istasyon. Bilang default may dalawang daanan: HamConnect/N1MM at ang log ng istasyon sa 2237 (nakasara).

> ⚠ Pansin: Huwag magpadala ng daanan sa parehong port kung saan tumatanggap ang YA-CONTEST mula sa WSJT-X: hindi puwedeng makinig ang dalawang programa sa iisang makina sa parehong port (maliban kung multicast). Ang sariling mga QSO ng YA-CONTEST na bumabalik ay binabalewala pa rin.

**WSJT-X / JTDX / MSHV / NBMODES** (naka-off bilang default, port 2237): lumalabas ang mga decode sa Testo ricevuto (Natanggap na teksto), ang mga QSO na itinala ng WSJT-X ay kusang pumapasok sa log («Registrato da …», Itinala ni …), kasama ang na-decode na locator kung wala ito sa exchange; ang parehong QSO na dumating nang dalawang beses ay itinatapon. Sumusunod ang mode sa WSJT-X. Kung ginagamit na ng ibang programa ang port (JTAlert, GridTracker, ibang logger), gamitin ang **Indirizzo multicast** (Multicast address) 224.0.0.1, pareho rin sa WSJT-X (Impostazioni › Reporting › UDP Server): sa ganitong paraan, lahat ay tumatanggap.

### Online na iskor

Inilalathala ng online na iskor ang iyong idineklarang iskor sa mga scoreboard nang real time habang tumatakbo ang contest. **Naka-off ito bilang default**: walang ipinapadala ang YA-CONTEST hangga't hindi mo ito binubuksan.

**Paano ito bubuksan.** Sa dalawang paraan, pumili:

- para sa iisang contest: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Mga setting › Datos at kategorya ng contest na ito… › Ipadala ang iskor), o **Impostazioni › Rete… › Questo contest** (Mga setting › Network… › Ang contest na ito);
- para sa lahat ng contest: **Impostazioni › Rete… › Tutti i contest** (Mga setting › Network… › Lahat ng contest).

Laging naka-off sa simula ang mga bagong contest, maliban kung pinili mo ang **Tutti i contest** (Lahat ng contest).

**Ano ang ipinapadala at kanino.** Bawat **n minuto** (default 5, mula 2 hanggang 60) may umaalis na XML na mensaheng `<dynamicresults>`, ang parehong format ng N1MM, Win-Test, DXLog at QARTest. Naglalaman ito ng:

- call sign, mga operator (mga call sign lamang) at club;
- ang kategorya ng contest: operator, tulong (ASSISTED o NON-ASSISTED), mga banda, power, mode, mga transmitter, istasyon, oras at overlay;
- CQ at ITU zone, seksyon o probinsya, DXCC prefix at locator;
- para sa bawat banda QSO, puntos at multiplier; pagkatapos ang mga kabuuan at ang iskor.

Hindi ipinapadala ang log: walang call sign ng mga nakausap, walang e-mail, walang address. Piliin ang mga server:

| Server | Paano ipinapadala | Account |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST sa `https://contestonlinescore.com/post/`, XML sa UTF-8, HTTP Basic na authentication | Libreng profile sa contestonlinescore.com/profile: **Nominativo COSB** (Call sign sa COSB) at **Password COSB** (Password sa COSB). Ina-authenticate din ng pangunahing call sign ang iba pang call sign ng profile. |
| **contestscope.com** (ContestScope) | Walang hiwalay na pagpapadala: ipinapakita ng ContestScope ang mga iskor na dumating sa COSB | Binubuksan ng pag-check dito ang COSB. Ang ContestScope account ay para lamang sa mga personal na view (MY RACE, Cockpit). |
| **contest.run** (Live Score ng R4WW) | POST sa `http://contest.run`, parehong XML | Opsyonal. Kung walang **utente** (user) at **password** anonymous ang pagpapadala at habang may contest ay bahagyang nakatago ang call sign. Kapag may rehistradong user (libre, dapat tumugma sa call sign sa contest) protektado ang iskor. Hindi naka-encrypt ang dokumentadong address. |
| **Altri server** | Isa bawat linya, parehong XML (hal. `https://hamscore.com/postxml/`), na may iisang **Utente** (User) at **Password** | Depende sa server. |

May mga contest na iba ang pangalan sa bawat server, at kusa itong iniaangkop ng YA-CONTEST. Halimbawa, ang Contest delle Sezioni ARI ay nagiging ARI-SEZIONI. Ang IARU R1 VHF ay nagiging VHF-REG-1 sa COSB at REG1-50, REG1-145 o REG1-432-UP sa contest.run, ayon sa banda ng kategorya.

**Mga error at muling pagsubok.** Nagpapakita ang bar ng babala lamang kapag nagbago ang resulta. Nasa Italyano ang mga babala: hindi tinanggap ang call sign o password, sarado o hindi kilala ang contest, tinanggihan ang kategorya, hindi maabot ang server. Kapag walang network, o pansamantalang sira ang server, inuulit ang pagpapadala pagkatapos ng 1, 2, 4… minuto, hindi kailanman mas madalas kaysa sa piniling interval. Ang mga error na hindi kusang nalulutas, gaya ng maling password o saradong contest, ay sinusubukang muli lamang sa susunod na interval. Ang huling iskor lamang ang mahalaga: itinatapon ang mga pansamantalang hindi naipadala. Ipinapakita ng **Ultimo invio** (Huling pagpapadala) ang resulta at agad na nagpapadala ang **Invia ora** (Ipadala ngayon), gamit ang mga naka-save nang setting.

> ℹ Paalala: Kumpara sa mga naunang bersyon, lumipat ang pagpapadala sa format na idinokumento ng contestonlinescore.com: hilaw na XML na may call sign at password. Dati ay nagpapadala ng isang form field nang walang authentication. Kung binuksan mo ang **Invia il punteggio** (Ipadala ang iskor), nananatili ang pagpili at umiiral ito sa lahat ng contest. Sa unang pagbukas, may babalang magpapaalala na ilagay ang call sign at password sa COSB. Kung hindi mo ito binuksan, mananatili itong naka-off.

> ⚠ Pansin: May mga regulasyong naglilimita sa maaaring tingnan ng isang NON-ASSISTED na istasyon habang may contest. Ang ContestScope, halimbawa, ay nagtatago ng mga detalye ayon sa banda depende sa idineklarang kategorya. Suriin ang regulasyon ng contest.

### Backup

**Cartella di copia (anche cloud)** (Folder ng kopya, pati cloud): halimbawa ang folder ng OneDrive o Dropbox. Kinokopya ang log bawat 10 QSO at bawat 10 minuto.

### Club Log

Gamit ang **Invia i QSO a Club Log** (Ipadala ang mga QSO sa Club Log), bawat QSO na kakaitala lang ay napupunta sa clublog.org sa **DXpedition** na contest; gamit ang **Anche nei contest** (Pati sa mga contest), sa lahat ng contest. Kapag walang network, nananatili ang mga QSO sa pila at ipinapadala pagbalik nito. Kailangan ang **E-mail**, **Password** (mas mabuti ang «Application Password» ng Club Log), **Nominativo del log** (Call sign ng log; walang laman = ang sa istasyon) at ang **Chiave API** (API key), na ibinibigay ng Club Log kapag hiniling sa helpdesk nito.

Ang **File › Invia tutto il log a Club Log** (File › Ipadala ang buong log sa Club Log) ay nagpapadala ng buong log sa isang file: para sa unang pagpapadala o pagkatapos ng mahabang pagkawala ng network.

### QRZ.com

**Cerca i nominativi su QRZ** (Hanapin ang mga call sign sa QRZ): pagkatapos ng maikling hinto sa pag-type, lumalabas sa ilalim ng field ang pangalan, lungsod, locator, QSL manager at LoTW. Kumpletong datos gamit ang XML subscription ng QRZ; kung wala, bahagi lamang. **Invia i QSO al logbook QRZ** (Ipadala ang mga QSO sa QRZ logbook; DXpedition, o pati sa mga contest) gamit ang **Chiave API del logbook** (API key ng logbook), na kinokopya mula sa mga setting ng logbook sa qrz.com.

> ℹ Paalala: Sa mga contest na nagbabawal ng mga database ng call sign (WRTC), ginagamit lamang ng check partial ang mga call sign na nakontak na, at naka-off ang N+1 at QRZ.

**LoTW at QRZ pagkatapos ng contest.** Ipinapadala ng **File › Invia i QSO a LoTW e QRZ…** (File › Ipadala ang mga QSO sa LoTW at QRZ…) sa dalawang platform ang mga QSO ng nakabukas na log na hindi mo pa naipapadala. Magagamit ito sa bawat contest at sa log ng istasyon. Lagyan ng tsek kung saan ipapadala at pindutin ang **Invia** (Ipadala); lumalabas ang resulta sa ilalim ng bawat isa, at nananatiling nakamarka sa log ang mga naipadala na.

- Ang **LoTW** ay dumadaan sa **TQSL** ng ARRL, na dapat naka-install na kasama ang iyong certificate. Piliin ang **Station Location** (dapat para sa call sign na ginamit sa log). Kung may password ang certificate, ang TQSL ang humihingi nito.
- Kailangan ng **QRZ.com** ang **Chiave API del logbook** (API key ng logbook), na nasa mga setting ng logbook sa qrz.com. Isa-isang ipinapadala ang mga QSO, mga dalawa bawat segundo: mga sampung minuto ang 1000 QSO. Pinapahinto ito ng **Ferma** (Ihinto); sa susunod, magpapatuloy ito kung saan ka huminto.

Hindi ipinapadala ang mga dupe at ang mga QSO na «Non contare» (Huwag bilangin). Ang QSO na itinama matapos ipadala ay bumabalik sa mga ipapadala. Nagsisimula muli sa umpisa ang **Invia di nuovo anche i QSO già inviati** (Ipadala muli pati ang mga QSO na naipadala na): nakikilala ng QRZ at LoTW ang mga duplicate.

### QLog

Ang [QLog](https://github.com/foldynl/QLog) ay ang station logbook ni OK1MLG. Sa **Invia i QSO a QLog** (Ipadala ang mga QSO sa QLog) (Impostazioni › Rete › QLog — Mga setting › Network › QLog), bawat QSO na nai-log ay napupunta rin sa log ng QLog, sa lahat ng contest (hindi ang mga dupe). Ang **File › Invia tutto il log a QLog** (File › Ipadala ang buong log sa QLog) ay nagpapadala ng buong log at nilalaktawan ang mga QSO na nasa QLog na (parehong call sign, banda, mode at minuto): maaari itong ulitin nang hindi gumagawa ng doble. May dalawang **paraan**:

- **Database (qlog.db)** (Database): direktang sumusulat ang YA-CONTEST sa file ng QLog. Walang laman na **File qlog.db** (File na qlog.db) = ang default: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Mag-browse…) para sa ibang file. Bago sumulat, sinusuri ng YA-CONTEST ang bersyon ng schema ng log (nasubok hanggang 45) at ang mga kailangang column: kung hindi nito makilala, hindi ito susulat at sasabihin ito. Kapag naka-on ang **Copia di sicurezza** (Backup na kopya), bago ang unang pagsulat ng bawat session kinokopya nito ang qlog.db sa tabi ng orihinal (`qlog.db.yacontest-data-ora.bak`, itinatago ang huling 5). Ang **Prova** (Subukan) ay nagbubukas ng file nang read-only at ipinapakita ang schema nito.
- **UDP (WSJT-X Logged ADIF)**: ipinapadala ng YA-CONTEST ang bawat QSO gaya ng pagpapadala ng WSJT-X sa **Indirizzo UDP di QLog** (UDP address ng QLog) (default 127.0.0.1:2237; sa QLog: Mga setting › WSJT-X). Ito ang pinakaligtas na paraan habang bukas ang QLog: ang QLog mismo ang nagla-log ng QSO, gamit ang sarili nitong station profile. Kung tumatanggap din ang YA-CONTEST mula sa WSJT-X sa 2237, palitan ang isa sa dalawang port.

Ano ang dumaraan: call sign, petsa at oras, frequency, banda, mode at submode, mga report, ipinadala at natanggap na exchange (STX/SRX at STX_STRING/SRX_STRING), locator at distansya kung mayroon, CONTEST_ID (Cabrillo na pangalan ng contest), operator, call sign at locator ng istasyon, bansang DXCC, kontinente, mga CQ at ITU zone (mula sa cty.dat), power, komento. Ang mga ADIF field na walang column sa QLog (gaya ng buong exchange ng YA-CONTEST) ay napupunta sa field na «fields» ng QLog at lumalabas ulit sa mga ADIF export nito.

> ⚠ Pansin: Sa paraang Database at bukas ang QLog, nasa file agad ang mga QSO, pero hindi kusang nag-a-update ang talahanayan ng log ng QLog: binabasa ulit ng QLog ang talahanayan kapag nagpalit ka ng filter o naghanap, kapag nag-log ka ng QSO sa QLog o sa pag-restart. Mga bagong row lang ang isinusulat ng YA-CONTEST at hindi kailanman ginagalaw ang mga row ng QLog: **ang mga pagwawasto at pagbura na ginawa sa YA-CONTEST ay hindi umaabot sa QLog** (sa alinmang paraan); kailangang ulitin ang mga ito sa QLog.

## 14. Mga export at pagpapadala ng log

Menu na **File › Esporta** (File › I-export):

| Item | File |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = araw ng unang QSO), Cabrillo 3 kasama ang header at kategorya ng contest, ang idineklarang iskor at ang mga QTC |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | isang file bawat banda (REG1TEST), hindi kailanman magkaibang banda sa iisang file: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, sa folder na pipiliin mo; ang mode ng bawat QSO sa SSB/CW ay kinukuha mula sa dalawang report (2 digit = phone, 3 digit = CW): 1 SSB, 2 CW, 3 ipinadalang SSB at natanggap na CW, 4 ipinadalang CW at natanggap na SSB. Para sa halong QSO, sapat nang itama ang natanggap na report |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, puntos at multiplier bawat banda, mga dupe, QTC, ODX, iskor |

Mga katangian ng Cabrillo, ayon sa mga regulasyon:

- LOCATION: estado o seksyon para sa USA at Canada, «DX» para sa iba; para sa ARI Sezioni at 40/80 ang ASC code (o NM);
- RST sa exchange lamang kung itinatakda ng contest;
- natanggap na serial number sa 3 digit («7» → «007»);
- mga IOTA reference sa anyong may gitling (EU-031) sa mga contest na may IOTA field;
- kolum ng transmitter para sa WRTC at multi-two;
- CQ WW RTTY: «DX» para sa mga istasyong labas sa USA at Canada; IOTA: CATEGORY-DXPEDITION.

**Pag-import.** Ang **File › Importa › Log Cabrillo o ADIF…** (File › I-import › Log na Cabrillo o ADIF…) ay nagdaragdag ng mga QSO sa bukas na contest, nilalaktawan ang mga naroon na (parehong call sign, banda, mode at oras). Sa mga contest na WAE, pumapasok din mula sa Cabrillo (pati ang sa N1MM) ang mga **QTC**, natanggap man o naipadala, nang hindi inuulit ang mga naroon na. Ang **File › Importa › Definizione di contest N1MM (.udc)…** (File › I-import › Kahulugan ng contest ng N1MM…) ay nagdaragdag ng contest (naka-save sa `contest` sa profile): suriin ang puntos at multiplier, hindi lahat ay inilalarawan ng UDC.

Ang pagpapadala ng log sa organizer ay ginagawa mula sa website nito o sa email, gamit ang na-export na Cabrillo (o EDI) na file.

### Paghahanda ng mga EDI log para ipadala

Agad na sinusulat ng **File › Prepara i log EDI per l'invio…** (File › Ihanda ang mga EDI log para ipadala…) ang isang EDI file para sa bawat bandang nagamit sa `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (sa **Cambia cartella…** (Palitan ang folder…) pipili ka ng iba), kasama ang report na `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, at sinusuri ang mga ito gaya ng ginagawa ng mga robot na tagasuri (robot ng IARU/ARI, VHFcc, mga report ng UBN). Sa itaas ang buod bawat banda: QSO, dupe, puntos, iskor, ODX, seksyon at kategorya. Sa ibaba ang mga puna, banda-banda at nauuna ang mga mali: mga locator na kulang, hindi wasto o 4 na character; locator na iba sa nasa mga database (call history, MasterVHF, CALL3, vhf.csv: parehong ipinapakita) o sa ibinigay ng parehong istasyon sa ibang banda; locator na kapareho ng sa iyo; frequency na labas sa banda ng file; mga dupe na walang marka; mga QSO na labas sa mga petsa o mas mahaba sa tagal ng contest; mga RST at serial number na kulang, hindi numero, inulit o may puwang; mode code na hindi tugma sa mga RST; mga hindi wastong call sign; kulang na header (PCall, PWWLo, PSect, PBand, RName, e-mail sa RHBBS, mga operator para sa multi-operator, TName); muling kinuwentang puntos, kabuuan at ODX; di-pangkaraniwang distansya sa microwave. Sa Europa hindi binabago ang locator habang may contest: ang QSO na ipinadala gamit ang ibang locator, o mga file ng magkakaibang banda na may magkakaibang PWWLo, ay mga mali. Ang click sa isang puna ay pumipili sa QSO sa log (double-click sa log para itama ito); pagkatapos **Ricontrolla e riscrivi** (Suriin muli at isulat muli). Kung hindi pa napipili ang seksyon ng regulasyon, sinasabi ito ng window at ipinapapili ito ng **Dati e categoria…** (Datos at kategorya…). Ipinapakita ng **Apri cartella** (Buksan ang folder) ang mga file na handa nang i-upload sa site ng contest.

Tinutukoy din ng pagsusuri: call sign na ngayon lang nakita at halos kapareho ng kilalang call sign mula sa parehong locator, locator na iba sa karaniwan ng isang istasyon, mga call sign na mahigit 14 character, mga linyang mahigit 75 character, mga letrang may tuldik, at mga entry sa header na inulit o wala sa ayos.

### Estadistika at pagpapatunay ng mga log

Gumagawa ang **File › Estadistika at pagpapatunay ng mga log…** ng mga web page na mailalathala: iskor, QSO bawat oras at bawat banda, mga kontinente, multiplier, bansa at isang mapang mapapalaki na may mga bansang DXCC, call area, grid square at grupo ng IOTA. Sa mga contest na may locator, may mga distansya rin at ang pinakamalayong QSO. Nabubuksan ang mga pahina kahit walang Internet at makokopya nang ganoon sa anumang web space.

**Ang nakabukas na contest**: ang pahina ng log mo.

**Folder ng mga log**: mga log na Cabrillo, EDI o `.yalog` ng ilang istasyon, halimbawa ang mga natanggap ng nag-oorganisa ng paligsahan. Kinikilala ng programa ang contest, muling kinukuwenta ang mga iskor at hinahanap ang bawat QSO sa log ng kausap. Ang mga resulta ay:

| Resulta | Kahulugan |
|---|---|
| kumpirmado | magkatugma ang dalawang log |
| hindi mapatunayan | hindi nagpadala ng log ang kabilang istasyon: balido ang QSO |
| maling call sign | ang QSO ay nasa log ng istasyong halos kapareho ang call sign: pinawalang-bisa |
| maling exchange | ang isinulat na exchange ay hindi ang ipinadala: pinawalang-bisa |
| wala sa kabilang log | nagpadala ng log ang kabilang istasyon, pero wala ang QSO: pinawalang-bisa |
| magkaibang banda | isinulat ito ng dalawang istasyon sa magkaibang banda: pinawalang-bisa |
| magkaibang oras | masyadong magkalayo ang dalawang oras: balido ang QSO, may babala |
| hindi pinapayagan | labas sa oras, bandang hindi kasama o bawal sa patakaran: pinawalang-bisa |

Sa window pinipili ang pinapayagang pagkakaiba ng oras at ang parusa. Hindi pinagkukumpara ang RST. Hindi pinagtatapat ang mga linya ng QTC ng WAE. Ang ranggo ay kuwenta ng programa, hindi ang opisyal na resulta ng contest.

**Paghahambing ng 2–4 na log ng iisang contest**: isang pahinang may iskor at QSO kada oras, QSO at multiplier ayon sa banda, mga pahinga at mga istasyong iisa lang ang nakakontak. Para sa bawat istasyon, nakalista ang mga hindi nakuhang multiplier, kasama ang oras at call sign ng nakakontak sa mga ito. Puwede rin ang sarili mong mga log mula sa magkakaibang taon. Nasa pahina ang mga QSO ng lahat ng inihambing na log: ilathala lang kung pumayag ang mga gumawa.

Sa ilalim ng mapa ng bawat istasyon, ipinapakita ng **I-replay ang contest** ang mga kontak ayon sa pagkakasunod-sunod; gamit ang slider, makapupunta sa tiyak na oras.

Sa mga CW contest, inililista rin ng pagsusuri ng log ang mga character na pinakamadalas mali ang pagkakopya, halimbawa 5 na isinulat na H: ang sa bawat isa ay nasa pribadong ulat niya, ang sa lahat ay nasa unang pahina.

Ang resulta ay napupunta sa `Documenti/YA-CONTEST/statistiche`: ang folder na `sito` ang ilalathala; ang folder na `rapporti-privati` ay may isang file bawat istasyon na may mga mali nito at **hindi dapat ilathala**: ipinapadala sa bawat isa ang sa kanya. Walang pangalan, e-mail, address o eksaktong locator ng istasyon sa mga pahina, ang grid square lang (JN70).

Lumilitaw sa mapa ang mga grupo ng IOTA kung na-download mo ang listahan (**Mga setting › Mga database**): puno ang mga nakontak sa napiling banda, balangkas lang ang mga nakontak sa ibang banda. Mga nakontak na grupo lang ang napupunta sa mga pahina, hindi ang buong listahan.

Ganoon din nang walang window, mula sa command line:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

`--statistiche` lang ang kailangan ng unang command, dalawang log naman ang sa ikalawa; puwedeng alisin ang iba.

## 15. Mga setting, isang window sa isang pagkakataon

### Stazione (Istasyon)

| Kahon | Ginagawa |
|---|---|
| Nominativo | ang iyong call sign |
| Locatore (6 caratteri) | para sa mga distansya, azimuth at VHF contest |
| Zona CQ, Zona ITU | hinahango mula sa call sign (cty.dat) sa bawat pagbabago; baguhin lamang kung nag-o-operate ka mula sa ibang zone |
| Sezione / stato (ARRL, RAC…) | estado o seksyon para sa USA at Canada; lahat ng iba ay «DX», na kusang napupunan |
| Provincia | daglat ng probinsya (hal. NA): ARI DX, 40/80, mga contest sa Italya |
| Codice ASC Sezione ARI | hal. C08: napupunta sa field na LOCATION para sa ARI Sezioni at 40/80; walang laman = hindi miyembro (NM) |
| Club e numero socio | para sa mga contest ng club (hal. INORC 123, MF 456); walang laman = serial number |
| Riferimento IOTA | kung nagpapadala ka lamang mula sa isang isla (hal. EU-031) |
| Potenza (W) | |
| Antenna | |

Sa OK, muling binubuksan ang contest at kinukuwenta muli ang puntos.

### Radio, keyer e audio (Radyo, keyer at audio)

**Radio (CAT con Hamlib)** (Radyo, CAT gamit ang Hamlib)

| Kahon | Default | Ginagawa |
|---|---|---|
| Collegamento | nessuna radio | kabanata 10 |
| Radio | | model mula sa listahan ng Hamlib |
| Porta COM del CAT | | para lamang sa COM/USB port |
| Indirizzo IP della radio | | para lamang sa LAN network |
| Porta di rete | 0 | 0 = standard (Icom 50001, Kenwood 60000) |
| Utente della radio | | Icom: user sa Network menu ng radyo; Kenwood: administrator o KNS user |
| Password della radio | | |
| Audio dalla rete | naka-off | pagtanggap at pagpapadala ng audio sa LAN |
| Account Kenwood | amministratore | walang tsek = rehistradong KNS user (iisa lamang ang account ng TS-990S) |
| Velocità | 19200 | baud ng CAT port |
| Porta condivisa (ponte interno) | naka-on | kailangan kapag nasa iisang port ang CAT, PTT at keying |
| Indirizzo rigctld | 127.0.0.1:4532 | |
| Cartella di Hamlib | walang laman | walang laman = libhamlib sa folder ng programa at sa mga standard na path |

**Trasmissione** (Pagpapadala)

| Kahon | Default | Ginagawa |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) | 50 | 0–1000 |
| Ritardo PTT → RTTY (ms) | 150 | 0–2000 |
| Coda del PTT (ms) | 30 | 0–2000 |
| Porta PTT (DTR/RTS) | walang laman | kabanata 10 |
| Manipolazione CW | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer | walang laman | walang laman = port ng PTT kung nasa DTR/RTS ng ibang port ang PTT (interface na may dalawang linya: DTR = CW, RTS = PTT), kung hindi port ng CAT |
| Velocità CW (WPM) | 28 | 10–60; pagkatapos ay binabago gamit ang PgUp/PgDn |
| Peso del CW | 50 | 25–75 |
| Audio e PTT via TCI | naka-off | SunSDR / ExpertSDR: mga voice message, AFSK at TUNE sa RTTY sa pamamagitan ng TCI, kasama ang PTT |
| Indirizzo TCI (host:porta) | 127.0.0.1:40001 | |
| TUNE (secondi) | 5 | 1–60 |
| Numeri tagliati in CW | solo 5NN | «solo 5NN» (5NN lamang), «5NN, 0 → T», «5NN, 0 → T, 9 → N» sa ipinapadalang serial number (hal. 001 → TT1) |
| Trasmissione RTTY | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK | walang laman | kabanata 8 |
| Tono mark (Hz) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Filtri della radio** (Mga filter ng radyo)

| Kahon | Default | Ginagawa |
|---|---|---|
| Filtro per ogni modo (Filter para sa bawat mode) | naka-on | sa bawat pagpapalit ng mode, ginagamit ng radyo ang filter ng mode na iyon |
| CW, stretto / largo (Hz) (CW, makitid / malapad) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, makitid / malapad) | 250 / 500 | 200–3000, sa paligid ng mga tono |
| SSB, stretto / largo (Hz) (SSB, makitid / malapad) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (Pagtanggap ng CW)

| Kahon | Default | Ginagawa |
|---|---|---|
| Decodificatore CW | naka-on | CW na teksto mula sa audio input |
| DeepCW | naka-on kung mayroon | kulay-abo kung wala ang model o ang ONNX Runtime (package ng Windows 7) |
| Numeri abbreviati | naka-on | sa natanggap na serial number N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) | 500 | lapad na ginagamit kapag hindi ibinibigay ng radyo ang sarili nitong lapad: doon naghahanap ang decoder at ipinapakita ito ng waterfall |
| Pitch CW (Hz) | 600 | tono ng CW sa pagtanggap na nakatakda sa radyo |
| Nominativo dal decodificatore | naka-on | sa S&P kusang napupunta ang nakilalang callsign sa walang lamang field; sa RUN iminumungkahi lamang |
| Decodifica guidata da MASTER.SCP e call history | naka-on | mga callsign ng decoder at ng mga skimmer (CW at RTTY) na ikinukumpara sa MASTER.SCP, call history, log at band map; ang hindi tiyak ay may «?», hindi kailanman isinusulat muli ang natanggap na teksto |
| Skimmer audio (banda passante del ricevitore) | naka-on | sabay-sabay na dine-decode ang lahat ng CW sa loob ng filter ng radyo at inilalagay sa band map (SKM) |
| Canali dello skimmer audio | 8 | mga signal na sabay na dine-decode (1–16) |
| SNR minimo dello skimmer audio (dB) | 10 | 4–30; mas mababa = mas maraming mahinang signal pero mas maraming mali |

**Audio**: **Ingresso (dalla radio)** (Input, mula sa radyo) at **Uscita (verso la radio)** (Output, papunta sa radyo), default ang mga default na card. Pagkatapos ay ang **pagbabawas ng ingay sa SSB** (RNNoise, naka-off bilang default), ang **Uscita per l'ascolto** (Output para sa pakikinig: ang headphone o speaker **ng PC**; doon lamang naririnig ang nalinis na audio, hindi sa radyo), ang **Miscela** (Halo, 70 %) at ang **Riserva audio** (Palugit ng audio, 30 ms): kabanata 9.

**Schermo** (Screen): **Disegno software** (Software rendering) para sa itim na window, pagkutitap o pag-freeze sa lumang video driver; umiiral mula sa susunod na pagpapatakbo.

**Amplificatore** (Amplifier): Modello, Porta COM dell'ampli, Velocità (0 = standard ng model), Indirizzo IP (amplifier sa network; walang laman = COM port), Porta di rete (0 = standard), Banda automatica (naka-on bilang default).

**SO2R (dispositivo OTRSP)** (SO2R, OTRSP na device): Dispositivo (default wala), Porta COM del dispositivo, Velocità (9600), Cuffie (default ang radyong may focus lamang), Banda al dispositivo (naka-off) at ang button na **Prova manuale…** (Manu-manong pagsubok…). Mga detalye sa kabanata 10, «SO2R: OTRSP na device».

**Mga antenna rotator**: hiwalay na window (**Mga setting › Mga antenna rotator…**), na may tab na Mga opsyon at apat na tab na Rotator (kabanata 10).

### Rete (Network)

| Seksyon | Mga kahon |
|---|---|
| Cluster / RBN / skimmer | Cluster (mula sa listahan o iyong address), Indirizzo tuo n. 1 at n. 2, Connetti all'avvio |
| Altri programmi | Messaggi UDP come N1MM, Destinazione at RadioInfo subito oltre (Hz); WSJT-X / JTDX / MSHV / NBMODES, Porta UDP, Indirizzo multicast |
| Punteggio online | Questo contest, Tutti i contest, Ogni (minuti), contestonlinescore.com con Nominativo e Password COSB, contestscope.com, contest.run con Utente e Password, Altri server con Utente e Password, Ultimo invio e Invia ora |
| Backup | Cartella di copia |
| Club Log | Invia i QSO, Anche nei contest, E-mail, Password, Nominativo del log, Chiave API |
| QRZ.com | Cerca i nominativi, Utente, Password, Invia i QSO al logbook, Anche nei contest, Chiave API del logbook |
| QLog | Invia i QSO a QLog, Metodo (Database o UDP), File qlog.db at Sfoglia, Copia di sicurezza, Schemi più recenti, Indirizzo UDP di QLog, Prova |
| Multi-operatore | Collega più postazioni, Questa postazione, Nome, Indirizzo della principale, Porta TCP, Parola segreta, Regole di trasmissione, Trasmettitore |

Ang kahulugan ay nasa mga kabanata 11, 12 at 13.

### Macro e messaggi vocali (Mga macro at voice message)

Mga seksyong **Macro CW** at **Macro RTTY** (12 hanay bawat isa; sa seksyong RTTY ay mayroon ding **A capo automatico**, awtomatikong bagong linya) at **Fonia (SSB)** (Phone): mga kabanata 6 at 9. Bumubukas din ang window sa right-click sa isang F button.

### Ang mga menu sa madaling salita

| Menu | Mga item |
|---|---|
| File | Bagong contest, Buksan ang log, Buksan ang folder ng mga log; **Esporta** (I-export: Cabrillo, ADIF, EDI, CSV, mga label ng QSL, buod); **Importa** (I-import: log na Cabrillo o ADIF, kahulugan ng N1MM, mga macro ng N1MM); Ipadala ang buong log sa Club Log; Ipadala ang buong log sa QLog; Ihanda ang mga EDI log para ipadala; Pagsuri ng patakaran; Lumabas (Alt+E); Estadistika at pagpapatunay ng mga log |
| Modifica | Bawiin ang huling pagbabago sa log (Ctrl+Maiusc+Z); Baguhin ang napiling QSO o ang huli (Ctrl+Maiusc+S); Burahin ang napiling QSO (Canc); Huwag bilangin / bilangin muli ang napiling QSO (X-QSO); Tala para sa kasalukuyang QSO (Alt+N) |
| Visualizza | Mga multiplier ayon sa banda at mode (Ctrl+M); Mga oras ng aktibidad at mga pahinga (Ctrl+O); Takbo ng rate (Ctrl+R); Iskor (Alt+S); Ipakita/itago ang band map (Ctrl+A); Panadapter (SDRplay / IC-7610); Filter ng radyo makitid / malapad (Ctrl+Shift+F); Mapa sa mga VHF contest oo/hindi; Mga hanay ng log (lahat, huling 5, 10, 15, 20); Ayos ng mga panel; Mga font at laki; **Tema** (ang anim na tema ng NBMODES at Arancione, Verde at Rosso); Pagbubukas ng banda (mula sa mga spot); Saan ako naririnig (RBN) |
| Impostazioni | Istasyon; Datos at kategorya ng contest na ito; Radyo, keyer at audio; Network; Mga macro at voice message (may button para sa folder na `voce`); **Banche dati** (Mga database: i-download ang cty.dat at MASTER.SCP, buksan ang folder na `dati`, listahan ng IOTA: pahina ng mga download at folder, i-reload ang mga database) |
| Aiuto | Manwal ng paggamit (Maiusc+F1; paghahanap sa teksto Ctrl+F, susunod na resulta F3), Manwal sa PDF, Mga shortcut key (Alt+H); Mga nagbagong patakaran, Suriin ngayon ang mga patakaran; Mga update ng programa (Suriin ngayon, I-install ngayon, awtomatikong pagsuri, pag-install sa pagsara, mga pansubok na bersyon); file ng diagnosis; Impormasyon at pagkilala; Detalyadong log |

## 16. Mga shortcut key

| Key | Ginagawa |
|---|---|
| Enter | ESM o pagtatala sa estilong CT (kabanata 5); pagkatapos ng click sa log, bumabalik sa field ng call sign |
| Ctrl+Enter | nagtatala kahit hindi pumasa sa pagsuri ang isang field |
| Space, Tab | susunod na field (nilalaktawan ang napunang RST) |
| Shift+Tab | naunang field |
| Ins | kanyang call sign + exchange (sa phone F5 + F2) |
| + | estilong CT: F3 (TU) at itinatala |
| F1–F12 | CW/RTTY macro o mga voice message |
| Esc | pinahihinto ang pagpapadala (pati TUNE at pila ng mga voice message), nasaan man ang focus |
| Ctrl+F1 / Ctrl+F2 | susunod / naunang mode sa mga mode ng contest (gaya ng QARTest) |
| Alt+F1 / Alt+F2 | susunod / naunang banda sa mga banda ng contest |
| Alt+F9 / Alt+F10 | bilis ng CW −2 / +2 WPM |
| Ctrl+T | tune (sa CW lang) |
| Ctrl+Home / Ctrl+End | una / huling QSO ng log |
| Alt+E | lumalabas sa programa |
| Ctrl+A | ipinapakita o itinatago ang band map / cluster |
| Ctrl+O | mga oras ng aktibidad at mga pahinga (kabanata 5) |
| Ctrl+B / Ctrl+Shift+B | iniikot ang mga rotator ng banda papunta sa istasyon / pinahihinto ang lahat ng rotator |
| Ctrl+Shift+F | filter ng radyo makitid / malapad sa CW, RTTY at SSB (kabanata 10) |
| Ctrl+Shift+N | pagbabawas ng ingay sa SSB (RNNoise) on / off; naririnig lamang sa headphone na nakakonekta sa PC (kabanata 9) |
| Alt+F3 | spot sa cluster ng callsign sa field (o ng huling QSO) |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: ang sariling callsign sa kasalukuyang frequency (tiyaking pinapayagan ito ng patakaran) |
| Alt+T | utos sa cluster |
| Alt+N | tala para sa kasalukuyang QSO (nananatili sa log) |
| Ctrl+Shift+S | ine-edit ang napiling QSO o ang huli (ipinadalang serial) |
| Alt+R / Alt+S / Alt+Z / Alt+M | inilalabas ang panel na Punti (rate, buod, mga zone, mga multiplier) |
| Ctrl+R | window na «Andamento del rate» (QSO bawat oras, pinakamahusay na 60/10 minuto, pagtataya, layunin) |
| Ctrl+M | window ng mga multiplier ayon sa banda at mode |
| Alt+W | binubura ang linya ng pagpasok |
| Alt+U | RUN / S&P |
| Ctrl+Shift+Z | ina-undo ang huling pagbabago sa log |
| Ctrl+Z | QTC session (mga WAE contest): pagtanggap, saka pagpapadala, saka sarado |
| Alt+Q | QTC window ng WAE: pagtanggap, o pagpapadala ng serye mula sa labas ng Europe |
| Shift+Alt+Q | humihingi ng «QTC?» sa CW o RTTY |
| Ctrl+K, Alt+K | sa CW ang CW keyboard; sa RTTY ang kahon ng malayang teksto |
| Ctrl+Up / Ctrl+Down | naunang / susunod na spot na hindi dupe at hindi itinago ng mga filter (lumilipat sa S&P; hindi habang nagpapadala) |
| PgUp / PgDn | bilis ng CW ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotator patungo sa istasyon |
| Alt+Shift+L | rotator, long path |
| Del (sa log) | binubura ang napiling QSO |
| Alt+H | window ng mga shortcut key (pati **Aiuto › Tasti rapidi**, Tulong › Mga shortcut key) |

**Comandi nel campo nominativo** (Mga utos sa field ng callsign) (gaya ng sa QARTest: tina-type at kinukumpirma gamit ang Enter):

| Utos | Epekto |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | nagpapalit ng mode |
| BM | ipinapakita o itinatago ang band map (= Ctrl+A) |
| RPT / NORPT | awtomatikong CQ bukas / sarado: kapag bukas ang RPT, sa RUN, sinisimulan ng F1 (o Enter kapag walang laman ang field) ang CQ, na kusang umuulit pagkatapos ng 3 s na hinto mula sa dulo ng mensahe; humihinto ito sa sandaling mag-type ka ng callsign, sa Esc, sa ibang macro, paglipat sa S&P o sa NORPT |
| RPTn | gaya ng RPT na may hintong n segundo (hal. RPT5), na nananatiling setting |
| CWABBREV o CWA | pinaikling mga numero sa CW serial, bawat utos ay lumilipat sa susunod na hakbang: wala → 0 = T → 0 = T at 9 = N |
| NOCWABBREV o NOCWA | CW serial na may mga digit (nananatiling 5NN ang 599) |
| LEADINGZERO o LZ / NOLEADINGZERO o NOLZ | CW serial na may o walang mga zero sa unahan (001 / 1) |
| IMPORTCAB | nag-i-import ng Cabrillo o ADIF na log |
| RUN / MULT | multi-operator: ang PC na ito ay RUN (TX1) o MULT (TX2) |
| OPON | pinapalitan ang kasalukuyang operator (napupunta sa mga QSO) |
| CLEARLOG | binubura ang lahat ng QSO sa log, pagkatapos mong i-type ang CANCELLA bilang kumpirmasyon |
| SAVELOGX | kopya ng log sa root ng drive X (Windows lang), hal. SAVELOGE |
| isang numero | QSY: frequency sa kHz (o ang kHz lang sa loob ng kasalukuyang banda) |

| Mouse | Saan | Ginagawa |
|---|---|---|
| click / right-click | button ng mode | susunod na mode (sa HF, pati RTTY) / lahat ng mode |
| right-click | F button | binubuksan ang macro ng key na iyon |
| click | banda sa strip | QSY sa bandang iyon |
| click / Ctrl+click | kalagayan ng amplifier | OPER/STBY / reset ng mga alarma |
| double-click | hanay ng log | binabago ang QSO |
| click | call sign sa Check partial | sa field ng call sign |
| click | spot | QSY, call sign, S&P |
| click / Shift+click / right-click | Testo ricevuto | call sign / exchange / titik ↔ numero |
| right-click | Natanggap na teksto sa CW, o malayo sa mga salita sa RTTY | menu na «Burahin ang teksto» |
| right-click | band map | inaalis ang spot sa ilalim ng mouse, ang mga spot ng banda o lahat |
| click sa − at +, gulong ng mouse | bilis ng CW sa tabi ng TUNE | ±1 WPM |
| click, scroll wheel | mga waterfall | mga kabanata 7 at 8 |

## 17. Mga regulasyon: buwanang pagsuri at mga kasamang contest

### Mga kasamang contest

Ang mga kahulugan ay 303 JSON file sa `data/contests/`; ang buong listahan, kasama ang Cabrillo code, mga mode at kalagayan ng mga patakaran, ay nasa `docs/CONTEST.md`. Bawat kahulugan ay galing sa opisyal na regulasyon; ang mga may markang «da verificare» (dapat suriin, mga limampu) ay dapat ihambing sa regulasyon bago ang contest. Ang mga listahan ng mga pinapayagang halaga (mga probinsya, estado, seksyon, county…) ay nasa `data/lists/`; sa parehong folder maaaring magdagdag ng mga `.sec` na file ng N1MM at `.mlt` ng QARTest.

### Buwanang pagsuri

Minsan sa isang buwan, dalawang minuto pagkatapos magsimula at nang hindi nakakaabala, dina-download ng programa ang mga opisyal na pahina ng mga regulasyon (301 contest ang may address) at ihinahambing sa nakaraang pagkakataon. Ang unang pagsuri ay nagtatala lamang ng panimulang kalagayan.

- **Aiuto › Controlla adesso i regolamenti** (Tulong › Suriin ngayon ang mga regulasyon): agarang pagsuri (ilang minuto).
- **Aiuto › Regolamenti cambiati…** (Tulong › Mga nabagong regulasyon…): petsa ng huling pagsuri at ang mga contest na nagbago ang pahina; binubuksan ng click sa isang hanay ang opisyal na pahina. Suriing muli ang regulasyon at, kung kailangan, ang puntos at multiplier.

Kung may mga nabagong regulasyon, sinasabi ito ng mensahe sa ibabang bar.

## 18. Mga problema at diagnostic file

### Mga error

Isinusulat ang mga error sa `errori.log` sa folder na `diagnosi` ng profile (**Aiuto › Apri cartella della diagnosi**, Tulong › Buksan ang folder ng diagnosis). Kapag lumampas sa 2 MB, nagiging `errori.log.1` ang file at nagbubukas ng bago.

Ang **Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Tulong › Gumawa ng diagnostic file, para ipadala sa developer…) ay nagse-save ng zip kung saan mo pipiliin, na may:

- `sistema.txt`: bersyon, sistema, mga processor, AVX2, audio, DeepRTTY, DeepCW, contest, QSO, mga database, radyo;
- `errori.log` (at `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: ang mga setting nang walang password, key, email, user at address.

Walang kusang ipinapadala: ikaw ang magpapadala ng zip kung gusto mo.

### Detalyadong log

Isinusulat ng **Aiuto › Registro dettagliato › Acceso** (Tulong › Detalyadong log › Naka-on) sa `dettaglio.log` (folder na `diagnosi`) ang ginagawa ng programa, may oras at mga error. Naka-off ito sa simula: i-on, ulitin ang problema at gawin ang diagnostic file. Sa parehong menu pinipili ang mga paksa (radyo, audio, network, panadapter, contest) at binubura ang log.

Isinusulat ng paksang **Lahat ng spot at ang band map** ang bawat linya ng cluster, ang mga itinapong spot kasama ang dahilan, ang mga inilipat na istasyon, ang mga markang SSB? at ang mga click. Marami ang linya: kung hindi kailangan, i-off ito.

Nasa UTC ang mga oras, at binibilang ang magkakaparehong linyang magkakalapit. Hanggang 4 na file na tig-5 MB ang natitira. Inaalis ang mga password, key at e-mail at pinaiikli ang locator sa 6 na karakter; nananatili ang mga callsign at ang mga ipinadalang mensahe.

Kung hindi bumubukas ang programa, simulan ito nang may `--verboso`: itinatala nito ang lahat mula sa unang sandali, para sa pagkakataong iyon lamang. Sumusulat ang VHF module sa `dettaglio-vhf.log`.

### Madalas na problema

| Problema | Ano ang gagawin |
|---|---|
| «Hamlib non trovata» | Windows: nasa package ang Hamlib; Linux: i-install ang `libhamlib4`; macOS: Hamlib mula sa Homebrew; o isulat ang **Cartella di Hamlib** (Folder ng Hamlib) |
| «La porta del CAT è aperta da Hamlib» | i-on ang **Porta condivisa (ponte interno)** (Pinagsasaluhang port, panloob na tulay) para gamitin ang DTR/RTS sa parehong port |
| hindi bumubukas ang serial port sa Linux | idagdag ang user sa grupong `dialout` |
| hindi nagpapadala ang RTTY sa FSK | suriin ang port at linya ng FSK, o piliin ang AFSK |
| «WSJT-X non collegato» | ginagamit ng ibang programa ang port 2237: gamitin ang multicast address na 224.0.0.1 |
| hindi magamit ang CW decoder | maaaring okupado ang audio input: sumusubok muli ang programa nang 5 beses; suriin ang audio **Ingresso** (Input) |
| itim na window, pagkutitap, pag-freeze | **Disegno software** (Software rendering) sa Radio, keyer e audio; o patakbuhin gamit ang `--render=software` (o `--render=wgl` para sa OpenGL) |
| mabagal ang PC sa decoder C | kusang nagsisimula ang magaan na mode sa mga PC na walang AVX2 na may 1–2 processor; pinupuwersa ito ng variable na `YA_DEEPRTTY=low`, inaalis ito ng `full` |
| «Nessuna banca dati» | kopyahin ang Master.dta, MASTER.SCP o call history sa folder na `dati`, o i-download ang MASTER.SCP mula sa menu |
| «Cluster non collegato» | pumili ng node at i-on ang **Connetti all'avvio** (Kumonekta sa pagsisimula); kailangan ang call sign sa Stazione (Istasyon) |

### Pagsubok nang walang radyo

Ang mga environment variable na `YA_RTTY_WAV` at `YA_CW_WAV`, na may path ng isang WAV file, ay nagsisilbing audio ng radyo, sa real time at paulit-ulit: kapaki-pakinabang ito para subukan ang mga RTTY at CW decoder nang walang radyo.

## 19. Lisensya at pagkilala

Ang YA-CONTEST ay malayang software: GNU General Public License v3.0 o mas bagong bersyon (file na `LICENSE`). Walang anumang garantiya. May-akda: IC8TEM.

| Bahagi | Pagkilala |
|---|---|
| RTTY engine | IonoTTY ni OK2ZAW (GPL-3) |
| Decoder C | DeepRTTY ni e04, pinapatakbo tulad ng sa IonoSpotter |
| CW decoder at waterfall | CWKey ni IZ0JNY (GPL-3), kasamang binuo ni IC8TEM; palette mula sa IP-TRX-CTRL ni IC8TEM |
| DeepCW | network ni e04 (deepcw-engine, MIT), inilipat sa C# ni IZ0JNY, gamit ang ONNX Runtime (MIT, Microsoft) |
| CAT at mga rotator | Hamlib (LGPL-2.1) |
| Mga rotator at CALL3 | mga ideya at driver mula sa YA-ROT ni IC8TEM |
| Icom sa network | inilipat mula sa wfview (GPL-3), na batay naman sa kappanhang (HA2NON, ES1AKOS, W6EL) |
| Scope ng Kenwood at Yaesu | mga manwal ng command ng Kenwood; mga format (datos lamang) mula sa wfview at n1mm-scope-bridge ni N0RC (GPL-3), Yaesu_ACC_Spectrum ni MM5AGM (GPL-3), open890 at ts890-n1mm-spectrum ni G4IVV (MIT) |
| Remote na istasyon gamit ang IP-TRX-CTRL | protocol, encryption, pagpapares, codec at scope ng Icom na kinuha mula sa IP-TRX-CTRL ni IC8TEM (AGPL-3.0, muling ginamit ng may-akda sa YA-CONTEST sa ilalim ng GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), mula sa libopus ng Xiph.Org at iba pa |
| Italab | mula sa PC Controller 1K ni IC8TEM |
| Pasasalamat | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Audio | miniaudio |
| Pagbabawas ng ingay sa SSB | RNNoise 0.1.1 ni Jean-Marc Valin, Xiph.Org at Mozilla (BSD-3-Clause, file na `RNNOISE-BSD.txt`) |
| Mga bansa | cty.dat ni AD1C (country-files.com) |
| Mga CQ at ITU zone | HB9HIL/hamradio-zones-geojson (MIT) |
| Mapa ng estadistika | mga baybayin at hangganan ng Natural Earth (public domain); estilo ng mapa at call area mula sa YA-PROP ni IC8TEM (GPL-3), mga area na kinuha sa site ni Tim Makins EI8IC |
| Pagpapadala sa QLog | format ng database at ng mga UDP message na hinango mula sa code ng QLog ni OK1MLG (GPL-3) |
| Interface | Avalonia (MIT); mga font na Inter at Roboto Mono (SIL Open Font License) |
| Mga ideya para sa RTTY | MMTTY (AFC, ATC, waterfall), 2Tone ni G3YYD (raised cosine, mute ng isang tono, Repeat Match) |
| Mga voice message | tulad ng WavPTT |
| VHF module | ON4KST chat at aircraft scatter mula sa NBMODES-IC8TEM (GPL-3, IC8TEM); format ng ON4KST protocol mula sa KST4Contest ni DO5AMF (GPL-3); UDP format ng AirScout ni DL2ALF; mga band mula sa pangalan sa chat, ideya at mga halimbawa mula sa wtKST nina DL2ALF at DL8AAU (GPL-3); terrain Copernicus DEM (DLR, Airbus, EU/ESA) |
| Inspirasyon | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Mga patakaran ng contest | mula sa mga opisyal na regulasyon ng mga organizer |

Ipinapakita ng **Aiuto › Informazioni e crediti** (Tulong › Impormasyon at pagkilala) ang bersyon at pagkilala sa loob ng programa.

## 20. VHF module: ON4KST chat at aircraft scatter

Ang VHF module ay pangalawang programa, ang **YA-CONTEST-VHF**, para sa pangalawang screen sa mga VHF/UHF contest. Kasama itong ini-install ng YA-CONTEST (sa Start menu: «YA-CONTEST VHF») pero tumatakbo lang kung tumatakbo na ang YA-CONTEST: kung hindi, may babala at magsasara ito. Sa ganitong paraan nananatiling magaan ang pangunahing programa.

> ℹ Paalala: Lokal ang koneksyon ng dalawang programa (127.0.0.1, port 12071). Binubuksan ito sa **Impostazioni › Rete e cluster… › Collegamento modulo VHF** (Mga setting › Network at cluster… › Koneksyon ng VHF module) (nakabukas bilang default).

### Ang kinukuha nito sa YA-CONTEST

- ang iyong callsign at locator, ang contest at ang mga banda nito;
- ang log: kung sino na ang nakausap mo at sa aling mga banda;
- ang banda ng radyo;
- ang callsign na tina-type mo sa field: kung nasa chat ito, ito ang nagiging napiling istasyon.

Mula sa module maaari mong ipadala sa YA-CONTEST ang napiling callsign (**Metti nel campo** (Ilagay sa field), o i-double click ang user) at iikot ang rotator papunta sa kanya (**Gira il rotore** (Iikot ang rotator)); mula sa mga sked pati ang frequency at mode (tingnan ang **Sked** sa ibaba).

### ON4KST chat

Kailangan ng account sa on4kst.org (callsign at password). Isulat ang mga ito sa **Impostazioni…** (Mga setting…) ng module; hindi naka-encrypt ang password, kaya gumamit ng password na para lang sa chat. Kusang pinipili ang room ayon sa banda (50/70 MHz, 144/432 MHz, microwave…) o mano-mano.

- Sa kaliwa ang mga mensahe: kulay-kahel ang para sa iyo, dilaw ang mula sa napiling istasyon, kulay-abo ang sa iyo.
- Sa kanan ang mga user na may locator, IARU distance sa km, azimuth, susunod na aircraft scatter window (✈) at mga bandang nakausap na. **Berde** ang mga kailangan pang makausap sa kasalukuyang banda, **kulay-abo** ang mga nakausap na; naka-italic ang mga wala. Inaalis sila sa listahan ng **Nascondi già collegati** (Itago ang mga nakausap na). Marami ang nagsusulat ng mga band sa pangalan («Ronny 2m-9cm», «23/13/6/3», «SWL»): ipinapakita ng module ang mga ito pagkatapos ng «+», at sa **mapusyaw na asul** ang mga nagdedeklara lamang ng ibang band. Sa itaas ng listahan pinipili mo ang ayos (callsign, azimuth, distansya), ang pinakamalayong distansya sa km, ang **Nascondi assenti** (Itago ang mga wala) at ang **Solo questa banda** (Ang band na ito lamang); ang hindi nagdedeklara ng band ay laging nananatili sa listahan.
- Ipinapadala ng **Enter** ang mensahe; sa **Diretto alla stazione scelta** (Diretso sa napiling istasyon) nagiging «/cq CALLSIGN …» ito para sa kanya lang.

> ⚠ Pansin: Hindi kailanman kusang sumusulat sa chat ang module: bawat mensahe ay galing sa iyo.

### Sked

Sa ilalim ng mga user ay naroon ang panel na **Sked**. Binabasa ng module ang mga mensahe sa pagitan mo at ng ibang istasyon (direkta, o pampubliko na may callsign mo) at kinikilala ang mga mungkahing sked na may frequency at oras, halimbawa «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Naiintindihan nito ang mga salita ng sked (mungkahi, kumpirmasyon, «salamat sa QSO», pag-atras, «sa loob ng 5 minuto», «ngayon») sa Ingles, Italyano, Aleman (pati Swiss, Austrian at Luxembourgish), Pranses (pati Belgian), Olandes/Flemish, Danish, Swedish, Norwegian, Icelandic, Finnish, Estonian, Latvian, Lithuanian, Polish, Czech, Slovak, Slovenian, Croatian, Serbian, Bosnian, Montenegrin, Macedonian, Bulgarian, Ruso, Ukrainian, Belarusian, Romanian, Hungarian, Albanian, Griyego, Turkish, Espanyol, Catalan, Galician, Basque, Portuges, Maltese, Irish, Welsh, Georgian at Armenian (pati nakasulat sa letrang Latin at walang tuldik). Para sa bawat sked: oras na UTC, callsign, locator (mula sa mensahe o sa listahan ng mga user), frequency, banda, mode at kalagayan.

| Kalagayan | Kailan |
|---|---|
| proposto | iminungkahi ng isa sa dalawang istasyon ang frequency at oras |
| confermato | dumating ang «ok», «cfm», «rr», «va bene»… (pati sa parehong mensahe ng mungkahi) |
| fatto | ang QSO sa istasyong iyon sa bandang iyon ay nasa log ng YA-CONTEST, o dumating sa chat ang «tnx qso» |
| scaduto | lumipas ang 15 minuto mula sa itinakdang oras nang walang QSO |

- Isang minuto bago ang oras, nagiging **kulay-kahel** ang hanay, sa oras mismo **lila** (nang dalawang minuto); lumalabas ang babala sa itaas ng listahan at sa linya ng mga mensahe ng YA-CONTEST. Kapag naka-on ang **Suono** (Tunog), maririnig din ang tunog ng babala ng system.
- **Vai** (Pumunta; o double-click sa hanay, o Enter): pumupunta ang YA-CONTEST sa frequency ng sked (ang totoo: ang programa na ang bahala sa transverter), inilalagay ang mode, callsign at locator sa field at, kapag naka-on ang **Gira il rotore** (Iikot ang rotator) at may naka-configure na rotator, iniikot ang antenna papunta sa istasyon. Ang **Maiusc+click** sa Vai (o ang item sa right-click menu) ay umiikot sa long path.
- Ang **Nuovo…** (Bago…), **Modifica…** (Baguhin…) at **Elimina** (Burahin; o ang key na Canc) ay para sa mga sked na napagkasunduan nang pasalita, sa telepono o sa ibang chat. Gamit ang right-click maaari mo ring palitan ang kalagayan.
- Sine-save ang mga sked bawat session, sa folder na `sked` ng profile: sa muling pagbukas ng parehong log, makikita mo muli ang listahan.

> ℹ Paalala: Maingat ang pagkilala: ang mensaheng walang frequency sa loob ng mga banda ng contest, o walang oras o salitang pang-sked (sked, QRV, pse, try, ok…), ay walang nalilikha. Kung may kulang na sked, idagdag ito gamit ang **Nuovo…** (Bago…).

### Aircraft scatter

Kapag may napiling istasyon, hinahanap ng module ang mga eroplanong dadaan sa ibabaw ng radio horizon ninyong dalawa sa susunod na 15 minuto, malapit sa path (corridor na 25 km). Para sa bawat isa ipinapakita ang simula, tagal, flight, flight level, layo mula sa path at elevation mula sa iyo at mula sa DX. Kulay-ube ang mga window na bukas ngayon, pula ang mga magbubukas sa loob ng 3 minuto. Naghahanda ang **Testo AS in chat** (AS text sa chat) ng mensaheng may susunod na window, na babasahin mo muna bago ipadala.

Sinasabi ng **Zona forte** kung ilang segundo dumaraan ang eroplano nang napakalapit sa linya ng dalawang istasyon, kung saan mas malakas ang repleksiyon: sa gitna ng 650 km na landas, mga 5 km sa bawat gilid sa 144 MHz at 1.7 km sa 432 MHz. Ang **Riflessi laterali (beta)**, na binubuksan sa settings, ay para sa oras na hinaharangan ng bundok ang tuwid na linya: inililista nito ang mga eroplanong wala sa linya na nakikita ng dalawang istasyon. Dapat ninyong itutok pareho sa eroplano, hindi sa kabilang istasyon; iniikot ng click sa hanay ang iyong antenna. May dalawang tantiya ang loss, isang optimista at isang maingat, dahil kulang pa ang mga sukat. Isinasama lang ang mga bundok kung may Copernicus terrain; kapag aktibo ang AirScout, hindi lumalabas ang listahan.

Ang mga pinagkukunan ng eroplano, sinusubukan sa ganitong pagkakasunod:

| Pinagkukunan | Ang kailangan |
|---|---|
| VRS server (Virtual Radar Server) | address, user at password; binabasa ito ng **Importa il file .feed di AirScout** (I-import ang .feed file ng AirScout) mula sa file na gamit mo na sa AirScout |
| airplanes.live | isang API key (may bayad na ang mga plano ngayon) |
| adsb.fi | wala: bukas na data, para sa personal na gamit lang |
| OpenSky | client_id at client_secret ng account mo; kumokonsumo ng daily credit ang mga request |

Nananatili ang mga credential sa file na `modulo-vhf.json` ng profile mo, sa computer na ito: hindi napupunta sa mga log o sa mga diagnostic file.

### AirScout

Kung gumagamit ka ng AirScout ni DL2ALF, buksan ang server nito sa mga opsyon ng AirScout (UDP, port 9872): hinihingi ng module ang path papunta sa napiling istasyon at ipinapakita ang mga pinakamalapit na eroplano kasama ang kanilang «potential» (100 = magagamit ngayon, 50 = puwedeng maging magagamit). Binubuksan ng **Mostra in AirScout** (Ipakita sa AirScout) ang path sa mapa nito. Kung hindi sumagot ang AirScout sa loob ng 30 segundo, ang internal na kalkulasyon ang gagamitin ng module.

### Terrain (Copernicus)

Kahit walang AirScout, kayang suriin ng module ang line of sight sa ibabaw ng terrain, ang sa iyo at sa DX papunta sa eroplano, gamit ang digital model na Copernicus (GLO-90, mga 90 m; GLO-30 kapag hiniling). Dina-download lang ang mga tile kung bubuksan mo ang **Scarica il terreno Copernicus** (I-download ang Copernicus terrain) at sa kahabaan lang ng path; nananatili ang mga ito sa folder na `dem` ng profile. Sa **Impostazioni…** (Mga setting…) pinipili mo rin ang taas ng antena mo at ang k factor (4/3 bilang default).

> ℹ Paalala: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Mga tool sa VHF: Tropo, Nel fascio, Multibanda, MS / EME

Sa ibaba, katabi ng tab na **Aircraft scatter**, may limang tab na tulong para sa contest. Nasa dulo ng **Impostazioni…** (Mga setting…) ng module ang mga setting, sa bahaging «Strumenti VHF» (Mga tool sa VHF). Ang una, **Pagtutok ng antenna**, ay nagsasabi kung saan mainam ipihit ang antenna: pinagsasama nito ang km ng mga istasyong kokontakin pa sa bawat direksiyon (ON4KST chat, cluster, mga sked sa susunod na 10 minuto at, nang may maliit na bigat, ang mga database ng locator) at ibinababa sa ranggo ang mga direksiyong kapapakinggan lang. Dinadala ng **Ipihit**, o ng click sa compass rose, ang antenna roon. Lumilipat ang **Paglibot sa pakikinig** mula sa isang direksiyon patungo sa susunod ayon sa mga oras na isinulat mo (azimuth/segundo, hal. `325/60, 0/60`), o sa mga kinuha **Mula sa pinakamahusay** o **Mula sa pinakamataong subsquare**: naghihintay ito habang nagpapadala ka o may call sign sa field, at naka-pause kapag ipinihit mo ang antenna sa ibang paraan. Katabi ng bawat hinto ang lungsod at ang mga 6 na karakter na subsquare na may pinakamaraming istasyon sa direksiyong iyon (hal. «Roma JN61FU 23, JN61GV 23»), binilang mula sa database ng IARU robot (iaru.oevsv.at) sa loob ng 750 km mula sa iyo; binabago ang layo sa **Mga subsquare sa loob ng km**. Binubuksan ng **Lahat ng subsquare** ang buong listahan, bawat grid square at para sa lahat ng bansa: isang click para ipihit ang antenna roon. Sa ilalim ay may mga hakbang na **±1, ±2, ±5 at ±10** degree, ang **malayang pag-ikot** sa dalawang panig at **STOP**. Kapag pinili ang **Isama ang pagtataya ng tropo**, mas mabigat ang mga istasyong lampas 200 km kung saan bukas ang tropo. Gumagana mula 144 MHz pataas; sa 50 at 70 MHz gamit ang sarili nitong kahon; patay sa HF. Kung walang rotator, paalala pa rin ito para manu-manong ipihit.

**Tropo** — pagtataya ng tropospheric propagation para sa susunod na 72 oras, kinakalkula gamit ang makina ng **LIVETROPOVHF** ni IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): binabasa nang kulay-kulay ang mga mapa ng tropo index ni William Hepburn (dxinfocentre.com) at ni F5LEN (tropo.f5len.org) at kinukuhanan ng sample sa kahabaan ng great circle mula sa locator mo papunta sa mga pangunahing bansa (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Hilagang Aprika…). Sa kahon katabi ng **I-refresh** pinipili ang pinagmulan: ang dalawang mapa o isa lang, o kaya **sarili (GFS)**, ang «sarili» na pagtataya ng LIVETROPOVHF na kinakalkula ng module mula sa mga profile ng modelong GFS (NOAA). Sakop nito ang mga 1000 km sa paligid ng 4 na karakter mong grid square, tuwing 3 oras sa loob ng 3 araw, gamit ang parehong index na 0 hanggang 10, para sa 144 MHz. Mga 1.5 MB ang dina-download sa loob ng isa't kalahating minuto, kapag pinili mo lang, sa bawat bagong run ng modelo (apat na beses sa isang araw); kung hindi tumutugon ang NOAA, sinusubukan ang Open-Meteo. Maaaring makalusot sa kaniya ang maninipis na duct malapit sa lupa.

- May isang hanay bawat direksyon (azimuth at distansya) ang talahanayan at isang kolum bawat 6 na oras; ang numero ay ang average na index sa path, sa mga kulay ng legend ni Hepburn. Ang «Fino a» (Hanggang) ay ang distansya kung hanggang saan nananatiling 3 pataas ang average.
- Ipinapakita ng rosas sa kaliwa ang parehong mga direksyon sa oras na pinili sa **Ora** (Oras): umaabot ang may kulay na sinag hanggang saan nananatiling bukas ang duct.
- Sa itaas ang pinakamahusay na inaasahang pagbubukas, kasama ang azimuth kung saan iikot ang antena at ang mga bandang susubukan (index 2–4: 144; 4–6: pati 432; 6–8: pati 1296; mula 8: duct, pati ang mga microwave), limitado sa mga banda ng contest.
- I-click ang isang hanay (o ang sinag): mga detalye at **Gira il rotore** (Iikot ang rotator) papunta sa direksyong iyon.
- Dina-download ang mga mapa gaya ng ginagawa ng LIVETROPOVHF (parehong mga pahina, parehong mga file, bawat 6 na oras) at itinatago sa folder na `tropo` ng profile: kapag muling binuksan ang module sa loob ng 6 na oras, hindi na muling dina-download. Kung itinuro mo ang folder ng isang naka-install na **LIVETROPOVHF** at may mga bagong mapa roon (folder na `Dati`), ginagamit ng module ang mga iyon nang walang dina-download; binubuksan ng **Apri LIVETROPOVHF** (Buksan ang LIVETROPOVHF) ang programa para sa buong mapa at sa mga spot nang real time.

> ℹ Paalala: Ang index ay isang pagtataya ng modelo: laging kumpirmahin sa mga beacon at sa mga spot ng cluster.

**Nel fascio** (Nasa beam) — sino ang nasa loob ng lobe ng antena ngayon. Ang azimuth ay galing sa rotator ng YA-CONTEST (kapag may **Segui il rotore** (Sundan ang rotator)); kung walang rotator, ikaw ang pipili nito nang mano-mano. Ang lapad ng beam bawat banda ay itinatakda sa **Impostazioni…** (Mga setting…) (default 30° sa 144, 20° sa 432, 12° sa 1296).

- Mga pinagmulan: mga user ng ON4KST chat (naka-bold), mga spot ng cluster mula 50 MHz pataas na may locator (mula sa komento o sa mga database), mga database ng locator (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, mula sa parehong mga folder ng YA-CONTEST).
- Sa abo ang mga nakausap mo na sa kasalukuyang banda, sa kahel na may ★ ang mga bagong square; sa ibaba ang listahan ng mga bagong square sa direksyong iyon. Pagkakaayos ayon sa puntos (una ang mga bago) o ayon sa distansya.
- Inilalagay ng isang click sa hanay ang call sign at locator sa field ng YA-CONTEST.

**Multibanda** (Maramihang banda) — pagkatapos ng bawat QSO, lumalabas ang mas matataas na banda ng contest kasama ang istasyong iyon: tapos na o gagawin pa, kung saan ito lumalabas na aktibo (ON4KST chat ngayon, EME/GHz database, mga log ng mga naunang contest sa folder ng mga log) at ang puntos (km IARU). I-click ang isang banda para ihanda ang mensahe (default «QSY 432.200?», nababago). Ipinapadala ito nang pribado ng **Invia in chat e crea gli sked** (Ipadala sa chat at gumawa ng mga sked) sa ON4KST chat at nagdadagdag sa listahan ng Sked ng isang entry para sa bawat bandang gagawin pa (ang una sa loob ng 3 minuto, pagkatapos ay bawat 3); hindi sumusulat sa chat ang **Solo sked** (Sked lamang). Ang mga band na idinedeklara ng istasyon sa pangalan nito sa chat ay may markang «dichiarata in chat» (idineklara sa chat).

**MS / EME** — isulat ang locator ng kausap (o pumili ng istasyon sa chat).

- Sa kaliwa ang mga susunod na rurok ng mga pangunahing meteor shower (Quadrantids, Lyrids, Eta Aquariids, Daytime Arietids at Zeta Perseids, Southern Delta Aquariids, Perseids, Draconids, Orionids, Leonids, Geminids, Ursids), na may petsang kinakalkula bawat taon mula sa solar longitude at ZHR mula sa kalendaryo ng IMO (International Meteor Organization). I-click ang isang shower para piliin ito.
- Sa gitna, bawat oras, ang posisyon ng radiant na nakikita mula sa gitnang punto ng koneksyon at isang tantiya ng ani (sa dilaw ang pinakamahusay na oras): dapat nasa itaas ng horizon ang radiant, mas mabuti sa katamtamang taas at nasa gilid ng path. Sinasabi ng gilid kung saang panig ililipat ang antena nang ilang degree.
- Sa kanan ang Buwan (azimuth at elevation mula sa iyo at mula sa kausap) at ang mga EME window sa susunod na 48 oras, ibig sabihin kapag nasa itaas ang Buwan ng pinakamababang elevation (default 5°) mula sa dalawang istasyon. Ang posisyon ng Buwan ay galing sa LIVETROPOVHF (katumpakang mga 0,3°). Sa itaas ay may Doppler din ng sarili mong echo at ang Doppler kasama ang kausap, at ang **Sundan ang Buwan**, na nagpapasunod dito sa rotator ng YA-CONTEST (kabanata 10, «Mga rotator»).

### Panadapter sa VHF module

Ipinapakita ng tab na **Panadapter** (sa ibaba, katabi ng **Aircraft scatter**) ang parehong panadapter ng YA-CONTEST — spectrum, waterfall, zoom, nakapirming scale, mga kulay, mga label ng cluster, ON4KST chat (sa violet) at skimmer — pero sa ikalawang screen, kasama ng chat. Inililipat ito ng **Stacca in una finestra** (Ihiwalay sa isang window) sa hiwalay na window; kapag isinara ito, bumabalik sa tab.

- **Iisang programa lamang ang gumagamit ng SDR sa isang pagkakataon.** Hinihingi ng **Apri il panadapter** (Buksan ang panadapter) ang SDR sa YA-CONTEST: doon nagsasara ang panadapter (at ang CW reception mula sa SDR) at bumubukas ang SDR sa module. Kung muli mong bubuksan ang panadapter sa YA-CONTEST, isinasara ng module ang sa kanya at bumabalik ang SDR sa pangunahing programa; kapag isinara ang module, nagiging malaya ang SDR. Para laging manatili ang SDR sa pangunahing programa, alisin ang check sa **Panadapter nel modulo VHF** (Panadapter sa VHF module) sa **Impostazioni › Radio, keyer e audio… › Panadapter** (Mga setting › Radyo, keyer at audio… › Panadapter): makakatanggap ang module ng pagtanggi kasama ang dahilan.
- **Pinagmulan at mga setting** (SDRplay, IC-7610, TCI o ExtIO, mga gain, transverter, IF output ng radyo, shift at inversion ng IC-7610, mga channel at threshold ng skimmer) ay nananatiling sa YA-CONTEST: natatanggap ng module ang mga ito kasabay ng koneksyon. Sa module, ang pinipili lamang ay ang bilis ng waterfall, average, mga kulay, scale, mga spot at skimmer.
- **Ang YA-CONTEST ang nagsasagawa ng mga click**: click = QSY, kanang button = split (TX sa na-click na frequency; kanang button sa pulang linya = naka-off ang split), click sa label = QSY at call sign sa field gaya sa band map. Umiiral ang parehong mga patakaran ng pangunahing programa: walang pag-transmit sa mga segment ng beacon, walang utos habang nagta-transmit.
- **CW at RTTY skimmer**: tumatakbo sa module sa I/Q na natatanggap ng module, na may tig-isang kahon; napupunta ang mga call sign sa band map ng YA-CONTEST (SKM, mga beacon sa amber) at bumabalik sa panadapter bilang mga label.

**IC-7610 sa itaas ng 50 MHz.** Tumatanggap ang IC-7610 hanggang 60 MHz (HF at 6 m). Mula 4 m pataas (70, 144, 432 MHz…) kailangan ang transverter ng radyo (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Mga setting › Radyo, keyer at audio… › Transverter › Sa radyo)): ipinapakita kung gayon ng scale ang tunay na frequency (IF + oscillator) at bumabalik sa IF ang mga click. Kung wala ang transverter, o hindi naipapasok ng oscillator nito ang banda sa saklaw ng radyo, sa halip na scale ay lumalabas ang babalang «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 sa itaas ng 50 MHz: kailangan ang transverter… para sa banda …) kasama ang button na **Apri le impostazioni…** (Buksan ang mga setting…) (binubuksan ang tab na Transverter sa YA-CONTEST); humihinto ang skimmer hanggang maging tunay ang scale. Ang parehong patakaran ay umiiral sa panadapter ng YA-CONTEST.
