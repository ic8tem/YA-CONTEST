# YA-CONTEST - Manuale d'uso

## 1. Che cos'è YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") è un logger per contest radioamatoriali HF e VHF, scritto da IC8TEM. Gira su Windows (da Windows 7 SP1 a Windows 11), Linux e macOS, in C# con .NET 8 e Avalonia. È software libero: GNU General Public License v3.0 o successiva.

Il programma ha **una sola finestra**, che si adatta allo schermo: dal portatile a 1024×768 al monitor da 1920×1080 e oltre. Dentro la finestra ci sono il log, il campo del nominativo con lo scambio, le macro F1–F12, il check partial, il punteggio, il cluster, la mappa, il testo ricevuto in RTTY e CW con la sua cascata, e il riquadro dei QTC nel WAE.

Cosa fa, in breve:

| Parte | Cosa c'è |
|---|---|
| Contest | 435 definizioni di contest in `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE con QTC, contest RTTY, VHF IARU e ARI, QSO party…); si importano anche le definizioni UDC di N1MM |
| Punteggio | in tempo reale: doppi, moltiplicatori, stato del nominativo su ogni banda, distanze e azimut, rate, ODX |
| Inserimento | Invio ESM come N1MM oppure stile CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, locatori, controllo dello scambio prima di registrare |
| Radio | CAT con Hamlib (porta COM/USB con ponte interno, oppure rigctld), radio in rete Icom e Kenwood TS-890/TS-990 con audio LAN, PTT, TUNE |
| CW | WinKeyer, linee DTR/RTS, tono audio o CW via CAT; decodificatore CW con cascata orizzontale e DeepCW; tastiera CW |
| RTTY | ricezione con il motore IonoTTY (decoder A, B e C = DeepRTTY), cascata verticale come MMTTY, AFC, ATC, mute di un tono, Repeat Match; trasmissione AFSK o FSK |
| SSB | messaggi vocali WAV lavorati come in WavPTT (volume, filtro, compressore), voce composta lettera per lettera, TCI |
| Periferiche | amplificatori (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotori (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Rete | cluster telnet con skimmer, UDP come N1MM, WSJT-X/JTDX/MSHV, punteggio online, Club Log, QRZ.com, multi-operatore con interlock |
| Esportazioni | Cabrillo 3, ADIF, EDI (un file per banda), CSV, etichette QSL, riepilogo; importazione di Cabrillo, ADIF ed EDI |
| Sicurezza del log | ogni QSO è scritto subito su disco, annulla, copia di sicurezza in una cartella |

**Crediti principali.** Motore RTTY: IonoTTY di OK2ZAW (GPL-3). Decoder C: DeepRTTY di e04. Decodificatore CW: CWKey di IZ0JNY (GPL-3), co-sviluppo IC8TEM; DeepCW di e04 (MIT) con ONNX Runtime. CAT e rotori: Hamlib (LGPL). Protocolli dei rotori e CALL3 da YA-ROT di IC8TEM. Icom in rete: porting da wfview. Paesi: cty.dat di AD1C. Confini delle zone CQ e ITU: HB9HIL (MIT). Interfaccia: Avalonia; caratteri Inter e Roboto Mono. Ispirazione: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). L'elenco completo è nel capitolo 19.

> ATTENZIONE: Le regole dei contest segnate «da verificare» nell'elenco dei contest vanno confrontate con il regolamento ufficiale prima della gara.

## 2. Installazione e primo avvio

### Pacchetti

Non serve installare .NET: ogni pacchetto contiene già tutto.

| Pacchetto | Sistema | Note |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | Hamlib incluso, con DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | installer dello stesso pacchetto |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | Hamlib incluso, con DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib incluso, con DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 e successivi, 32 bit | .NET 6, Hamlib incluso, **senza DeepCW**. I collegamenti a internet usano TLS 1.2: non provato su Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 e successivi | installer dello stesso pacchetto. I collegamenti a internet usano TLS 1.2: non provato su Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 e successivi, 64 bit | .NET 6, Hamlib incluso, **senza DeepCW**. I collegamenti a internet usano TLS 1.2: non provato su Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib dal pacchetto `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib dal pacchetto `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib dal pacchetto `libhamlib4`, **senza DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **senza DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib da Homebrew; app non firmata |

I pacchetti stanno nella pagina *Releases* del progetto su GitHub.

**Windows.** Con lo zip: decomprimi la cartella e avvia `YA-CONTEST.exe`. Con l'installer: segui le pagine (italiano, inglese o spagnolo); puoi scegliere l'icona sul desktop. L'installer chiede i permessi di amministratore, oppure di installare solo per te.

**Avviso di Windows alla prima installazione.** YA-CONTEST per Windows non ha la firma digitale a pagamento. La prima volta Windows può mostrare «PC protetto da Windows» con «autore sconosciuto». Scarica il programma solo dalla pagina ufficiale, `https://github.com/ic8tem/YA-CONTEST/releases`. Se l'hai preso da lì, premi **Ulteriori informazioni** e poi **Esegui comunque**. Per essere sicuro che il file sia quello pubblicato, apri il Prompt dei comandi nella cartella del file e scrivi `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: il numero deve essere uguale a quello accanto al nome del file in `SHA256SUMS.txt`, nella stessa pagina. Se è diverso non aprirlo e scaricalo di nuovo.

**Linux.** Decomprimi e avvia `./YA-CONTEST`. Per la radio serve il pacchetto `libhamlib4`; per le porte seriali il tuo utente deve stare nel gruppo `dialout`.

**macOS.** Decomprimi; l'app non è firmata, quindi il sistema chiede conferma alla prima apertura. Hamlib si installa con Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Cartelle dei dati

Impostazioni, log e banche dati non stanno nella cartella del programma, ma nella cartella del profilo:

| Sistema | Cartella del profilo |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux e macOS | `~/.config/YA-CONTEST` |
| Versione portatile | `profilo` dentro la cartella del programma |

Dentro la cartella del profilo:

| File o cartella | Contenuto |
|---|---|
| `impostazioni.json` | tutte le impostazioni |
| `impostazioni.buona.json` | copia delle impostazioni fatta all'ultimo avvio riuscito: si usa da sola se il file si rovina |
| `impostazioni.illeggibile-DATA.json` | il file rovinato, messo da parte |
| `edi-scritti.json` | serve a riconoscere i file EDI cambiati a mano |
| `log` | i log (`.yalog`) e il testo decodificato del giorno (`decodifica_AAAAMMGG.txt`) |
| `dati` | banche dati: Master.dta, MASTER.SCP, call history, CALL3, file VHF |
| `voce` | lettere e cifre registrate per la voce composta |
| `WAV` | i file dei messaggi vocali |
| `contest` | definizioni di contest importate (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | cty.dat scaricato (ha la precedenza su quello del programma) |
| `regolamenti.json` | esito dell'ultimo controllo dei regolamenti |
| `eccezioni-nominativi.txt` | i paesi che hai dato tu ai nominativi («… è di…», capitolo 5) |

**Versione portatile.** Nel pacchetto c'è il file `portable.txt.esempio`. Rinominalo in `portable.txt`: da quel momento impostazioni e log stanno nella cartella `profilo` accanto al programma, per esempio su una chiavetta USB. L'installer non copia `portable.txt`.

### Primo avvio

1. La prima volta su ogni PC si apre **Bande di questa postazione**: segna quelle che puoi usare da qui. Poi, in una nuova installazione, si apre la **Verifica guidata**: un passo alla volta controlla nominativo, radio, trasmissione, audio e il resto (capitolo 15). Se l'hai spenta e il nominativo manca, si apre la finestra **Stazione**: scrivi nominativo e locatore.
2. **Da dove cominci?** L'ultima pagina della guida fa scegliere fra **Comincia un contest** (l'elenco si apre sui prossimi 30 giorni), **Log di stazione** e **Log di prova** (capitolo 4). Se hai saltato o spento la guida la stessa scelta arriva in una finestra piccola, solo finché non hai mai avuto un log. Con **Decido dopo** non si apre nessun log: i tre comandi sono nel menu **File**. Chi aggiorna ritrova il suo ultimo log.
3. **Impostazioni › Radio, keyer e audio…**: collegamento della radio, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…**: cluster, UDP, punteggio online.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati**.
6. Per la fonia: **Impostazioni › Macro e messaggi vocali…**.

**Il tuo primo contest.** Dall'apertura del programma all'invio del log, in breve:

1. **Fai una prova.** Con **File › Log di prova** scrivi qualche QSO inventato: il programma si comporta come in gara ma non trasmette. Quando hai finito, **File › Cancella il log di prova…**.
2. **Scegli la gara.** **File › Nuovo contest…**: cerca il contest, selezionalo e premi **Avanti**. Fermando il mouse su una riga leggi il regolamento.
3. **Controlla i tuoi dati.** La maschera chiede nominativo, locatore, potenza e categoria: finiscono nel log da mandare. Scegli la categoria prima di cominciare.
4. **Controlla i messaggi.** Subito dopo il programma mostra i messaggi dei tasti F per quel contest: CQ, scambio, saluto (capitolo 6).
5. **Prova la radio.** La frequenza nella striscia in alto deve seguire quella della radio. Poi prova un messaggio su un carico fittizio, o a potenza minima su una frequenza libera. **Esc** ferma tutto.
6. **Scegli come operare.** **RUN** se chiami tu, con il CQ su **F1**; **S&P** se cerchi chi chiama: girando la sintonia o con un clic su uno spot (capitolo 11).
7. **Fai il QSO.** In RUN scrivi il nominativo di chi ti risponde e premi **Invio**: parte lo scambio. Scrivi quello che ricevi e premi di nuovo **Invio**: parte il saluto e il QSO va nel log (ESM, capitolo 5). Sotto i campi leggi se è un doppio o un moltiplicatore nuovo.
8. **Se sbagli**, doppio clic sulla riga del log per correggere, o **Ctrl+Maiusc+Z** per annullare l'ultima modifica. Ogni QSO è scritto subito su disco: se il PC si spegne, riapri il programma e continui.
9. **A fine gara** apri **File › Prepara il Cabrillo per l'invio…** (nei contest VHF con log EDI, **File › Prepara i log EDI per l'invio…**). Guarda le segnalazioni, poi salva il file.
10. **Manda il file** come dice la finestra, entro la scadenza scritta nel regolamento, e premi **Log inviato**. Il programma non spedisce da solo il log all'organizzatore.

### Aggiornare le banche dati

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** scarica `cty.dat` da country-files.com (AD1C) e `MASTER.SCP` da supercheckpartial.com. I file vanno nel profilo; il programma li rilegge subito, anche in gara: paesi e punti si ricalcolano e il log aperto resta com'è, con il suo Annulla. Un messaggio nella barra in basso dice cosa è stato aggiornato. I paesi che hai corretto tu («… è di…») restano.

**Aggiornamenti del programma.** A ogni avvio (dopo 15 secondi) e poi ogni 6 ore, YA-CONTEST guarda su GitHub se c'è una versione più nuova. Di serie fa tutto da solo e **mai durante il contest**: in gara non cerca e non scarica niente, aspetta la fine (**Controlla adesso** funziona sempre). Poi scarica la versione nuova in sottofondo, controlla che il file sia identico a quello pubblicato (SHA-256 dichiarato da GitHub), avvisa con una scritta in basso e la installa **quando chiudi il programma**; la volta dopo si apre già aggiornato. Se il contest del log aperto è in corso, o l'ultimo QSO è di meno di un'ora fa, non installa niente e aspetta la chiusura successiva. Lo stesso se stai spegnendo il PC. Se dalla stessa cartella è aperta un'altra copia di YA-CONTEST, o il modulo VHF aperto da te, l'aggiornamento aspetta la chiusura successiva: in quel caso chiudi il modulo prima del programma. Quello aperto dal programma si chiude da solo. Il log, le impostazioni e il profilo portatile restano. Le stesse scelte sono in **Impostazioni › Rete… › Aggiornamento automatico**, con il tipo di installazione e la data dell'ultimo controllo. Come si aggiorna dipende da come l'hai installato:

| Installazione | Come si aggiorna |
|---|---|
| Windows col setup | Alla chiusura parte il setup nuovo in silenzio (se avevi installato per tutti gli utenti, Windows chiede il permesso di amministratore). |
| Linux col pacchetto .deb | Con apt, come il resto del sistema: il pacchetto aggiunge da solo l'archivio firmato di YA-CONTEST, quindi arriva con **Aggiornamenti software** o con `sudo apt update && sudo apt upgrade`. Gli aggiornamenti automatici del sistema (unattended-upgrades) non lo toccano, così non cambia in piena gara. In più lo fa il programma: scarica il pacchetto nuovo e alla chiusura lo installa; il sistema ti chiede la password. Se apt l'ha già aggiornato non chiede niente. |
| Linux: `.rpm`, Arch, Slackware | Il programma scarica il pacchetto nuovo e alla chiusura lo installa; il sistema ti chiede la password. |
| Cartella portatile (zip di Windows, tar.gz di Linux, zip di macOS), `.AppImage`, `YA-CONTEST.app` | Alla chiusura la versione nuova prende il posto della vecchia: i file tuoi (profilo, portable.txt, log) non si toccano. Se qualcosa va storto torna da sola la versione di prima. Con `.AppImage` e `YA-CONTEST.app` la vecchia resta accanto, col nome che finisce per `.vecchio`, finché la nuova non si è aperta: se la nuova non parte, cancellala e togli `.vecchio` dal nome. Serve che la cartella sia scrivibile; se non lo è si apre la pagina della release. |

**Quanto dura.** Lo scambio dei file di solito è questione di secondi; su un PC lento o carico può durare un paio di minuti. Se intanto fai doppio clic su YA-CONTEST non si apre subito: aspetta la fine e si apre da solo, una volta sola.

**Se l'aggiornamento si interrompe** (corrente, antivirus), con la cartella o col setup di Windows, al primo avvio YA-CONTEST rimette la versione di prima, si riapre e te lo dice. Se invece non si apre, nella sua cartella trovi `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` su Linux e Mac): fai doppio clic e torna la versione di prima. Il file c'è solo finché la versione nuova non si è aperta bene. Col setup, Windows rimette la versione di prima anche da solo, la prima volta che rientri; se avevi installato per tutti gli utenti può chiederti il permesso di amministratore.

> NOTA: se il percorso di Windows ha un accento (per esempio l'utente «Nicolò»), fino alla 0.9.9 l'aggiornamento automatico non si installava: questa versione scaricala a mano, le successive arrivano da sole.

**Aiuto › Aggiornamenti del programma** ha: **Controlla adesso**; **Installa ora l'aggiornamento scaricato (e riapri)**; **Torna alla versione precedente…**; **Controllo automatico all'avvio e ogni 6 ore** sì/no; **Scarica da solo e installa alla chiusura** sì/no (con «no» si apre una finestra che chiede: **Installa ora e riapri**, **Alla chiusura**, **Più tardi**, **Salta questa versione**); **Anche le versioni di prova** sì/no (con «no» arrivano solo le versioni ufficiali).

**Tornare alla versione precedente.** Se una versione nuova non ti va bene, **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** scarica quella che avevi prima, la controlla e la rimette; log e impostazioni restano. La versione scartata non si installa più da sola: il programma aspetta la successiva. Serve internet e non si scende sotto la 0.9.5. Se con la versione nuova hai aperto dei log, fanne prima una copia. Con i pacchetti Linux il programma scarica il file e ti dà il comando da scrivere.

**Pacchetti di Linux.** La password la chiede il sistema (polkit, comando `pkexec`), non YA-CONTEST. Se annulli, se la password è sbagliata o se il sistema è occupato, resta la versione di prima e il programma lo dice una volta; quella versione non si ripropone da sola. In **Impostazioni › Rete… › Aggiornamento automatico** trovi il motivo e il comando da dare a mano; per riprovare: **Aiuto › Aggiornamenti del programma › Controlla adesso**. Se `pkexec` manca, il pacchetto si scarica e lo installi tu con quel comando. Dove i pacchetti non si possono installare così (per esempio Fedora Silverblue) si apre la pagina della release.

> NOTA: Con `.rpm`, Arch e Slackware l'aggiornamento automatico parte dalla versione che lo contiene: quella la installi a mano, le successive arrivano da sole. L'installazione dei pacchetti Linux dal programma non è stata ancora provata su sistemi veri.

Per installare su Linux con apt (una volta sola; poi gli aggiornamenti arrivano da soli):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Oppure scarica `ya-contest_<versione>_amd64.deb` dalla pagina della release e installalo con `sudo apt install ./ya-contest_<versione>_amd64.deb`: l'archivio si aggiunge da solo, la prima volta; se poi lo togli non torna. I comandi sono `ya-contest` e `ya-contest-vhf`, e le due voci sono nel menu delle applicazioni (Radioamatori). Per togliere tutto: `sudo apt purge ya-contest`.

**Banche dati incluse.** Il pacchetto contiene già `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (locatori VHF) e `vhfdb_eme_ghz.txt` (EME e GHz), nella cartella `data/db` del programma: il check partial, l'N+1 e i locatori funzionano subito. `vhf.csv` e `MasterVHF.dta` provengono dal database dei contest europei VHF della IARU Regione 1. Un file con lo stesso nome nella cartella `dati` del profilo prende il posto di quello incluso. Al primo avvio, e poi ogni 7 giorni, il programma scarica da solo `cty.dat` e `MASTER.SCP` aggiornati (in silenzio; solo se c'è qualcosa di nuovo compare un messaggio). I locatori VHF del robot IARU non si scaricano da soli, perché il sito non lo permette ai programmi: resta la copia inclusa finché non ne metti una nuova nella cartella `dati`. Se il check partial non trova nessuna banca dati, nel riquadro compare un avviso con il rimedio.

**Impostazioni › Banche dati › Apri cartella banche dati…** apre la cartella `dati`. Puoi copiarci a mano:

| File | Uso |
|---|---|
| `*.dta` (Master.dta) | check partial; un nome con «VHF» vale come database VHF |
| `*.scp` (MASTER.SCP) | check partial e N+1; il decoder C dell'RTTY lo usa per correggere i nominativi |
| `*history*.txt` | call history: scambio già noto del nominativo. Se il nome comincia con il codice del contest (es. `CQWWCW_history.txt`) vale solo per quel contest |
| `CALL3*` | locatori dei nominativi (VHF) |
| `*VHF*.csv` | locatori dei nominativi (VHF) |
| `*EME*.txt` | locatori delle stazioni EME |
| `groups.json`, `dxcc_matches_one_iota.json` | elenco ufficiale IOTA: nome del gruppo, controllo del riferimento, riferimento proposto (vedi sotto) |

Le banche dati si leggono all'avvio, in sottofondo; **Impostazioni › Banche dati › Ricarica le banche dati** le rilegge senza riavviare.

**Elenco IOTA.** I file ufficiali di iota-world.org sono per uso personale non commerciale, quindi non sono nel pacchetto e il programma non li scarica da solo. Scaricali tu dalla pagina **Downloads** di iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…**): servono `groups.json` e `dxcc_matches_one_iota.json`. Mettili nella cartella `dati` (**Elenco IOTA: apri la cartella dove metterlo…**) e ricarica le banche dati. Se mancano, aprendo un contest con il campo IOTA compare una volta l'avviso con il rimedio; il programma funziona lo stesso, senza nomi dei gruppi e senza il controllo dei riferimenti.

## 3. La finestra principale

Dall'alto in basso:

| Zona | Cosa contiene |
|---|---|
| Barra dei menu | File, Modifica, Visualizza, Impostazioni, Aiuto; a destra nome del contest, nominativo e orologio UTC; accanto, quando servono, la pausa in corso, i tempi sulla banda e il conto alla rovescia di fine gara (capitolo 5) |
| Striscia della radio | frequenza, pulsante del modo, RUN/S&P, TUNE, stato della radio; a destra le bande del contest fra quelle di questa postazione |
| Area dei pannelli | log, testo ricevuto, QTC, check partial, punti, cluster, mappa |
| Riga di inserimento | nominativo, campi dello scambio, tre righe di informazioni e, quando servono, gli avvisi e i QSO «Da finire»; a destra le macro F1–F12 in 3 righe × 4 colonne |
| Barra di stato | QSO, punti, moltiplicatori, QTC, ODX, rate; punteggio; amplificatore; a destra il testo trasmesso e i messaggi |

### Striscia della radio

- **Frequenza** in kHz, letta dalla radio. Diventa rossa, con la scritta «CAT perso», quando la radio non risponde più (capitolo 10). Accanto può comparire in rosso «PTT non rilasciato: controlla la radio» (capitolo 10). Con la IC-9700, se sulla radio è scelto il SUB, nella riga sotto compare **ascolto 432,200 ⇄**: log, numeri e rotore restano sul MAIN, e un clic li scambia. Col «?» in fondo il programma non sa ancora quale dei due ricevitori ha cambiato banda (capitolo 10).
- **Pulsante del modo**. Clic: modo successivo tra quelli del contest; in HF si passa anche da RTTY quando il contest non lo prevede (un avviso ricorda che i QSO valgono 0 punti). Tasto destro: tutti i modi (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Un modo che il regolamento non prevede è segnato «non previsto dal regolamento: QSO a 0 punti»: quei QSO non danno moltiplicatori e la stazione si può ricollegare nel modo giusto. Un modo non ammesso solo sulla banda in uso ha scritto accanto «solo un avviso»: il QSO si registra lo stesso. FM e AM valgono come SSB.
- **RUN / S&P**. Clic: passa da uno all'altro (anche Alt+U). In RUN il pulsante è giallo. In HF cambia anche da solo: F1 mette in RUN, e girando il VFO via dalla frequenza del CQ si passa in S&P. **Ctrl+Q** torna alla frequenza e al modo del CQ, in RUN (capitolo 5).
- **TUNE**: portante per accordare (capitolo 10). Durante l'accordatura il pulsante cambia colore e conta i secondi.
- **− 28 WPM +** (solo in CW, accanto a TUNE): la velocità del CW col mouse, 1 WPM a clic o con la rotella; PagSu / PagGiù di 2.
- **Pannello della stazione** (facoltativo): una riga sotto la striscia, solo se c'è un rotore (capitolo 10, «Rotori») o una radio remota con IP-TRX-CTRL.
- **Stato della radio**: nome della radio e stato del collegamento, split, RIT, keyer e velocità CW, azimut del rotore, eventuali errori dell'RTTY.
- **Bande del contest** (a destra, al massimo 10), fra quelle di questa postazione (capitolo 15). La banda in uso è evidenziata; per il nominativo che stai scrivendo le altre bande sono colorate: moltiplicatore, nuovo, doppio (barrato). Clic su una banda: QSY sull'ultima frequenza usata su quella banda nel modo attuale, altrimenti su una frequenza tipica.

### Barra di stato

A sinistra: `QSO`, `Punti`, `Molt.`, `QTC`, `ODX` (VHF), `Rate` sugli ultimi 10 QSO; poi il punteggio in grande, lo stato dell'amplificatore e, se accesa, la riduzione del rumore `NR 1,2 %` (CPU usata; clic = accende/spegne). Col riascolto acceso c'è anche **↺ 30 s** (capitolo 9). A destra: il testo dell'ultima trasmissione (`TX: …` o `▶ F1 …` in fonia) e i messaggi del programma, che spariscono dopo 8 secondi.

### Disposizione automatica

Con **Visualizza › Disposizione pannelli…** su «automatica» (di serie) la disposizione dipende dalla larghezza della finestra, divisa per la dimensione scelta in Caratteri e dimensione:

| Larghezza | Disposizione |
|---|---|
| meno di 1200 px (compatta) | a sinistra la band map; poi il log, sotto il testo ricevuto nei modi digitali; a destra schede: Check, QTC, Punti, Mappa |
| 1200–1700 px (media) | a sinistra la band map; log, Check partial fisso, schede (Mappa, QTC, Punti) |
| oltre 1700 px (larga) | a sinistra la band map; al centro il log con sotto testo ricevuto e QTC affiancati; a destra Check in alto e schede in basso (nei contest VHF con la mappa: mappa grande in alto a destra, Check e Punti in schede sotto) |

Nei contest VHF la mappa è facoltativa: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (di serie sì).

Fra una colonna e l'altra c'è una divisione da trascinare col mouse per allargare o stringere le colonne (band map, log, check, punti/mappa); le larghezze scelte restano, per ogni disposizione.

Il riquadro **Testo ricevuto** compare solo nei modi digitali (RTTY, PSK, FT8, FT4) e in CW col decodificatore acceso. Il riquadro **QTC** compare solo nei contest che hanno i QTC (WAE). Nei contest con i locatori la mappa è quella dei locatori. La mappa dei locatori si sposta trascinandola col mouse; la rotella cambia lo zoom (resta fermo il punto sotto il mouse); doppio clic = di nuovo centrata sul tuo locatore. Un clic su un pallino mostra per 15 secondi i dettagli del QSO: nominativo, ora, banda, modo, scambio inviato e ricevuto, km, punti e bonus. Nel titolo della mappa: **Etichette** (nomi dei quadrati, quando c'è posto) e **Confini** (coste e confini di Stato, anche sulle mappe delle zone); le scelte restano. La scelta **Stati USA** mostra i 50 stati (Alaska e Hawaii nel riquadro in basso): verdi quelli lavorati (dallo scambio ricevuto), con il conto in basso.

**Fascia del punteggio.** Sotto la striscia della radio, in grande: QSO, punti, moltiplicatori (se il contest li ha), QTC e rate. Nella striscia della radio, accanto allo stato della radio: nei contest VHF l'**ODX** (nominativo e km) con il punteggio a destra nella fascia; in HF il **punteggio**. Nel log l'ultima colonna mostra i moltiplicatori nuovi e, nei contest con bonus (IAC: quadrato nuovo), il bonus preso con quel QSO (es. «bonus +500 JN61»).

**Modo o banda non ammessi.** Se il regolamento non vuole il modo in cui sei su quella banda, sotto i campi compare una riga bordata col motivo, per esempio «⚠ 2 m FM: …». È solo un avviso: il QSO si registra lo stesso. Dove la FM è ammessa da 10 GHz in su, su quelle bande non avvisa. Si spegne in **Tasto Invio** (capitolo 15).

**Fine della gara.** Negli ultimi 15 minuti accanto all'orologio leggi «Fine fra 12 min», poi «GARA FINITA». I QSO fatti dopo restano nel log con «(dopo la fine)» e valgono 0 punti. Succede solo dove date e durata del contest sono certe; l'inizio si corregge nelle ore di attività (Ctrl+O). Si spegne in **Tasto Invio** (capitolo 15).

**Righe del log.** Clic destro su una riga del log apre la finestra di modifica di quel QSO (OK salva, Annulla lascia com'era; il punteggio si ricalcola da capo in ogni caso). Clic destro sullo spazio vuoto del log apre il menu per scegliere quante righe vedere (tutte, ultime 5, 10, 15, 20), con le voci per il QSO selezionato; **Ctrl+tasto destro** su una riga lo apre per quel QSO. Lo stesso da **Visualizza › Righe del log: … — cambia**, che passa a turno fra le scelte. Con un numero il log prende l'altezza di quelle righe e il resto dello spazio va al testo ricevuto e alla cascata.

### Disposizione a zone personalizzata

In **Visualizza › Disposizione pannelli…** spunta **Personalizzata** e scegli una zona per ogni pannello:

| Zona | Posizione |
|---|---|
| Sinistra | colonna a sinistra |
| Centro | parte alta del centro |
| Centro in basso | parte bassa del centro |
| Destra in alto | colonna a destra, sopra |
| Destra in basso | colonna a destra, sotto |
| Nascosto | il pannello non si vede |

| Pannello | Zona di serie |
|---|---|
| Log | Centro |
| Testo RTTY/CW | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti | Destra in basso |
| Cluster | Sinistra |
| Mappa | Destra in basso |

Più pannelli nella stessa zona diventano schede. Una zona vuota sparisce; senza centro l'ultima colonna prende il resto dello spazio. I divisori tra le zone si trascinano col mouse e le misure restano da un avvio all'altro. **Ripristina le zone di serie** rimette la tabella sopra.

> NOTA: Se hai messo il QTC su «Nascosto», Ctrl+Z nel WAE lo riporta nella sua zona di serie.

### Caratteri e dimensione

**Visualizza › Caratteri e dimensione…**:

| Casella | Cosa fa |
|---|---|
| Interfaccia | carattere di menu, pannelli, pulsanti e finestre. Di serie Inter (incluso, zero barrato); oppure un carattere del sistema |
| Spaziatura fissa | carattere di nominativi, campi dello scambio, log, testo ricevuto. Di serie Roboto Mono (incluso, zero barrato) |
| Dimensione | 80, 90, 100, 110, 125, 140, 160 %: ingrandisce o rimpicciolisce tutta la finestra, testo compreso |
| Anteprima | una riga di prova con il carattere a spaziatura fissa |

Il carattere dell'interfaccia vale del tutto dal prossimo avvio; dimensione e spaziatura fissa subito (alcuni campi dal prossimo avvio).

**Per sezione della finestra.** Sotto le caselle generali c'è una tabella con una riga per ogni parte della finestra: Log, Bandmap e cluster, Check partial, Testo ricevuto (RTTY/CW), Punti, QTC, Mappa e Riga di inserimento (nominativo, campi dello scambio e le righe di informazione sotto; i tasti F1–F12 no). Per ognuna scegli il **carattere** («come il resto» = quello generale) e la **dimensione** in punti, riferita al testo principale della sezione (per esempio i nominativi del check partial o il campo del nominativo); «auto» = dimensione di serie, scritta tra parentesi. Il resto della sezione (titoli, intestazioni, campi) cresce o cala in proporzione, compresi i nominativi disegnati nella bandmap e le scritte della mappa. L'anteprima mostra la scelta; **Ripristina** riporta una riga a «come il resto / auto», **Ripristina tutte le sezioni** le riporta tutte. Le scelte valgono subito dopo OK, senza riavviare, e si sommano alla Dimensione generale (%).

**Tema** (menu Visualizza › Tema) sceglie uno dei sei temi di NBMODES-IC8TEM: **Chiaro**, **Notte**, **Nero**, **Pastello azzurro**, **Malva** e **Scia meteorica** (Notte, Nero e Scia meteorica sono scuri), oppure, dopo la linea di separazione, uno dei tre temi propri di YA-CONTEST, tutti scuri e pensati per le lunghe sessioni: **Arancione** (fondo bruno caldo, comandi in arancio, avvisi in giallo oro), **Verde** (console verde scuro, moltiplicatori della seconda serie in verde lime) e **Rosso** (fondo quasi nero con accenti rossi, poca luce blu: adatto alla notte). Nei tre temi i colori di stato restano distinti: nuovo nominativo in celeste (in Rosso in oro pallido), nuovo moltiplicatore in rosso, doppio in grigio barrato. Il pallino segna il tema in uso; il cambio vale subito, senza riavviare, anche per band map, mappe e finestre di dialogo, e resta salvato. Di serie il tema è Notte; chi usava il vecchio tema scuro ritrova Notte, chi usava il chiaro ritrova Chiaro.

### I pannelli

**Log.** Colonne: UTC, Banda, Modo, Nominativo (con «(dupe)» per i doppi), Inviato, poi un campo ricevuto per colonna con le etichette del contest, Pt (punti) e Molt. (moltiplicatori nuovi; «×2», «×3» se il QSO ne porta più d'uno). Nella colonna Banda «⚠» segna un QSO fatto col CAT perso; «(da completare)» un QSO salvato con lo scambio incompleto; «(dopo la fine)» un QSO fatto a gara finita, che vale 0 punti; «(loc. non confermato)» un locatore proposto dal programma e mai sentito. Doppio clic su una riga: modifica del QSO. Tasto destro su una riga: lo stesso. Canc: cancella il QSO selezionato, dopo una domanda. Per le altre scelte, tra cui **Locatore confermato** e **… è di…** (il paese giusto, capitolo 5), Ctrl+tasto destro sulla riga. Dopo un clic sul log basta scrivere: lettere, cifre e Invio tornano nel campo del nominativo.

**Check partial.** Quattro gruppi: nominativi di MASTER.SCP/Master.dta che contengono quello che scrivi (quello identico in colore), **N+1** (nominativi che differiscono di un segno, ordinati per l'errore tipico del modo), **Nel log** (ultimi QSO con nominativi simili; in grigio quelli sulla banda attuale), **Call history / locatore**. Clic su un nominativo: va nel campo del nominativo.

**Moltiplicatori per banda e per modo** (**Visualizza › Moltiplicatori per banda e per modo…** o **Ctrl+M**): una finestra con una tabella per ogni tipo di moltiplicatore (paese, zona, IOTA, provincia…); per ogni valore collegato un segno di spunta nelle colonne delle bande e dei modi (CW, SSB, DIG) dove l'hai già lavorato, e in fondo i totali. Dove il moltiplicatore vale per banda **e** per modo, nella casella della banda ci sono le lettere dei modi: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitali, se il contest ne ammette più d'uno); piena = fatto, tenue = manca. Passando col mouse si legge per esteso. Le lettere ci sono anche nell'ARI DX (C, S, R), dove però il moltiplicatore vale una volta sola per banda. Si aggiorna da sola a ogni QSO; la casella **Cerca** filtra (es. DL, 14, EU-031). Sotto ogni tabella c'è il riepilogo: quanti ne hai lavorati su quanti possibili e l'elenco di quelli che mancano, quando l'insieme è noto (province, stati USA, sezioni e gli altri elenchi del contest; zone CQ 1–40 e ITU 1–90); nell'IOTA, con l'elenco ufficiale caricato, il conto per continente (EU, AF, AS, NA, OC, SA, AN). Per i moltiplicatori che contano per banda (per esempio i powiat dello SP DX RTTY, 380 sigle) c'è anche una riga per banda, «20 m: lavorati 12 su 380, mancano 368»: un clic la apre con l'elenco di quelli che mancano su quella banda. Nella mappa, la scelta **Isole IOTA** mostra i gruppi lavorati in arancio su tutti i gruppi dell'elenco.

**Andamento del rate** (**Visualizza › Andamento del rate…** o **Ctrl+R**): una finestra che si aggiorna da sola dopo ogni QSO (e ogni 30 secondi, perché il rate degli ultimi minuti cambia anche senza QSO nuovi). I doppi non contano.

- In alto i rate in QSO/ora: **ultimi 10 QSO** e **ultimi 100 QSO** (come nella barra di stato: i QSO diviso il tempo dal più vecchio di essi ad adesso), **ultimi 60 minuti**, **ultimi 10 minuti**, e i **migliori 60 minuti** e **migliori 10 minuti** del contest con l'ora in cui sono finiti.
- Il grafico in alto: i QSO di ogni ora UTC, divisi per **banda**, per **modo** o in **run / S&P** (scelta **Barre**). Colori fissi e distinguibili anche da chi non vede bene i colori; oltre otto bande o modi le ultime vanno in «altre». Passando col mouse su un'ora compare il dettaglio: QSO, punti, moltiplicatori nuovi, la divisione per banda/modo, run e S&P, i cumulati e, se c'è, il log precedente alla stessa ora.
- Il grafico sotto, con lo stesso asse del tempo: i **QSO**, i **punti dei QSO** o il **punteggio** cumulati (scelta **Cumulato**). La linea a puntini prosegue fino alla fine del contest al rate degli ultimi 60 minuti.
- **Confronta con**: un log dello stesso contest (di solito quello dell'anno prima) dalla cartella dei log, oppure **Altro file…**; si vede tratteggiato, allineato per ore dall'inizio, con i QSO o i punti cumulati. **Togli** lo nasconde.
- Le tabelle **Per banda** e **Per modo**: QSO, punti, moltiplicatori nuovi, quota sul totale e QSO dell'ultima ora.
- **Proiezione a fine contest**: inizio (l'ora intera del primo QSO) e fine (dalla durata del regolamento, se la definizione la indica), rate medio e attuale, quanti QSO a fine gara al rate attuale e al rate medio, e un punteggio stimato con i moltiplicatori di adesso (in realtà crescono ancora: è una stima prudente).
- **Obiettivo**: scrivi un numero di QSO o di punti; la finestra dice quanti ne mancano e che rate serve fino alla fine, confrontandolo con quello attuale. L'obiettivo resta salvato.

**Punteggio.** Tabella per banda con QSO, punti e una colonna per ogni tipo di moltiplicatore, poi i totali, il punteggio, la formula, (dai 50 MHz in su) le colonne **Media pt** (punti per QSO, con il calcolo del regolamento) e **Media km** (media reale della distanza, senza moltiplicatori né punti bonus), i doppi, il rate sugli ultimi 10 e 100 QSO e la durata.

**Bandmap e cluster.** Gli spot della banda attuale (di serie degli ultimi 30 minuti) su un righello di frequenze cliccabile (capitolo 11).

**Mappa.** Tre viste, dal menu a tendina del pannello: **Locatori (VHF)**, **Zone CQ**, **Zone ITU**. La vista di partenza dipende dal contest.

- Locatori: quadrati lavorati in verde, cerchi a 250, 500, 750 e 1000 km, una linea per ogni QSO (la più lunga, l'ODX, in giallo), il settore del rotore, la stazione cercata come quadratino viola, l'ODX scritto in basso. Serve il tuo locatore in Stazione.
- Zone: planisfero con le zone lavorate in verde e la zona del nominativo in corso in giallo; in basso «zone lavorate: n/40» (o n/90).

## 4. Aprire un contest e intestazione Cabrillo

### Nuovo contest

**File › Nuovo contest…** apre l'elenco dei contest. Nella casella **Cerca** scrivi parte del nome o del codice Cabrillo. È una tabella, una riga per contest: **Data** (la prossima volta che si corre), **Contest**, **Cabrillo / titolo EDI** (il nome scritto nel file del log), **Modi**, **Bande**, **Ore**. Un clic sul titolo di una colonna ordina, un altro clic inverte; di serie l'ordine è per data, da oggi in avanti, e la scelta resta. Una data scritta normale è quella pubblicata; **≈** vuol dire calcolata dalla regola del contest (es. «secondo weekend completo di marzo»), da confermare; in corsivo i contest di cui si sa solo il mese («giorno da fissare») e, in fondo, quelli di cui si conosce solo un'edizione già passata. Fermando il mouse su una riga compare il testo del regolamento. A destra si scelgono l'ambito (**Tutti**, **HF**, **VHF / UHF / SHF**) e le date (**Tutte le date**, **Solo date accertate**, **Prossimi 30 giorni**). I contest riservati alle stazioni di un altro paese, o in cui dal tuo paese non si fanno punti, si vedono **in grigio** con il motivo accanto al nome (es. «in classifica solo stazioni in Germania», «da fuori W/VE non si fanno punti»); il paese viene dal nominativo in **Stazione**. Restano selezionabili.

All'avvio il programma riapre l'ultimo contest e l'ultimo log. Se si apre un contest senza un log indicato, il file è `CODICE_AAAA.yalog`. Se quel log non si trova (chiavetta, disco di rete o cloud non ancora pronti) si ferma e chiede: **Riprova**, **Scegli il log** o **Comincia un log nuovo**. Se cominci un log nuovo, quello di prima non si dimentica: quando ricompare il programma te lo propone.

**Contest a tappe o a serate.** Se all'avvio la tappa del log aperto è finita e un'altra dello stesso contest è in corso, o comincia entro 6 ore, il programma apre da solo un log nuovo con gli stessi dati e lo dice. Il log di prima resta intatto: lo ritrovi in **File › Apri log…**. Non succede con un log che hai aperto tu nelle ultime 24 ore; in multi-operatore, o se le date non sono certe, c'è solo un avviso. Si spegne in **Dati e categoria**, voce **Contest a tappe**.

**I dati di base prima di cominciare.** Scelto il contest con **Avanti** (o doppio clic) si apre la maschera coi dati che andranno nel Cabrillo o nell'EDI: nominativo, locatore, zone, potenza, antenna, indirizzo, quelli che questo contest mette nello scambio (provincia, sezione, IOTA, numero di socio), bande e modi, nome, email, club, operatori, categoria o sezione EDI. Trovi già i valori usati l'ultima volta in quel contest, oppure quelli generali; **Rimetti i dati di Impostazioni › Stazione** torna a questi ultimi. Cambiando il nominativo (es. EA8/IC8XYZ) le zone si ricalcolano. Il nome del file che verrà creato si legge sotto il locatore. **Apri il contest** crea il log; con **Annulla** resta aperto quello di prima. Subito dopo si apre **Controlla i messaggi** (capitolo 6).

**File › Apri log…** apre un log `.yalog` esistente: contest, nominativo, locatore e categoria tornano quelli con cui è stato fatto, perché sono scritti nel log.

Quando apri un contest:

- se il modo attuale non è tra quelli del contest si passa al primo modo del contest;
- se la banda non è del contest si va su una banda del contest;
- i campi dello scambio e le colonne del log seguono il regolamento;
- dati dell'intestazione e categoria tornano quelli salvati per quel contest.

### Il file del log

Il log `.yalog` è un file di testo in sola aggiunta: ogni inserimento, modifica, cancellazione e QTC è una riga scritta subito su disco. Si chiama `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, per esempio `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (la «/» diventa «-»): due log dello stesso contest, uno da casa e uno in portatile, si distinguono dal nome. Se correggi nominativo o locatore a log aperto, cambia anche il nome del file (non in multi-operatore). Nella prima riga ci sono i dati di base del log. I log fatti con le versioni precedenti tengono il loro nome e prendono i dati la prima volta che li apri. Se il PC si spegne si perde al massimo il QSO in corso; una riga rimasta a metà dopo un crash si salta alla rilettura. **File › Apri cartella dei log** apre la cartella.

**Lo stesso log aperto due volte.** Se il log è già aperto in un'altra copia di YA-CONTEST, su questo PC o su un altro in rete, qui si apre in **sola lettura**, con una striscia rossa in alto: puoi guardarlo ed esportarlo, ma non registrare, correggere o cancellare. Così i progressivi non si ripetono. Per scrivere da qui chiudi l'altra copia e premi **Rileggi il log** nella striscia. Anche le impostazioni cambiate da una copia in sola lettura non si salvano. Con due copie aperte su log diversi ognuna salva solo quello che hai cambiato lì.

**Log fatto con una versione più nuova.** Dalla 1.0 ogni log porta scritto con quale versione di YA-CONTEST è stato fatto. Se apri un log di una versione più nuova, per esempio su un secondo PC non aggiornato, il programma ne fa prima una copia accanto al log, `…_versione-1-2-0.copia-data-ora.yalog`, poi lo dice in una striscia gialla in alto col percorso della copia. Puoi lavorare subito: i dati che questa versione non conosce non si vedono, ma correggendo un QSO o un QTC restano nel log. La copia è una sola per ogni log e versione. Se la copia non riesce la striscia dice perché, e il log si apre lo stesso. L'avviso compare solo quando il formato del log è cambiato davvero, non a ogni versione; si toglie da **Impostazioni › Rete › Backup**, casella **Log di una versione più nuova**, ma la copia si fa comunque.

### Dati e categoria di questo contest

**Impostazioni › Dati e categoria di questo contest…** contiene l'intestazione del Cabrillo, dell'EDI e del punteggio online. In cima, **Stazione in questo contest**: nominativo e locatore usati solo in questo contest (di serie quelli generali di **Impostazioni › Stazione**; per esempio un nominativo speciale o un locatore in portatile). Nella striscia della radio, prima della frequenza, compaiono nominativo e locatore del contest aperto. Sono gli stessi dati della maschera che si apre prima di un contest nuovo, e **appartengono al log aperto**: cambiarli non tocca gli altri log. Quelli uguali a quelli generali seguono **Impostazioni › Stazione** se la cambi.

Se i watt superano il limite della categoria scelta la finestra lo dice: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» È solo un avviso. Se cambi potenza, zona o provincia quando ci sono già QSO, un altro avviso dice quanti hanno ancora lo scambio di prima: il log non cambia da solo.

| Casella | Cosa fa |
|---|---|
| Nome, Email, Club | intestazione del log |
| Operatori (multi-op) | nominativi degli operatori |
| Operatore | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza | NON-ASSISTED, ASSISTED (se usi cluster, RBN o skimmer) |
| Banda | ALL o una banda sola (anche VHF/UHF/SHF, es. 20M, 2M, 432) |
| Potenza | HIGH, LOW, QRP (i limiti sono nel regolamento) |
| Modo | MIXED, CW, SSB, RTTY, DIGI, FM; nei contest di un solo modo vale comunque quello del contest |
| Trasmettitori | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (solo se il regolamento le prevede) |
| Progressivo | si legge soltanto: unico, o da 001 su ogni banda, secondo il contest e la categoria |
| Controllo della categoria | **Prima dell'invio controlla i QSO fuori dalla categoria**: di serie acceso, vale per tutti i contest. Acceso, il punteggio dichiarato nel Cabrillo è quello della tua categoria; spento, quello di tutto il log (capitolo 14) |
| Promemoria d'invio | **All'avvio ricordami i log ancora da mandare**: di serie acceso, vale per tutti i contest (capitolo 14) |
| Contest a tappe | **All'avvio apri un log nuovo se ne comincia un'altra**: di serie acceso, vale per tutti i contest a tappe o a serate |

La categoria serve anche al multi-operatore per scegliere le regole di trasmissione (capitolo 12). Con l'overlay **CLASSIC** (CQ WW e CQ WPX) il programma calcola da solo anche il punteggio Classic, accanto a quello normale (capitolo 5, *Ore di attività e pause*); senza la parola CLASSIC nella categoria non lo calcola. Il Cabrillo porta la categoria che hai scelto. Nell'IOTA la parola DXPEDITION già salvata resta.

**Log di stazione.** **File › Log di stazione** apre il log di tutti i giorni, fuori dai contest: un solo file, `STATION_log.yalog`, che non finisce mai. Non ha punteggio, moltiplicatori né doppi. Si inseriscono nominativo, rapporti, nome, QTH e note; sotto i campi si legge «Mai collegato» o quante volte e quando hai già lavorato quella stazione.

**File › Copia questo contest nel log di stazione** aggiunge i QSO del contest aperto, saltando quelli che ci sono già.

**Log di prova.** **File › Log di prova** apre un log per imparare: `PROVA_log.yalog`, riconoscibile da una striscia viola fissa in alto, «LOG DI PROVA». I QSO si scrivono come in gara, con rapporto e progressivo, punti, doppi e un moltiplicatore per paese e banda. Finché è aperto:

- il programma **non trasmette mai**: CW, voce, RTTY, TUNE e PTT sono fermi. Premendo un tasto F leggi in basso che cosa sarebbe partito, per esempio «PROVA, non trasmesso: TEST IC8TEM»;
- **non manda niente in rete**: cluster, UDP, WSJT-X, punteggio online, Club Log, QRZ, LoTW, QLog e multi-operatore sono spenti, e ripartono da soli quando apri un altro log;
- **non si esporta**, non si copia nel log di stazione e non se ne fa la copia di sicurezza.

La radio si legge e si sintonizza, e i rotori si muovono. **File › Cancella il log di prova…**, o il pulsante nella striscia, chiede conferma, cancella tutti i QSO di prova e torna al log che avevi aperto prima.

> ATTENZIONE: il programma non può fermare quello che comandi dalla radio: il suo microfono, il suo tasto, il suo VOX e gli altri programmi collegati trasmettono anche col log di prova aperto.

## 5. Inserire i QSO

### Il campo nominativo e lo scambio

Scrivi il nominativo: tutto va in maiuscolo da solo. Da 3 caratteri compaiono sotto i campi tre righe:

1. paese, continente, zona CQ, distanza in km e azimut;
2. **DOPPIO su questa banda** (grigio), oppure **Nuovo moltiplicatore: …**, oppure **Nuovo · n punti**. Il nominativo si colora come in N1MM: **verde** se vale almeno due moltiplicatori diversi (es. zona CQ e paese), **rosso** se ne vale uno, barrato se è un doppio;
3. con QRZ.com attivo, nome, città, locatore, QSL manager e LoTW (capitolo 13).

I campi dello scambio cambiano secondo il contest e, se il regolamento lo prevede, secondo il nominativo (es. W/VE o DX). Nella riga di inserimento, dopo il nominativo, c'è prima quello che invii: **RST tx** (si può cambiare, per esempio in un QSO misto CW/SSB) e in grassetto il **numero** e gli altri dati inviati quando il contest li prevede; poi quello che ricevi (**RST rx**, numero, locatore, moltiplicatore). Il campo RST si compila da solo con 599 (59 in fonia) e segue il cambio di modo: passando da CW a SSB il 599 diventa 59 e viceversa (un rapporto scritto da te, diverso da 59/599, resta). Il programma propone lo scambio già noto, in quest'ordine: il **log di questo contest** (il QSO più recente con la stazione), la **call history**, e per le zone CQ e ITU **cty.dat**. Se correggi la zona, resta la tua. Di chi si muove (/M, /MM, /AM, /R) la posizione non si ripropone dal log. Nell'IARU HF le stazioni delle associazioni mandano la sigla (DARC, R1…): il campo la accetta al posto della zona ITU, e a DA0HQ e simili non si propone nessuna zona. Un valore proposto dal programma (log, call history, zona, IOTA, locatore) è **in grigio e corsivo** finché non lo confermi con Spazio, Tab o Invio nel campo, o non lo riscrivi: così distingui quello che hai sentito da quello che il programma si aspetta. La registrazione non si ferma; se cambi il nominativo, un valore non confermato si aggiorna o si toglie.

**Spostarsi fra i campi.** Spazio o Tab: campo successivo, passando per tutti: nominativo, RST tx, RST rx, numero, locatore. Maiusc+Tab: campo precedente. Nei due rapporti è già scelta la seconda cifra: con `2` il 59 diventa 52. Se preferisci andare subito al numero, in **Impostazioni › Radio, keyer e audio… › Tasto Invio** accendi **Con Spazio: Salta i rapporti già scritti**; Tab passa sempre per tutti i campi.

**Cambiare il rapporto.** Da qualunque campo **Alt+V** va al rapporto ricevuto e **Alt+Maiusc+V** a quello inviato, con la seconda cifra già scelta; Invio, Spazio o Tab ti riportano dov'eri. In fondo al rapporto puoi scrivere **s** (scatter), **a** (aurora) o **m** (multipath): `59s`.

**Cambiare stazione.** Se scegli un'altra stazione (uno spot, un nominativo nel testo ricevuto, nel check partial) la riga si pulisce e comincia da capo; se stai solo correggendo il nominativo lo scambio già scritto resta. Un QSO completo e non ancora registrato non si perde con un clic: la prima volta compare «⚠ QSO con … completo ma non registrato», e solo ripetendo lo stesso comando entro 5 secondi si va via.

**Numeri abbreviati.** Con **Numeri abbreviati** acceso (di serie, capitolo 15) nel progressivo puoi scrivere N = 9, T o O = 0, A = 1: «1TN» diventa 109 mentre scrivi. Il log registra le cifre.

### Scrittura libera: tutto il QSO in una riga

Se preferisci scrivere tutto in una riga, come in TACLog, accendi **Scrittura libera** in **Impostazioni › Radio, keyer e audio… › Tasto Invio** (di serie è spenta). Nel campo del nominativo scrivi i pezzi in qualsiasi ordine, separati da uno spazio: `IK1ABC JN45OM 59R 014`. Sotto si legge dove va ciascuno: in arancione quelli dubbi, in rosso quelli non capiti.

- **Spazio** separa i pezzi; **Tab** li mette nei campi e ci passa; **Invio** mette ogni pezzo nel suo campo e il QSO prosegue come sempre.
- Un pezzo non capito resta nella riga e il QSO non si registra, nemmeno con Ctrl+Invio. Per correggere, riscrivi il pezzo.
- Se un pezzo è dubbio, per registrare serve un secondo Invio.

| Scrivi | Vuol dire |
|---|---|
| `59R` | rapporto ricevuto 59 |
| `59SR`, `59AR`, `59MR` | rapporto ricevuto, via scatter, aurora o multipath |
| `59SS`, `59AS`, `59MS` | rapporto inviato, via scatter, aurora o multipath |
| `59S` | rapporto ricevuto, via scatter; sotto i 5 GHz è dubbio, perché può voler dire «inviato» |
| `45` | il numero; se è il rapporto scrivi `45R` |

### Invio: ESM o stile CT/QARTest

Si sceglie in **Impostazioni › Radio, keyer e audio… › Tasto Invio**. Di serie è ESM.

Per accenderlo e spegnerlo mentre operi c'è il pulsante **ESM** accanto a RUN: verde = acceso. Con ESM acceso hanno un bordo i pulsanti F che partiranno col prossimo Invio. Funziona in CW, RTTY e fonia.

**Da RUN a S&P da solo** (solo HF; si spegne con **Run/S&P automatico**, capitolo 15). F1 mette in RUN e ricorda la frequenza del CQ, una per banda. Se giri il VFO di più di 300 Hz in CW e RTTY, o di 1 kHz in fonia, si passa in S&P; lo split non conta. **Ctrl+Q**, o un clic sul segno **CQ** nella band map, torna alla frequenza e al modo del CQ, in RUN. Se cambi tu, col pulsante o con Alt+U, decidi tu finché non premi di nuovo F1. Se la frequenza cambia, il CQ automatico si ferma.

**ESM (come N1MM)**, in RUN:

| Situazione | Invio fa |
|---|---|
| campo nominativo vuoto | F1 (CQ) |
| nominativo doppio | come gli altri: spesso chi richiama non ti ha nel suo log. Con **Lavora i doppi in RUN** spento (capitolo 15): il tasto con «QSO B4» (di serie F7) |
| scambio incompleto | F5 + F2 (suo nominativo e scambio) e fuoco sul campo successivo |
| hai già risposto a quel nominativo e il cursore è sullo scambio, ancora vuoto | F8 (AGN): chiede di ripetere |
| come sopra, ma in un contest col locatore manca solo il locatore, o solo il numero | «LOC?», oppure il tasto che ha «NR?» nel testo o nell'etichetta (di serie F9): chiede solo quello che manca |
| scambio completo | F3 (TU) e registra il QSO |
| scambio completo, ma hai corretto il nominativo dopo la risposta | F5 + F3 (nominativo giusto e TU) e registra il QSO |
| hai scritto un'altra stazione sopra quella di prima | F5 + F2 alla stazione nuova; lo scambio della prima si cancella |

In S&P:

| Situazione | Invio fa |
|---|---|
| campo nominativo vuoto | niente |
| cursore sul nominativo | F4 (mio nominativo), ogni volta che premi; il cursore resta lì |
| cursore nello scambio, ancora incompleto | F4 (mio nominativo) |
| cursore nello scambio, completo (anche solo proposto) | F2 (scambio) e registra |
| Ctrl+Invio con lo scambio completo | F2 (scambio) e registra, da qualunque campo |

Quando la stazione ti risponde vai nello scambio con Spazio o Tab. Dopo una risposta si va avanti quindi solo se lo decidi tu, e uno scambio proposto dal programma non registra niente da solo.

**VFO girato in S&P** (solo HF). Se ti sposti da una stazione scritta ma non ancora chiamata, il nominativo si toglie dal campo, così non registri una stazione sulla frequenza di un'altra. Resta nella band map, dov'era, con un segno tenue «non chiamata». Se hai già scritto lo scambio non si tocca niente. Si spegne con **Cambio di stazione in S&P** (capitolo 15).

**Quando il QSO va nel log.** Il QSO si registra quando il messaggio che lo chiude parte davvero. Se non parte (radio o porta scollegata, PTT non pronto, trasmissione non permessa, Esc prima che cominci) i campi restano pieni e si legge «⚠ … non registrato, il messaggio non è partito»: premi di nuovo Invio, o **Ctrl+Invio** per registrare comunque. Con Esc a messaggio già in aria il QSO è nel log, e il programma lo dice. Se non c'è niente da trasmettere si registra subito.

In fonia F5 + F2 sono due messaggi vocali uno dopo l'altro, col PTT chiuso.

**LOC? e NR?** In fonia, se il messaggio non ha un file WAV o nessun tasto si chiama «NR?», non si trasmette niente e un avviso ti dice di chiederlo a voce: «Manca il numero: chiedilo a voce». Perché lo chieda il programma, scegli un file WAV e scrivi `NR?` nella sua etichetta. In CW e RTTY parte AGN se il messaggio «LOC?» è vuoto o se nessun tasto ha «NR?». Per avere sempre AGN spegni **Manca un pezzo** (capitolo 15).

**Stile CT/QARTest**: Invio registra il QSO quando lo scambio è completo; Ins = suo nominativo e scambio; + (anche quello del tastierino) = F3 (TU) e registra. Se manca un campo: «⚠ manca …: QSO non registrato».

Il tasto **Ins** manda «suo nominativo + scambio» anche in modo ESM.

**«NR?» dopo aver registrato.** Con il campo del nominativo vuoto, F2, Ins e gli altri messaggi col progressivo ripetono lo scambio dell'ultimo QSO che hai registrato, col suo numero (F1 e F3 no). In fonia la barra in basso ti mostra il numero da ripetere a voce: «Ripeto 123 a …».

### Nominativi in attesa (Alt+A)

Sei in RUN e ti chiamano in due: scrivi il primo nominativo e premi **Alt+A** (o **Modifica › Metti in attesa il nominativo scritto**). Il nominativo va nella riga «In attesa», il campo si libera e lavori l'altro. Registrato il QSO, il primo in attesa va **da solo nel campo**: non si trasmette niente, rispondi tu con Invio. Vale in CW, SSB e RTTY; in CW e RTTY si può anche fare **Ctrl + clic** sul nominativo nel testo ricevuto.

- **Clic** su un nominativo in attesa: nel campo subito; **tasto destro**: via. I colori sono quelli della band map.
- Le stazioni già collegate entrano con un avviso; con **Lavora i doppi in RUN** spento (capitolo 15) non entrano.
- Se hai già scritto lo scambio di quella stazione, il nominativo resta nel campo.
- La riga si vuota se cambi modo, se ti sposti di oltre 1 kHz o se passi in S&P.

**Un messaggio solo.** In RTTY, con qualcuno in attesa, l'Invio che chiude il QSO manda al posto di F3 un messaggio unico che chiama anche il prossimo: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. In CW succede solo se accendi **Nominativi in attesa in CW** (capitolo 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. In fonia mai.

**QSO a metà in VHF.** Da 50 MHz in su, se hai già risposto a una stazione o copiato qualcosa e il segnale sparisce, **Alt+A** la mette fra i QSO **Da finire**, sotto i campi. In S&P ci va sempre. Il numero torna libero: se la stazione richiama ne avrà uno nuovo.

- **Clic** su un nominativo: frequenza, modo e quello che avevi copiato tornano al loro posto, anche i pezzi che il programma non aveva capito.
- **Tasto destro**: **Gira l'antenna a …°**, nella direzione di allora, oppure **Togli dall'elenco**. L'antenna gira solo da qui.
- Se ne vedono sei; gli altri sono in **altri … ▾**.
- L'elenco resta anche se chiudi il programma. La stazione ne esce quando registri il QSO su quella banda, anche col nominativo corretto; se annulli quella registrazione torna nell'elenco, finché il log resta aperto. In gruppo nell'IAC ognuno vede le sue.

### Controlli prima di registrare

Prima di registrare il programma controlla i campi:

| Campo | Controllo |
|---|---|
| Locatore | 6 caratteri (o 8; 4 dove il regolamento lo ammette), valido |
| Quadrato di 4 caratteri | se il contest vuole il quadrato, valido (es. JN61); se vuole 6 caratteri il QSO si registra solo con Ctrl+Invio e vale 0 punti finché non lo completi. A 50 MHz, per chi è fuori dalla Regione 1, bastano 4 |
| Progressivo | solo cifre, al massimo 5 |
| Zona CQ | 1–40 |
| Zona ITU | 1–90 (nell'IARU HF anche la sigla di un'associazione) |
| Campo con elenco | il valore è nell'elenco ammesso (province, stati, sezioni…) |

Nei contest UBA (UBA DX, PSK63, Spring, ON Contest) una **sezione UBA che non è nell'elenco** non blocca: il QSO si registra com'è scritto e sotto i campi compare «⚠ sezione … non in elenco — accettata come scritta»; il QSO finisce anche tra i QSO da rivedere (File › Verifica del regolamento). «XXX» (non soci) è in elenco: nessun avviso, ma nell'UBA DX non vale come moltiplicatore. I nominativi speciali belgi (OR, OS, OQ, OP0…) contano come prefisso a parte, calcolato come nel WPX (OR50UBA → OR50, OS0S → OS0).

Lo stesso vale per stati, province e sezioni nei contest ARRL (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day e nei QSO party: una sigla fuori elenco si registra com'è scritta, con l'avviso, ma **non dà il moltiplicatore** finché non la correggi. Le sigle che indicano lo stesso posto contano come una sola: PQ e QC, PEI e PE, NWT e NT, e quasi ovunque NL e NF.

Se un campo non va, il QSO non si registra: il messaggio dice cosa non va e il fuoco va sul campo. **Ctrl+Invio** registra comunque.

Se lo **scambio è incompleto**, con Ctrl+Invio si apre la finestra «QSO incompleto»: dice che cosa manca e che così il QSO vale 0 punti. **Salvalo lo stesso (S)** lo mette nel log con «(da completare)», **Non salvarlo (N)** lo lascia perdere, Esc torna ai campi. In **Impostazioni › Radio, keyer e audio… › QSO incompleto** puoi scegliere **Salva e consuma il numero**: si salva subito, senza domande. In nessuno dei due casi si trasmette. Un QSO da completare non rende doppio quello buono fatto dopo; completandolo riprende i punti.

**Nominativo dubbio.** Se il nominativo non è nei database e ce n'è uno simile, appena smetti di scrivere (o esci dal campo) compare sotto i campi «… non è nel database; forse …». È solo un avviso: non ferma Invio.

**Paese sconosciuto e portatili.** Sotto i campi può comparire anche «paese sconosciuto: controlla il nominativo», quando cty.dat non lo riconosce, e «già collegato come IK1ABC alle 12:34», quando la stazione è già nel log con o senza /P, /QRP, /M o /A. Si spengono nel **Tasto Invio** (capitolo 15).

Poi ci sono gli **avvisi morbidi**, che chiedono un secondo Invio:

- locatore diverso da quello noto per quel nominativo (fuori dai contest VHF; in VHF vedi sotto);
- progressivo molto più alto di quelli ricevuti nelle ultime due ore (servono almeno 10 QSO);
- frequenza fuori da ogni banda («… kHz è fuori da ogni banda: nel log andrebbe nei …»).
- rapporto impossibile (es. 95);
- nominativo rimasto a metà (es. «IK8?»);

- IOTA: riferimento che non esiste nell'elenco, di un altro paese DXCC rispetto al nominativo, o diverso da quello che risulta per quel nominativo (dal log, dalla call history, da uno spot del cluster o dal paese).

Al primo Invio compare l'avviso (in giallo, con «Invio di nuovo per registrare»); al secondo Invio il QSO si registra.

**Contest VHF: locatore da confermare.** Nei contest con scambio di locatore (da 50 MHz in su), se il locatore ricevuto non torna con quello del QSO precedente con la stessa stazione in questo log, della call history o delle banche dati (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), prima di registrare compare una piccola domanda, per esempio «JN61FW atteso (call history): registro JN61FX?». **Invio** = Sì, il QSO si registra con il locatore scritto; **Esc** = No, si torna sul campo del locatore per correggerlo. Se la stazione è nota in più quadrati e il locatore scritto è uno di questi, non chiede nulla. Le distanze insolite non si segnalano durante il traffico, solo nella verifica del regolamento.

**Locatore e paese.** Se in quel quadrato non si conoscono stazioni di quel paese, sotto i campi compare per esempio «JN41: qui non si conoscono stazioni DL». Non ferma Invio; nei contest via Luna non c'è.

**Locatore mai sentito.** Se registri con il locatore ancora in grigio, quindi proposto dal programma, il QSO resta segnato «(loc. non confermato)». Per confermarlo passa dal campo con Spazio, Tab o Invio prima di registrare; dopo, usa **Locatore confermato** (Ctrl+tasto destro sul QSO) o togli il segno in **Modifica QSO**. Il segno resta nel tuo log: non esce nei file da inviare.

### IOTA: gruppo e moltiplicatore nell'altro modo

Nei contest con il campo IOTA (RSGB IOTA):

- quando il campo ha un riferimento, nella prima riga sotto i campi compare **riferimento · nome del gruppo** (es. «EU-017 · Eolie (Aeolian) Islands»); serve l'elenco IOTA nella cartella `dati` (capitolo 2);
- scritto il nominativo, il campo IOTA vuoto si compila da solo con il riferimento atteso: prima quello del log del contest, poi la call history, poi l'ultimo spot del cluster con il riferimento nel commento, infine il paese DXCC se coincide con un solo gruppo IOTA (es. G = EU-005). Se lo correggi, resta il tuo;
- in giallo gli avvisi: riferimento inesistente, di un altro paese DXCC, diverso da quello atteso;
- nei contest in cui lo stesso moltiplicatore conta per banda **e per modo** (IOTA: CW e SSB), se il riferimento è lavorato in un modo e non nell'altro compare per esempio «IOTA EU-005 lavorata in CW su 20 m, manca in SSB»: è il momento di chiedere un QSY in fonia, o di ricordarsene quando la stazione passa in SSB.

### Comandi nel campo nominativo

Scrivi e premi Invio:

| Scrivi | Succede |
|---|---|
| una frequenza in kHz (es. `14025.3`) | QSY su quella frequenza |
| una frequenza sotto 1000 (es. `025.3`) | QSY nella stessa banda: si tengono i MHz attuali |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | cambio di modo |

### Doppi, moltiplicatori e punteggio

Il punteggio si ricalcola da solo a ogni QSO, modifica o cancellazione. I doppi restano nel log con «(dupe)» e valgono zero.

**Stazioni /MM nel CQ WW (CW, SSB e RTTY).** Le marittime mobili non hanno paese: valgono solo come moltiplicatore di zona, mai come paese, senza avvisi. La zona è quella che ricevi (non si propone quella del nominativo di casa e non si confronta con cty.dat); i punti si contano dal continente di quella zona (I2XYZ/MM in zona 15 vale 1 punto per un italiano, non zero come lo stesso paese). Le zone a cavallo di due continenti (20, 28, 40) e una /MM senza zona valgono come altro continente. Nel WPX /MM non cambia il prefisso. Il progressivo inviato è il più alto già inviato + 1, quindi dopo una cancellazione non si ripete. Unico o da 001 su ogni banda lo decide il regolamento del contest (IARU R1 VHF/UHF/µW e quasi tutti i contest VHF a km: per banda; Field Day di Ferragosto: unico). In alcuni contest dipende dalla **categoria**: nel CQ WPX multi-two e multi-multi, nell'ARI DX e nel Russian DX multi-multi, nell'OK-OM DX multi-two e nel Trans-Tasman multi-multi riparte da 001 su ogni banda, nelle altre categorie è unico. La scelta si legge in **Impostazioni › Dati e categoria di questo contest**, riga «Progressivo».

### Correggere il log

| Azione | Come |
|---|---|
| Modificare un QSO | doppio clic sulla riga, o **Modifica › Modifica QSO selezionato (o l'ultimo)** |
| Cancellare un QSO | Canc sulla riga, o **Modifica › Cancella QSO selezionato**; il programma chiede conferma |
| Annullare l'ultima modifica | **Ctrl+Maiusc+Z**, o **Modifica › Annulla ultima modifica al log** |
| Cancellare la riga di inserimento | **Alt+W** |
| Dare a un nominativo il paese giusto | Ctrl+tasto destro sul QSO nel log, **… è di…** |

**Prima di cancellare** una finestra dice quale QSO è e che cosa perdi (moltiplicatori e punti): **Cancella (C)**, **Non contare, X-QSO (N)**, **Annulla (A)**. Invio ed Esc annullano. La domanda si spegne in **Modifica › Chiedi prima di cancellare**.

La finestra **Modifica QSO**:

| Casella | Cosa fa |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) | orario del QSO |
| Frequenza | in kHz (14025.0) o in MHz (14.025); la banda si ricalcola dalla frequenza |
| Modo | modo del QSO; passando da CW a SSB i rapporti di serie 599 diventano 59, e viceversa, anche nello scambio inviato |
| Nominativo | |
| Ricevuto: RST, Ricevuto: Locatore, … | una casella per ogni voce dello scambio del contest (come i campi separati dell'ADIF: RST_RCVD, SRX, GRIDSQUARE…); se il QSO ha valori in più compare **Ricevuto: altro** |
| RST inviato | se lo cambi e non tocchi lo scambio inviato, anche lo scambio si aggiorna (RST_SENT nell'ADIF) |
| Progressivo inviato | se cambi il numero e non tocchi lo scambio inviato, anche lo scambio si aggiorna |
| Scambio inviato | come compare nel Cabrillo (es. 599 015) |
| Trasmettitore | solo nelle categorie con due segnali: chi ha fatto il QSO, TX1 o TX2 (run o mult); è l'ultima colonna del Cabrillo |
| Registrato col CAT perso | solo in quei QSO: togli il segno dopo aver controllato banda e frequenza |
| Locatore non confermato | solo in quei QSO: togli il segno se l'hai sentito davvero; cambiando il locatore si toglie da solo |

Si modifica una copia: il QSO nel log cambia solo con OK. Se l'ora, la frequenza o il progressivo non sono validi la finestra resta aperta e dice cosa non va; un dato impossibile (zona 82, provincia che non esiste) si può tenere con **Salva lo stesso**. L'annulla vale per inserimenti, modifiche e cancellazioni fatti da quando il log è aperto; una serie di QTC salvata insieme si toglie in un colpo solo, e così un'importazione. In multi-operatore annulla solo quello che hai fatto su questo PC, e arriva anche alle altre postazioni. **Non contare (X-QSO):** la casella nella finestra di modifica (tasto destro sulla riga), o la voce del menu Modifica, tiene il QSO nel log con 0 punti e senza moltiplicatori; la riga mostra «(non conta)» e nel Cabrillo esce come `X-QSO:`, così il corrispondente non risulta «non nel log». La stazione si può rilavorare. Anche le righe `X-QSO:` di un Cabrillo importato non contano. Nei file EDI esce come riga `ERROR`: 0 punti, restano l'ora e il numero che hai mandato.

**Questo nominativo è di…** Se cty.dat dà a una stazione il paese sbagliato (una spedizione, un nominativo speciale), tasto destro sullo spot e **… è di…**, oppure Ctrl+tasto destro sul QSO nel log: cerca il paese e, se servono, scrivi zona CQ e ITU. Vale anche con /P, /M e /QRP, per tutti i contest; punti e moltiplicatori si ricalcolano subito. Con **Togli l'eccezione** torna come in cty.dat.

### Ore di attività e pause (Ctrl+O)

Molti regolamenti limitano le ore di attività del singolo operatore: CQ WPX 36 ore su 48, WAE 36 su 48, ARRL 10 m 36 su 48, Sweepstakes 24 su 30 (tutte le stazioni), ARRL RTTY Roundup 24 su 30 con al massimo due pause, NAQP 10 su 12, IOTA 12 su 24 nella categoria 12 ore, CQ WW e WPX «Classic» 24 su 48, VHF «6 ore» in al massimo due periodi. CQ WW, ARRL DX e IARU HF non hanno limiti. **Visualizza › Ore di attività e pause** (Ctrl+O) mostra, per la categoria scelta in *Dati e categoria di questo contest*:

- le regole: ore massime, pausa minima, numero massimo di pause o di periodi, regola dei 10 minuti e cambi di banda per ora nei multi, con la fonte del regolamento (i limiti non ancora confermati sono segnati come provvisori);
- in grande le ore usate, quelle che restano (verde, arancio sotto i 30 minuti, rosso quando sono finite), la pausa in corso e quanta pausa devi ancora fare per arrivare alla fine;
- la linea del tempo del contest: attività in blu, pause valide in verde, buchi troppo corti (che contano come attività) in arancio, pause dichiarate sopra la barra, «adesso» in rosso;
- l'elenco dei tratti senza QSO, con quelli che valgono come pausa e quelli che no;
- i consigli: a che ora finiscono le ore se operi senza fermarti, quante pause restano, le ore del giorno con meno QSO finora (le migliori per fermarsi).

**Come si contano.** Come fanno i log checker, ogni minuto con almeno un QSO (o un QTC nel WAE) è attività; una serie di minuti senza QSO è una pausa valida solo se arriva alla durata minima, altrimenti conta come attività. Fra due QSO lascia quindi un minuto in più del minimo: per una pausa di 60 minuti, da un QSO alle 12:00 il successivo alle 13:01 o dopo (12:00 → 13:00 lascia solo 59 minuti liberi). Il tempo prima del primo QSO e dopo l'ultimo è pausa; nello Stew Perry anche quei minuti contano come attività se il buco è più corto di 30 minuti. Nell'ARRL RTTY Roundup valgono solo le due pause più lunghe. Se superi il limite, il programma dice da che ora e quanti QSO rischiano di non contare (molti regolamenti contano solo le prime ore). È solo un avviso, tranne che nelle categorie VHF a 6 ore (qui sotto): puoi continuare a registrare e i QSO in più restano nel log e nel punteggio (anche nello Sweepstakes, 24 ore su 30): decide il log checker.

**Categorie VHF a 6 ore** (Trofeo ARI 59 e 60, Marconi 59, IARU 6H e simili). Il conto parte dal primo QSO e non si sceglie: vale la prima pausa abbastanza lunga, misurata da un QSO all'altro. Qui i QSO fatti dopo le 6 ore restano nel log ma valgono 0 punti. Nel Marconi le 6 ore sono di seguito, pause comprese. Dove le ore si contano banda per banda (Trofeo ARI, Marconi, IARU 6H), anche la finestra e gli avvisi contano ogni banda per conto suo: la finestra mostra la banda in uso, o quella dell'ultimo QSO, e scrive quale. Nella verifica del regolamento la banda è davanti alla riga, es. «2 m: …».

**Punteggio Classic.** Se nella categoria c'è l'overlay CLASSIC (CQ WW, CQ WPX), sotto il punteggio compare «Classic (prime 24 h di attività)» con il punteggio delle sole prime 24 ore di attività, contate come sopra con pause di almeno 60 minuti: il regolamento dice che, se il log ne ha di più, contano solo le prime 24. Se le hai superate, la riga dice da che ora i QSO non contano per il Classic; il punteggio normale resta quello di tutto il log. La stessa riga è nel riepilogo e nella verifica del regolamento.

**FT4 Field Day, categorie 12 ore.** In «Tempo» scegli 12-HOURS: il programma conta da solo le 12 ore d'orologio UTC con più punti, anche non di seguito; accanto al punteggio leggi per esempio «(12/20 h)».

**Pause dichiarate.** «Inizio pausa» e «Fine pausa» segnano la pausa che stai facendo; «Aggiungi pausa…» ne scrive una a mano (`gg/mm hh:mm - gg/mm hh:mm`, anche solo `hh:mm - hh:mm`, con una nota dopo il punto e virgola). Il programma dice se è valida, se è troppo corta o se dentro c'è un QSO. Contano sempre i minuti senza QSO del log: dichiarare la pausa serve a seguirla. L'inizio del contest si ricava dal regolamento e dal primo QSO; con «Cambia inizio…» lo scegli tu. Nei contest a tornate o a serate l'inizio scritto a mano vale solo per la sua tornata, quella di quel giorno con l'ora più vicina: le altre bande e le altre serate tengono il loro orario. **QSO di prova.** All'ora d'inizio, se nel log ci sono pochi QSO (al massimo 30) fatti nelle tre ore prima, il programma chiede se archiviarli e ripartire da 001; una copia completa del log resta nella cartella dei log, in un file `.prova-….yalog`. La finestra non prende il fuoco, quindi puoi continuare a scrivere. Se il regolamento non indica l'ora, la domanda compare solo dopo averla scelta con «Cambia inizio…».

**Pausa in corso.** Nei contest con un limite di ore, dopo 10 minuti senza QSO accanto all'orologio compare per esempio «Pausa 0:42, valida alle 04:01»; quando vale diventa «già valida». Se riprendi negli ultimi 20 minuti prima che valga, e quella pausa ti serve, il programma avvisa e il comando non parte: ripetilo per riprendere, Esc per restare in pausa. Se stai già chiamando non chiede niente.

**Tempi sulla banda.** Se la tua categoria ha la regola dei 10 minuti o un massimo di cambi all'ora, accanto all'orologio leggi «20 m: libero alle 14:13» e «cambi 9/10»: vale anche per i singoli operatori (per esempio nell'EUHFC, dove conta pure il cambio di modo). In arancio sei al limite, in rosso un QSO adesso è fuori regola; se ti sposti troppo presto un avviso dice perché. Con un PC solo la trasmissione non si blocca; con più postazioni in rete sì, tranne il microfono (capitolo 12, **TX VIETATO**).

I due conti e i loro avvisi si spengono nella finestra delle ore di attività (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Il regolamento permette al massimo 10 minuti dal primo QSO in 160, poi 10 di pausa; un QSO su un'altra banda chiude la sessione. Accanto all'orologio c'è il conto alla rovescia («160 m: fino alle 18:42» o «160 m: pausa fino alle 18:53»), con un avviso 2 minuti prima della fine. Un QSO durante la pausa si può registrare, ma il programma avvisa; lo dice anche se passi sui 160 m prima che la pausa sia finita. Il numero MDXC ricevuto si scrive nel terzo campo: vale 10 punti (20 per IQ e IY).

Quando restano 30 e 10 minuti di attività, e quando finiscono, compare un avviso nella barra in basso (si spegne nella stessa finestra).

**PC sveglio.** Durante la gara, con il log aperto, il PC non va in sospensione e lo schermo resta acceso; a gara finita, o chiuso il programma, torna tutto come prima. Di serie è acceso e si spegne in questa finestra. Su Linux serve `systemd-inhibit`, su Mac `caffeinate`, di solito già presenti; su Linux e Mac non è ancora stato provato.

**Orologio.** All'avvio e poi ogni ora il programma chiede l'ora a un server NTP (pool.ntp.org, poi time.google.com) e avvisa se l'orologio del PC sbaglia di più di 2 secondi, dicendo di quanto: sincronizza l'ora nel sistema operativo, meglio prima del contest, perché gli orari dei QSO vengono dal PC. L'ora del PC non viene cambiata. Il controllo si spegne, o si rifà subito, nella finestra delle ore di attività; se la rete non c'è o la porta UDP 123 è chiusa il programma lo dice una volta: confronta l'ora a mano.

### Verifica del regolamento e QSO da rivedere

**File › Verifica del regolamento** controlla il log prima dell'invio: categoria, potenza inviata nello scambio oltre il massimo della categoria (ARRL DX da fuori W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)»), QSO non ammessi o fuori segmento, ore di attività e pause, punteggio Classic se dichiarato, regola dei 10 minuti e cambi di banda (contati per trasmettitore, e anche per modo dove il regolamento lo dice), progressivi che non crescono, dove e quando mandare il log. Sotto c'è l'elenco dei **QSO da rivedere**, uno per riga con il motivo:

- nominativo che non è in MASTER.SCP (per /P, /MM e simili vale anche il nominativo di casa): «unico, non in MASTER.SCP» se lo hai lavorato una volta sola, altrimenti quante volte;
- senza MASTER.SCP caricato, tutti i nominativi unici;
- zona CQ o ITU diversa da quella attesa: dalla call history, o da cty.dat nei paesi con una zona sola (per USA, Canada, Russia asiatica, Australia, Brasile e gli altri paesi con più zone solo dalla call history). Le /MM del CQ WW non si confrontano.
- contest VHF (non quelli via Luna): distanza oltre il massimo plausibile per la banda e il modo, «spesso un locatore copiato male». Massimi in fonia e CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 e 9 cm 1000, 6 e 3 cm 900, 24 GHz 600, onde millimetriche 400–200; con FT8/FT4 e meteor scatter (MSK144, JT6M, FSK441) un po' di più (2 m: 2500 e 2400 km). I 6 m (Es, F2) non si controllano.
- ARRL 160 m: sezione ARRL/RAC che non torna con l'area del nominativo (es. W1ABC che passa STX; KH6 = PAC, KL7 = AK, KP4 = PR o VI, VE3 = ONE/ONN/ONS/GH). Durante il QSO lo stesso avviso compare sotto i campi («— accettata come scritta») e il QSO si registra com'è: negli USA si può operare fuori dalla propria area, il portatile «W1ABC/5» vale per l'area 5.
- valore accettato fuori dall'elenco (es. «sezione QQQ non in elenco», o un powiat dello SP DX RTTY che non è nell'elenco ufficiale);
- QSO registrato col CAT perso: «controlla banda e frequenza»;
- QSO fatto in multi-operatore mentre la regola vietava di trasmettere: «controlla i cambi di banda» (capitolo 12);
- modo che il contest non prevede: 0 punti;
- banda, o modo su quella banda, che il regolamento non ammette;
- QSO da completare, con quello che manca, e QSO fatti dopo la fine della gara;
- locatore non confermato, e locatore che non torna col paese;
- rapporto impossibile e nominativo incompleto;
- paese sconosciuto, e stessa stazione collegata con e senza /P, /QRP, /M o /A;
- zona, provincia, sezione, isola o locatore diversi da quelli che la stessa stazione ha mandato negli altri QSO: «Zona 04, negli altri QSO 05»;
- nominativo lavorato una volta sola e quasi uguale a uno collegato più volte: «simile a K5ZD, collegato 3 volte».

**ARRL 10 m, scambio misto.** W/VE e XE (anche KH6 e KL7) mandano stato o provincia, i DX un progressivo. Se un DX manda una sigla o un W/VE/XE manda un numero, il QSO si registra come scritto, con un avviso sotto i campi («… — accettato come scritto») che non blocca; la verifica del regolamento dice quanti sono. Il QSO vale i suoi punti; un numero al posto dello stato non dà il moltiplicatore, mentre per un DX il moltiplicatore viene comunque dal nominativo.

**QTC del WAE.** La verifica e i controlli del Cabrillo dicono anche se un QTC che hai mandato è diverso dal QSO com'è adesso nel log («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»»), o se quel QSO non c'è più. Nel file resta il QTC com'è stato mandato davvero.

**Doppio clic** su una riga apre **Modifica QSO**; dopo OK l'elenco si aggiorna. I nominativi giusti restano come sono: l'elenco serve a ricontrollarli, non toglie nulla.

Nel WAE segue l'elenco dei **QTC da rivedere**, una riga per serie: ora fuori dal periodo del contest; nominativo di una riga ricevuta che non è in MASTER.SCP (se caricato); serie incompleta (meno righe di quelle dichiarate in «n/m») o riga senza ora, nominativo o numero; numerazione delle proprie serie saltata, ripetuta o all'indietro, e serie della stessa stazione ricevuta due volte; più di 10 QTC con la stessa stazione; QSO riportato alla stazione stessa; QTC nella direzione non ammessa (EU-EU, o DX-DX in CW/SSB).

## 6. Macro F1–F12

I tasti F1–F12 (o i pulsanti a destra della riga di inserimento) mandano la macro del modo attuale: CW, RTTY (anche PSK e gli altri modi digitali) o il messaggio vocale in SSB, FM e AM. Sul pulsante compare l'etichetta della macro.

**Tasto destro su un pulsante**: si apre una finestrella con il messaggio di quel tasto, nel modo e nella serie in uso; **Tutte le macro…** apre la finestra completa.

**Messaggi diversi in S&P.** Ogni tasto può avere un messaggio suo per S&P, in CW, RTTY e fonia. È facoltativo: se è vuoto, in S&P vale quello di RUN, e di serie sono tutti vuoti. Per scriverlo passa in S&P e premi il tasto destro sul pulsante: **Messaggio di RUN…** apre quello di RUN, **Togli la versione S&P** torna al messaggio comune. I pulsanti con un messaggio S&P sono in *corsivo*. Se F1 in S&P ha un messaggio senza «CQ» (per esempio `QRL?`) non mette in RUN. I messaggi dei QTC sono una serie sola.

### Macro di serie

| Tasto | CW | RTTY | SSB (etichetta) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call |
| F5 | `!` | `!` | Suo call |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** è un messaggio senza tasto: lo manda ESM quando manca solo il locatore. In CW e RTTY si scrive in **Controlla i messaggi** (qui sotto) o nella finestra dei messaggi, riga **ESM: manca il locatore**; in fonia è un file WAV, che si sceglie lì.

### Controlla i messaggi

Ogni volta che cominci un contest nuovo, dopo i dati di base, si apre **Controlla i messaggi**. C'è una linguetta per ogni modo del contest: a sinistra come è scritto ogni messaggio, a destra come andrà in onda, con un nominativo di esempio. Qui non si trasmette niente.

- I problemi sono segnati con ⚠: CQ vuoto o senza il tuo nominativo, scambio vuoto o mancante, comando fra graffe non riconosciuto, file WAV che non c'è più.
- In CW e RTTY correggi il testo lì; in fonia **▶** fa sentire il file, senza PTT.
- Nei contest col locatore l'ultima riga, **ESM**, è il messaggio «LOC?».
- **Vanno bene, comincia** (anche Invio) salva; **Tutte le macro…** apre la finestra completa; **Chiudi senza cambiare** lascia tutto com'era.

### Variabili

| Variabile | Diventa |
|---|---|
| `*` o `{MYCALL}` | il tuo nominativo |
| `!` o `{CALL}` | il nominativo nel campo |
| `#` o `{NR}` | il progressivo da inviare (3 cifre) |
| `{EXCH}` | lo scambio da inviare secondo il contest; il rapporto è quello della casella **RST tx** |
| `{LOC}` | il tuo locatore |
| `{WIPE}` | non trasmette: cancella la riga di inserimento |
| `{SPOT}` | non trasmette: manda al cluster lo spot del nominativo nel campo sulla frequenza attuale |
| `{LOG}` | registra il QSO dopo il messaggio, in CW, RTTY e fonia. Con lo scambio incompleto non trasmette e avvisa; col campo nominativo vuoto manda solo il messaggio |
| `<` e `>` (solo CW) | velocità +2 o −2 WPM da quel punto; a fine messaggio torna quella scelta con PagSu / PagGiù, anche se l'hai cambiata nel frattempo |
| `{CR}` (solo RTTY) | a capo in quel punto |

In CW 599 diventa sempre 5NN; nel progressivo gli zeri e i nove si tagliano secondo **Numeri tagliati in CW** (capitolo 15). Le zone e gli altri campi restano sempre in cifre: nel CQ WW si manda «5NN 15», anche quando il progressivo del QSO è lo stesso numero della zona. Nell'ARRL DX da fuori W/VE la potenza si manda esattamente come la scrivi in *Potenza (W)* dei dati della stazione («5NN 100», «5NN 1000»): niente 1K o KW automatici e niente numeri tagliati; se preferisci «KW» o «1TT» scrivili nelle macro.

Le macro di serie non hanno `{LOG}`: per usarlo scrivilo in fondo al messaggio di saluto, per esempio F3 = `TU * {LOG}`. Con ESM acceso il QSO si registra comunque una volta sola.

### A capo automatico in RTTY

Nella sezione RTTY della finestra delle macro c'è **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)**, accesa di serie. Ogni macro parte su una riga nuova e finisce con un a capo, come in MMTTY e nei programmi da contest: chi riceve vede ogni passaggio su una riga sua. Spenta, si trasmette solo il testo seguito da uno spazio.

### Importare le macro di N1MM

**File › Importa › Macro N1MM (.mc)…** legge uno o più file `.mc`. Si usano i tasti F1–F12 delle due sezioni, RUN e S&P; i tasti S&P uguali a quelli di RUN non si copiano. Il gruppo si ricava così: file con WAV o con «SSB» nel nome → messaggi vocali; «Digi» o «RTTY» nel nome, o `{TX}` nel testo → RTTY; altrimenti CW. Le variabili di N1MM si convertono (`{SENTRST}` → 599, `#` → `{NR}`); quelle che YA-CONTEST non conosce si tolgono.

## 7. CW

### Trasmissione

Il keyer si sceglie in **Impostazioni › Radio, keyer e audio › Manipolazione CW**:

| Scelta | Come trasmette |
|---|---|
| none | nessun keyer |
| winkeyer | WinKeyer sulla porta scelta; velocità, peso e tempi del PTT (della banda in uso) vengono da YA-CONTEST |
| dtr / rts | linea DTR o RTS di una porta seriale (anche la stessa del CAT, con il ponte interno) |
| audio | tono CW verso l'ingresso audio della radio, che resta in USB/AM/FM; i messaggi premuti uno dopo l'altro si accodano |
| cat | il CW lo genera la radio via CAT, se Hamlib lo permette |

Con DTR/RTS, se il PTT usa la stessa linea del keyer non si usa un PTT separato.

**Velocità.** PagSu / PagGiù: ±2 WPM, subito anche sul keyer (da 10 a 60 WPM). La velocità resta salvata. Nelle macro `<` e `>` la cambiano per un tratto; se premi PagSu o PagGiù durante quel tratto, la differenza resta.

**CW via CAT.** La velocità di YA-CONTEST va anche al keyer della radio, se accetta il comando; altrimenti resta quella impostata sulla radio. Le **Yaesu** (es. FTDX10, FT-891) trasmettono solo parole intere: quello che scrivi sulla tastiera CW parte allo spazio, o dopo una breve pausa, e ogni parola aspetta la fine di quella prima. Le Icom, Kenwood ed Elecraft prendono anche una lettera alla volta. **Tastiera CW via CAT** (Impostazioni › Radio, keyer e audio) sceglie: automatico, lettera per lettera, a parole intere. Se qualcosa non va accendi **Registro dettagliato**: il file `dettaglio.log` nella cartella diagnosi dice cosa è partito, quando e con quale errore.

**Peso.** **Peso del CW**: 50 = normale (linea = 3 punti), più alto = segni più pesanti, da 25 a 75. Vale per DTR/RTS, WinKeyer e audio.

**Esc** ferma subito la trasmissione, dovunque sia il fuoco.

Il testo trasmesso compare in rosso nel riquadro **Testo ricevuto**, su una riga nuova, **carattere per carattere mentre esce** (con WinKeyer e con il keyer su DTR/RTS; col CW via CAT tutto alla partenza), quando il riquadro è visibile (CW col decodificatore acceso). Se interrompi con **Esc** vedi fin dove è arrivato.

### Tastiera CW (Ctrl+K o Alt+K)

Solo in CW. **Ctrl+K** o **Alt+K** apre la finestrella **Tastiera CW**:

- all'apertura si chiude il PTT (dopo il controllo del multi-operatore e dell'amplificatore);
- ogni carattere che scrivi parte subito (col CW via CAT delle Yaesu ogni parola); cancellare non richiama quello già trasmesso;
- **Invio**, o di nuovo **Ctrl+K** / **Alt+K**, chiude la finestrella dopo l'ultimo carattere in coda e apre il PTT;
- **Esc** ferma subito la trasmissione e chiude, anche mentre si aspetta l'ultima parola;
- il testo mandato compare in rosso nel Testo ricevuto, mentre esce.

In RTTY **Ctrl+K** / **Alt+K** porta invece il cursore nel riquadro del testo libero (vedi il capitolo RTTY).

Serve un keyer CW configurato; in un altro modo il programma dice «Tastiera CW: passa prima in CW».

### Ricezione: decodificatore e cascata

Con **Decodificatore CW** acceso (di serie) in modo CW il riquadro **Testo ricevuto** mostra il testo decodificato dall'ingresso audio della radio, con sopra la **cascata orizzontale**. Il decodificatore viene da CWKey di IZ0JNY.

- Il decodificatore aggancia il segnale dentro il filtro CW letto dalla radio (se la radio non lo comunica, quello scritto in **Filtro CW della radio**, di serie 500 Hz) attorno al **Pitch CW** (di serie 600 Hz) e lo segue.
- **DeepCW** (rete neurale di e04, porting di IZ0JNY) copia molto meglio i segnali deboli e con QSB, con circa 2 secondi di ritardo sul testo; velocità e aggancio restano del decodificatore classico. Non c'è nel pacchetto per Windows 7.
- La riga di stato del riquadro dice velocità (con «~» finché non è agganciata), frequenza decodificata, pitch, SNR e se DeepCW è attivo.

**La cascata CW.** Il tempo scorre da sinistra a destra (il presente a destra), la frequenza è in verticale. La fascia del segnale decodificato è evidenziata e sotto compaiono le lettere decodificate, allineate ai segni.

| Mouse | Effetto |
|---|---|
| clic su una traccia | con la radio collegata la radio si sposta sul segnale, che va a cadere sul pitch (zero beat); senza radio il decodificatore si sposta su quella frequenza |
| clic destro su una traccia | split: la frequenza di trasmissione va sul segnale cliccato, la ricezione resta dov'è; clic destro sulla riga del pitch = split spento |
| rotella | secondi visibili (da 3 a 20): meno secondi = scorre più veloce e i segni sono più larghi |
| Ctrl + rotella | intensità |
| Maiusc + rotella | bianco dei segnali forti: a 0 la scala si ferma al verde |

Il menu a tendina nel titolo del riquadro sceglie i secondi visibili: 3, 5, 8, 10, 15, 20 s (di serie 10); la scelta resta.

Il testo decodificato non mostra gli orari; con gli orari UTC va nel file `log/decodifica_AAAAMMGG.txt`.

**Nominativi dal decodificatore.** Il programma legge il testo decodificato e ne ricava il nominativo anche quando arriva «impastato», come succede con i segnali veri: in «CQCQW3RJ W3R J W3RJ» stacca CQ incollato davanti, riattacca i pezzi spezzati («W3R J» → W3RJ) e tiene la forma ripetuta più volte. Un nominativo vale se è arrivato due volte o dopo CQ, TEST, DE o QRZ; il MASTER.SCP, la call history e il log lo confermano (uno che i database non conoscono deve essere sia ripetuto sia dopo CQ). Quando lo riconosce, il nominativo diventa **verde** nel testo ricevuto (il clic su «CQCQW3RJ» mette W3RJ nel campo), sotto il campo e in cima al check partial compare **«Dal decodificatore: W3RJ (CQ)»** (clic = nel campo) e nella band map nasce uno spot **SKM** alla sua frequenza. In **S&P**, se il campo nominativo è vuoto, il nominativo ci va da solo (casella **Nominativo dal decodificatore**, di serie accesa; mai per un doppio); in **RUN** il campo non si tocca: basta un clic. Dopo un QSY di più di 150 Hz si ricomincia da capo.

**Skimmer audio (banda passante del ricevitore).** Con la casella di serie accesa, lo stesso audio della radio va anche a uno skimmer che decodifica **insieme tutti i CW dentro il filtro** (da 200 a 3200 Hz di nota, fino a 8 segnali, i più forti per primi, separati anche di soli 70 Hz), non solo quello sul pitch. I nominativi che chiamano **CQ o TEST** (es. «CQ IZ0JNY», «TEST IZ0JNY») o che si ripetono vanno nella band map come spot **SKM** (rombo azzurro, «SKM nn wpm»), alla frequenza vera: dial + (nota − pitch), rovesciato in CW-R. In HF chi risponde a un'altra stazione non ci va; si cambia in **Filtri › Skimmer: anche chi è in QSO** (capitolo 11). Per vederne di più conviene il filtro largo (2,4–3 kHz): il filtro dedicato di serie in CW è 600 Hz, si allarga con Ctrl+Maiusc+F o nelle impostazioni (capitolo 10); mentre si trasmette lo skimmer non ascolta e a ogni QSY riparte. La riga di stato del riquadro dice quanti canali sono aperti e quanti spot ha dato. Regge bene i segnali puliti da circa 5 dB sopra il rumore in 500 Hz (circa 10 dB nel suo canale di 31 Hz), anche a 38 WPM; con QRM, QSB forte o manipolazione a mano irregolare può perdere o sbagliare caratteri, per questo vale solo ciò che si ripete o segue CQ/TEST.

**Decodifica guidata da MASTER.SCP e call history.** Con la casella di serie accesa (Impostazioni › Radio, keyer e audio, vale per CW e RTTY) i nominativi del decodificatore e degli skimmer si confrontano con quelli che ci si aspetta di sentire: MASTER.SCP/Master.dta, call history, nominativi già nel log e quelli in band map (questi ultimi due contano di più). Il confronto tiene conto degli errori tipici del modo: in CW punti e linee scambiati, persi o in più (E↔T, S↔H, H↔5), una E o una T spuria davanti o dietro, un carattere spezzato o due fusi (W → AT), un carattere non riconosciuto «*»; in RTTY il cambio lettere/cifre perso (DLQABC → DL1ABC) e i bit sbagliati del codice; in tutti e due le parole incollate dallo spazio perso («DL1ABCTEST»). Più copie dello stesso nominativo con errori diversi si sommano. Le regole: un nominativo letto che è già in un elenco **non si cambia** salvo prove molto più forti; uno che ha la forma giusta ma non è in nessun elenco (una **stazione nuova**) resta com'è, con il **«?»**, e si corregge solo se il candidato è già nel log o in band map; un testo che non è un nominativo («TDL1ABC», «W*WP») si corregge solo se il candidato è chiaramente il più probabile. Il **testo ricevuto non si riscrive mai**: nel riquadro resta quello decodificato; la proposta «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» mostra il testo letto accanto; un nominativo **incerto** compare con il **«?»** e più tenue, e in S&P va da solo nel campo solo se è arrivato uguale più volte senza correzioni (stazione nuova), mai se è una correzione incerta; nella band map uno spot SKM incerto è in corsivo con «?» e «forse …» (l'alternativa più probabile), uno corretto riporta «letto …» nel commento. In RTTY i nominativi chiamati dopo CQ/TEST/DE/QRZ o ripetuti (anche dentro le parole { } del Repeat Match) vengono evidenziati e proposti come in CW, ma il campo non si riempie da solo. Nei contest che vietano le banche dati (es. WRTC) si usano solo i nominativi del log. Misure sul banco (`YaBench calls`, audio sintetico con nominativi veri del MASTER.SCP, uno su cinque tolto dalla lista come stazione nuova): nominativi giusti in CW dal 52 al 55 % (58 % con la band map), in RTTY con DeepRTTY dal 66 al 68 % (73 % con la band map; a −12 dB dal 24 al 34 %, 48 % con la band map), nessun nominativo giusto cambiato in uno sbagliato e nessuna stazione nuova rovinata; dettagli in tools/bench/README.md.

## 8. RTTY

### Trasmissione

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY**:

| Scelta | Come trasmette |
|---|---|
| afsk | toni audio (mark e space) verso la radio, dalla scheda audio, dall'audio LAN o dal TCI |
| fsk-dtr | FSK sulla linea DTR di una porta seriale |
| fsk-rts | FSK sulla linea RTS |
| fsk-uart | FSK da una porta seriale a 45,45 baud |

**Tono mark** (di serie 2125 Hz; per radio vecchie si può usare 1275) e **Shift** (di serie 170 Hz) valgono per la trasmissione AFSK e per la ricezione. Si cambiano anche dalla colonna RTTY (qui sotto, «Ricezione»). Hamlib non dà il tono mark della radio: in FSK scrivi qui lo stesso valore del menu della radio.

**FSK su DTR/RTS e porta condivisa.** La porta FSK è quella scelta in **Porta FSK**; se è vuota, quella del PTT su linea, altrimenti quella del CW su DTR/RTS (es. un'interfaccia su COM2), altrimenti quella del CAT. Così FSK, CW e PTT possono stare sulla stessa porta. Se l'FSK è scelto ma la linea o la porta non sono disponibili il programma **non trasmette** e lo dice: con la radio in RTTY l'audio AFSK darebbe solo il mark.

**Ritardo PTT → RTTY** (di serie 150 ms): prima del primo carattere. In AFSK si trasmette la nota del mark, in FSK il PTT resta chiuso sul mark; chi riceve si aggancia e non perde le prime lettere. Su una banda col preamplificatore sul palo il ritardo non scende sotto il minimo scelto (capitolo 10). In FSK la radio emette appena si chiude il PTT: lì serve un sequencer.

Il testo trasmesso compare in rosso nel riquadro **Testo ricevuto**, su una riga nuova, **mentre esce**: in FSK carattere per carattere come lo manda il keyer, in AFSK seguendo i tempi della trasmissione (ritardi del PTT, nota del mark, circa 165 ms per carattere a 45,45 baud). Un messaggio AFSK premuto mentre un altro è in aria aspetta il suo turno. Con **Esc** si ferma tutto, messaggi in attesa compresi, e l'eco si ferma dove si è fermata la trasmissione. Nel file `decodifica_AAAAMMGG.txt` è segnato `[TX]`.

### Testo libero RTTY

Sotto il testo ricevuto, solo in RTTY, c'è un riquadro di 2–3 righe (una sola sugli schermi piccoli) per scrivere testo libero, come la finestra di trasmissione di MMTTY:

| Tasto | Cosa fa |
|---|---|
| Invio, o il pulsante rosso **TX** nel riquadro | trasmette il testo scritto (con l'a capo prima e dopo, se la casella delle macro RTTY è accesa) e svuota il riquadro |
| Maiusc+Invio | va a capo dentro il riquadro, senza trasmettere |
| Esc | svuota il riquadro |
| Ctrl+K, Alt+K | in RTTY portano il cursore nel riquadro |

**Trasmetti mentre scrivo** (facoltativo, finestra delle macro, sezione RTTY): il PTT si chiude al primo carattere e le lettere partono subito, senza aspettare Invio. **Invio** (o **TX**) chiude dopo l'ultima, **Esc** ferma tutto; dopo 20 secondi senza scrivere la trasmissione si chiude da sola. Cancellare non richiama quello già trasmesso. In FSK, quando non scrivi, partono i caratteri di riposo che tengono agganciato chi riceve; in AFSK il testo parte a gruppi e nelle pause non c'è nota.

### Ricezione

In RTTY il riquadro **Testo ricevuto** mostra a sinistra il testo del motore IonoTTY di OK2ZAW e a destra una **colonna** con lo spettro e la **cascata verticale**, la **croce di sintonia**, le impostazioni RTTY e i comandi di **sintonia della radio** (sotto la croce, o accanto se il riquadro è basso). La riga di stato è nel titolo.

| Comando | Cosa fa |
|---|---|
| riga di stato | shift, centro della coppia (con lo scostamento dell'AFC), SNR, agganciato / in ricerca, invertito, tono escluso |
| decoder: C (DeepRTTY) / A / B | quale decoder si mostra; la scelta resta da un avvio all'altro (di serie C) |
| AFC | il decoder segue il centro della coppia entro ±60 Hz (spento: ±20 Hz). Di serie acceso |
| ATC | livella i due toni: il fading selettivo (un tono che sparisce) non fa perdere i caratteri. Di serie acceso |
| { } | Repeat Match acceso o spento. Di serie acceso |
| mark / shift | toni in Hz: si scrivono e si confermano con Invio, oppure frecce su/giù e rotella (±5 Hz). Decoder, cascata, croce e filtro della radio li seguono |
| filtro (es. 250 Hz) | larghezza letta dalla radio; clic = stretto / largo |
| Altre… | apre Impostazioni › Radio, keyer e audio |

AFC, ATC, { }, mark e shift valgono subito e restano salvati.

**Croce di sintonia.** Come l'XY scope di MMTTY: il mark disegna un'ellisse orizzontale (M), lo space una verticale (S). A sintonia giusta le due ellissi sono dritte e in croce; se si inclinano e si accorciano il segnale è fuori sintonia; se una sparisce lo shift è diverso o quel tono manca. La croce usa i toni impostati, non quelli inseguiti dall'AFC, così si vede quanto manca.

**Sintonia della radio.** Per chi usa la radio a distanza e non ha la manopola davanti: **−** e **+** spostano la radio di 1 kHz, 100 Hz o 10 Hz (tenendo premuto continuano), la rotella sul riquadro di 10 Hz (con Maiusc 100 Hz); la riga RIT sposta solo la ricezione di 10 Hz e un clic su «RIT» lo azzera. **Centra** sposta la radio finché il segnale RTTY agganciato cade sui toni impostati. In tutti i modi la rotella funziona anche sulla frequenza in alto: si muove la cifra sotto il mouse. Durante la trasmissione la radio non si sposta. Se il riquadro è troppo piccolo i pulsanti non compaiono e resta la rotella sulla frequenza.

### I tre decoder

| Decoder | Cos'è |
|---|---|
| A | decoder di IonoTTY con il filtro dei toni **raised cosine** (−6 dB = baud), come 2Tone |
| B | decoder di IonoTTY con la somma mobile, ATC e timing bayesiano; regge meglio flutter e fading |
| C | **DeepRTTY**, rete neurale di e04: di gran lunga il migliore a 45,45 Bd e 170 Hz |

Il decoder C lavora solo a 45,45 Bd con shift 170 Hz. Se non gira (shift diverso) o se un tono è escluso, con C scelto si mostra A. Se c'è MASTER.SCP il decoder C lo usa per correggere i nominativi. Sui PC senza AVX2 e con 1–2 processori il decoder C lavora in modalità leggera (testo circa 4 s in ritardo).

Misure del banco di prova (dicembre 2026, errori sui caratteri): con rumore bianco C non sbaglia fino a −6 dB e sbaglia il 2 % a −9 dB, mentre A e B perdono il 4–14 % anche con segnale forte. L'unico caso in cui A batte C è un CW 60 Hz accanto al segnale. Il raised cosine abbassa l'errore medio di A da 16,1 a 15,4 %; su B peggiora, per questo è solo su A.

### La cascata RTTY

Frequenza in orizzontale. In alto lo spettro (10 dB per divisione), sotto la cascata con la riga più nuova in alto. Le linee arancioni sono mark (continua) e space (tratteggiata), con una fascia di ±0,8 baud; i triangoli verdi mostrano dove l'AFC insegue davvero il segnale (quando è agganciato e l'SNR è almeno 6 dB). Sotto il mouse due linee tratteggiate mostrano dove andranno mark e space col clic, e la frequenza in Hz. In basso a destra: AFC, SNR, REV se il segnale è invertito, larghezza.

**Larghezza.** Con scheda audio o audio LAN la finestra è di **600 Hz attorno alla coppia** (rotella: 600, 500, 350 Hz): la radio ha già filtrato, i filtri RTTY sono stretti. L'SDR oggi in RTTY serve solo allo skimmer (capitolo 10), non a questa cascata.

| Mouse | Effetto |
|---|---|
| clic a metà tra le due tracce | sintonia: mark e space si spostano attorno al punto cliccato |
| clic su un tono (mark o space) | lo **esclude** (mute alla 2Tone), utile con QRM su un tono: si decodifica sull'altro |
| clic di nuovo sul tono escluso, o al centro della coppia | il tono si riprende: di nuovo su entrambi |
| clic destro | toni HAM: torna al mark e allo shift delle impostazioni |
| rotella | larghezza (in su = più stretta) |
| Ctrl + rotella | luminosità |
| Maiusc + rotella | contrasto |

Larghezza, luminosità e contrasto restano salvati. Il tono escluso appare velato di grigio con «✕» sull'etichetta; il mute vale per i decoder A e B.

### Repeat Match

Idea di 2Tone (G3YYD). In un contest nominativi e scambi si ripetono («IC8TEM IC8TEM», «599 123 123»). Quando una parola torna, le copie si combinano: con A e B **bit per bit** (LLR dei bit), con C **carattere per carattere** (confidenza della rete). La parola combinata compare **tra { }**, in azzurro, alla fine della parola mostrata, se è diversa da quelle ricevute appena prima. Valgono le parole di almeno 3 caratteri, cercate fra le ultime 12.

### Testo cliccabile, cifre e lettere

| Mouse sul testo | Effetto |
|---|---|
| clic su una parola | nel campo del nominativo |
| Ctrl + clic su un nominativo | in attesa: si lavora dopo il QSO in corso (vedi sotto) |
| Maiusc + clic | tutto lo scambio della riga (vedi sotto); se nella riga non c'è uno scambio, la parola in un campo dello scambio |
| clic su un numero, su un locatore di 6 caratteri, o su una parola fatta solo delle lettere Q…P; con il nominativo già scritto, anche su una sigla senza cifre (KR, MA) | tutto lo scambio della riga, come Maiusc + clic |
| trascinare | seleziona; il clic usa la selezione |
| tasto destro su una parola | lettere ↔ cifre (es. «TOO» → «599», «QPQ» → «101»); di nuovo, torna come ricevuta |

Le parole convertite col tasto destro compaiono in arancione.

**Cancellare il testo.** In CW il **tasto destro** sul Testo ricevuto, e in RTTY il tasto destro lontano dalle parole, apre il menu **Cancella il testo**.

**Nominativi in attesa.** Mentre lavori una stazione, **Ctrl + clic** sul nominativo di un'altra la mette in attesa; in RTTY la riga è sopra il testo libero. Come funziona è nel capitolo 5, «Nominativi in attesa (Alt+A)».

**Scambio di tutta la riga.** Un clic sullo scambio riempie tutti i campi in una volta, prendendo i valori ripetuti una volta sola: «599 123 123» → 599 e 123; «599 KR KR» → 599 e KR; «599 05 MA 05 MA» → 599, 05 e MA. Nominativi, TU, DE, BK e le altre parole di servizio si saltano. Se le ripetizioni non coincidono («599 123 128») va nel campo il valore più probabile (quello in elenco, poi il più ripetuto, poi il più vicino al progressivo già ricevuto dalla stessa stazione) e sotto i campi compare **«scambio incerto: Nr 123/128 — controlla»**, finché non cambi i campi. Vale in tutti i contest RTTY e negli altri modi digitali.

**Cifre perse (FIGS perso).** In RTTY un numero può arrivare in lettere: le dieci lettere della riga alta (Q W E R T Y U I O P) sono le cifre 1…0. Un valore mandato a un campo numerico (RST, progressivo, zona…) si converte da solo, ma solo se il risultato è plausibile per quel campo (RST 5x9, zona CQ 1–40…). Nei campi alfabetici e nel nominativo non cambia nulla. Il valore va nel primo campo dello scambio vuoto (o con 599/59), saltando l'RST.

### QTC nel WAE in RTTY

A sessione QTC aperta (Ctrl+Z) in ricezione, le righe del testo ricevuto riempiono da sole la tabella, sia con gli spazi (`0000 IC8TEM 999`) sia coi trattini (`0000-IC8TEM-999`) o con le barre; l'intestazione `QTC 43/8` compila la serie.

Le righe le cerca una piccola **rete neurale** che gira nel PC, senza Internet: riconosce orario, nominativo e numero anche quando un carattere è rovinato o c'è altro testo attorno. Le righe di cui è sicura diventano verdi, le altre **gialle**: guarda il testo, poi conferma con **OK** o chiedi **AGN**. Se la stessa riga arriva due volte diversa resta gialla finché le due copie non concordano.

> ATTENZIONE: Con molti errori di ricezione anche una riga verde può essere sbagliata: un carattere cambiato in un altro possibile (DL5JS → DL6JS) non si vede dal testo. Nel dubbio chiedi AGN. La rete è addestrata su testo RTTY costruito al computer, non su registrazioni dall'aria.

## 9. SSB, messaggi vocali e QTC

### Messaggi vocali come WavPTT

In SSB, FM e AM i tasti F1–F12 suonano un file WAV ciascuno, col PTT chiuso. Un tasto premuto durante la trasmissione va **in coda**: 50 ms di pausa e il PTT resta chiuso. **Esc** interrompe e svuota la coda.

In **Impostazioni › Macro e messaggi vocali…**, sezione Fonia:

| Casella | Cosa fa |
|---|---|
| Volume | logaritmico: 0 = silenzio, 1 ≈ il file così com'è (di serie), 50 ≈ ×32, 100 = ×1000; i picchi oltre il massimo vengono limitati |
| Filtro | nessuno, 300–2700 Hz (di serie), 500–2400 Hz, 500–2100 Hz: passa banda Butterworth del 4° ordine, dopo il compressore |
| Compressore | Spento, 3 (di serie) … 13 dB: 2:1, i picchi più forti scendono di quei dB, poi altrettanti dB di recupero |
| Ritardo PTT → voce (ms) | attesa tra la chiusura del PTT e l'inizio del messaggio, 0–300 (di serie 100) |

Per ogni tasto, una riga **SSB F1…F12**:

| Elemento | Cosa fa |
|---|---|
| Etichetta | il testo sul pulsante |
| Testo | promemoria di cosa dice il messaggio |
| File WAV | il file; con **…** lo scegli e viene copiato nella cartella `WAV` del profilo |
| ▶ | ascolto di prova sulla scheda audio predefinita, senza PTT, con volume, filtro e compressore scelti |
| ■ | ferma l'ascolto |
| composta | dopo il file, il nominativo detto lettera per lettera |
| registra | il tasto registra anche il QSO, come `{LOG}`; vale anche senza file WAV, se il saluto lo dici a voce |

**Voce composta.** Nella cartella `voce` del profilo (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**) metti una registrazione per lettera e cifra: `a.wav` … `z.wav`, `0.wav` … `9.wav`, e `stroke.wav` per la barra «/». Un messaggio segnato «composta» dice il nominativo nel campo con queste registrazioni.

> NOTA: Su Linux e macOS i nomi dei file distinguono maiuscole e minuscole: usa le minuscole (`a.wav`).

**TCI.** Con **Audio e PTT via TCI** (capitolo 10) i messaggi vanno alla radio SunSDR/ExpertSDR via TCI, PTT compreso, invece che dalla scheda audio.

Il pulsante F mostra in basso a destra `▶ Fn etichetta` durante la trasmissione. Se il file manca il programma lo dice.

### Registratore dei QSO

In **Impostazioni › Radio, keyer e audio… › Audio**, **Registratore dei QSO** salva un pezzo di audio per ogni QSO: di serie da 10 secondi prima a 15 secondi dopo la registrazione nel log. È spento finché non lo accendi. Prende l'audio dall'ingresso scelto nella stessa sezione, o dalla rete per le radio in rete.

I file WAV stanno in una cartella accanto al log, circa 0,4 MB per QSO. Oltre lo spazio massimo (di serie 2 GB per log) si cancellano i più vecchi. Per riascoltare: Ctrl+tasto destro sul QSO nel log, **▶ Riascolta questo QSO**. Il riascolto va alle cuffie del PC, mai alla radio, e si ferma se trasmetti; se non parte, scegli l'**Uscita per l'ascolto** (qui sotto).

### Riascolto degli ultimi 30 secondi

Non hai capito il nominativo o il numero? Con **Riascolto degli ultimi 30 secondi** acceso, in **Impostazioni › Radio, keyer e audio… › Audio** (di serie è spento), **Alt+Y** ti fa risentire quello che hai appena ricevuto; ripremuto, smette. **Alt+Maiusc+Y** lo salva in un file. Lo stesso dal segno **↺ 30 s** nella barra in basso: clic per riascoltare, tasto destro per salvare.

- L'audio resta solo in memoria finché non lo salvi. I file, `ascolto_…wav` con data, ora, nominativo, banda e modo, vanno nella cartella audio accanto al log e non si cancellano da soli.
- Le tue trasmissioni non ci sono. Se trasmetti il riascolto si ferma.
- Si sente dall'**Uscita per l'ascolto**, cioè dalle cuffie del PC: sceglila nella stessa sezione **Audio**. Il riascolto non parte se questa uscita e l'**Uscita (verso la radio)** sono tutte e due su «predefinito», se sono la stessa scheda o hanno lo stesso nome, o se la scheda scelta non c'è più. Il messaggio «Riascolto fermo: …» dice il motivo. Vale anche per i QSO registrati.
- Con la IF a 12 kHz dalla scheda non arriva audio da riascoltare.

### Riduzione del rumore in ricezione (RNNoise)

> **IMPORTANTE — si ascolta dal PC, non dalla radio.** L'audio ripulito esce **solo dalle cuffie o dagli altoparlanti collegati al PC** (l'uscita scelta in **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto**). L'altoparlante e la presa cuffie **della radio** continuano a dare l'audio originale, con tutto il rumore: il programma non può cambiarlo. Abbassa il volume della radio (o sposta le cuffie sul PC), altrimenti senti i due audio insieme, sfasati di qualche decina di millisecondi. Alla prima accensione il programma lo ricorda con un avviso.

In SSB, AM e FM il programma può ripulire l'audio di ricezione con **RNNoise**, una piccola rete neurale per togliere il rumore dalla voce (Xiph.Org, licenza BSD). È una funzione di prova, **spenta di serie**.

Il percorso è: audio della radio (lo stesso **Ingresso (dalla radio)** dei decodificatori, oppure l'audio di rete della radio con **Audio dalla rete**) → 48 kHz → RNNoise a pezzi di 10 ms → miscela con l'originale → **Uscita per l'ascolto** del PC.

| Casella (Impostazioni › Radio, keyer e audio › Audio) | Di serie | Cosa fa |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) | spenta | accende l'ascolto ripulito sulle cuffie del PC |
| Uscita per l'ascolto (cuffie del PC) | predefinita | la scheda o le cuffie del PC; **non** la scheda audio collegata alla radio (quella serve per trasmettere). Per il riascolto va scelta, non lasciata predefinita |
| Miscela (% di audio ripulito) | 70 | 100 = solo audio ripulito; 70 = 70 % ripulito e 30 % originale; 0 = solo originale |
| Riserva audio (ms) | 30 | margine tra ingresso e uscita: più alto = meno buchi ma più ritardo (con l'audio di rete della radio almeno 60) |

**Ctrl+Maiusc+N** (o un clic su `NR` nella barra in basso, o **Visualizza › Riduzione del rumore in SSB**) la accende e la spegne.

**Solo in fonia.** In CW, RTTY e nei modi digitali l'audio passa **com'è**: la rete scambia le note fisse per rumore e le toglie (nelle prove da 0 a −50 dB a seconda del livello, quindi in modo imprevedibile). Le cuffie del PC continuano comunque a suonare.

> NOTA: La scheda d'ingresso resta aperta anche dai decodificatori CW e RTTY: Windows e macOS lo permettono sempre; su Linux serve PulseAudio o PipeWire (o il dispositivo ALSA «default» con dsnoop), altrimenti uno dei due non riesce ad aprirla e il programma lo segnala.

**Cosa aspettarsi** (misure con voce sintetica filtrata 300–2700 Hz e soffio della stessa banda):

| Segnale/rumore | Miscela 70 % | Miscela 100 % |
|---|---|---|
| 20 dB | soffio tra le parole −9 dB, voce invariata | soffio −16 dB, voce invariata, qualche artefatto |
| 10 dB | soffio −10 dB, voce −2 dB, comprensibilità invariata | soffio −26 dB, voce −2 dB, comprensibilità un po' più bassa |
| 5 dB | soffio −10 dB, voce −4 dB | voce −6 dB: si perdono pezzi di parola |
| 0 dB | nessun vantaggio | toglie anche la voce (−14 dB) |

In pratica: con segnali **forti e medi** l'ascolto è molto più riposante (il soffio tra le parole sparisce); con segnali **al limite** abbassa la miscela o spegnila, perché la rete può togliere anche la voce debole. Per questo la miscela di serie è 70 %.

**Ritardo e CPU.** Circa 60–70 ms dall'ingresso alle cuffie (10 ms di scheda, 20 ms della rete, la riserva, 10 ms di uscita). RNNoise usa circa l'1–2 % di un core (0,12 ms ogni 10 ms di audio su uno Xeon a 2,3 GHz) e meno di 1 MB di memoria. Nella barra in basso `NR 1,2 %` mostra la CPU usata; passandoci sopra col mouse si vedono ritardo, picco, probabilità di voce e buchi dell'audio (anche nel file di diagnosi in caso di errore).

**Perché il modello del 2018.** Il modello più recente di RNNoise (2025) toglie la voce SSB quando i bassi sotto 250–300 Hz sono tagliati, come fa ogni filtro SSB (−20 dB anche su voce pulita); quello del 2018 (RNNoise 0.1.1) la lascia intatta. Dettagli in `native/rnnoise/README.md`.

### QTC (WAE)

Nei contest WAE la **sessione QTC** si apre con **Ctrl+Z**; finché è chiusa il suo riquadro non si vede. Ogni Ctrl+Z passa allo stato successivo: **ricezione**, **trasmissione**, chiusa. Le direzioni che il regolamento non permette si saltano: in CW e SSB un europeo ha solo la ricezione, chi sta fuori Europa solo la trasmissione. Col mouse ci sono i due pulsanti **Ricevi QTC** e **Trasmetti QTC** accanto ai campi, solo nei contest WAE; quello acceso è verde, un altro clic chiude.

La stazione da cui ricevi, o a cui mandi, è quella nel campo **Nominativo** in basso a sinistra.

**La serie.** `QTC 43/8` vuol dire: serie numero 43, con 8 QTC. Il primo numero conta le serie da 1 in avanti e lo dà chi manda; non ha niente a che vedere coi progressivi dei QSO. In trasmissione lo mette il programma, in ricezione lo scrivi tu (o lo legge dal testo RTTY).

**I colori.** Ogni casella è rossa se manca, gialla se non torna o è da controllare, **verde quando il dato è congruente**: orario tra 0000 e 2359, nominativo plausibile, numero da 1 a 4 cifre. Verde vuol dire «scritto in modo possibile», non «copiato giusto»: un 5 preso per 6 resta verde. In ricezione un nominativo che non è né in MASTER.SCP né nel log resta giallo; se è giusto, la riga si salva lo stesso.

**Ricevere**

| Pulsante | Cosa fa |
|---|---|
| Pronto | dice che puoi ricevere (`QRV`) |
| Intest. AGN | chiede di nuovo l'intestazione, cioè serie e numero di QTC |
| AGN 1 … AGN 10 | chiede di nuovo quella riga; quando torna prende il posto di quella di prima |
| AGN mancanti | chiede insieme tutte le righe mancanti o gialle; coi numeri a sinistra scegli tu quali |
| Tutto AGN | chiede di nuovo tutta la serie |
| Roger | conferma la riga; in CW e SSB parte da solo con Invio sul numero |
| OK | in RTTY: la riga gialla va bene così |
| Salva | mette i QTC nel log e chiude |

In **CW** e **SSB** scrivi la riga dettata e premi **Invio** sul numero: parte il roger (in CW la sola `R`) e il cursore passa alla riga dopo. In SSB il roger si dice a voce, oppure lo dice un file WAV scelto col tasto destro sul pulsante. In **RTTY** le righe si compilano da sole dal testo ricevuto (vedi il capitolo RTTY).

**Trasmettere.** All'apertura le righe sono già pronte, coi QSO più vecchi non ancora passati: al massimo 10 per stazione, mai i QSO della stazione stessa. Un QSO già mandato come QTC non si rimanda, anche se poi ne correggi il nominativo, l'ora o il numero; nei log fatti con versioni vecchie e in quelli importati una correzione può farlo tornare fra quelli da mandare: lì controlla.

| Pulsante | Cosa fa |
|---|---|
| Pronto? | chiede se l'altro è pronto (`QRV QTC?`, in RTTY `R U QRV BK`) |
| Manda intest. | manda, o ripete, l'intestazione |
| Manda 1 … Manda 10 | manda, o ripete, quella riga; ✓ = già mandata |
| Manda tutto | solo RTTY: intestazione, tutte le righe e la richiesta di conferma |
| Manda scelte | ripete le righe scelte coi numeri a sinistra |
| Prepara dal log | ricompone la serie |
| Salva | mette i QTC nel log |

In CW e SSB si va una riga alla volta: Invio manda la riga e passa alla successiva, tu aspetti il roger. In SSB leggi a voce; se hai i file WAV delle lettere e delle cifre lo fa il programma.

In RTTY ogni QTC esce **su una riga sua**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Salvare i QTC ricevuti.** Quando premi «Salva», chiudi il riquadro o passi a un'altra stazione, il programma guarda la serie:

- se è **completa e leggibile** (tante righe quante ne dice l'intestazione, niente in giallo) si registra da sola;
- se **manca qualcosa** chiede, per esempio «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?», con i motivi: **Salva** tiene le righe complete, **Cancella** le butta, **Continua a copiare** (anche Invio ed Esc) torna alla serie.

Le righe sono sempre della stazione che le manda: se correggi il suo nominativo la seguono, se scrivi un'altra stazione prima si sistemano quelle. Se il programma si chiude a serie aperta le righe non si perdono: alla riapertura leggi «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle».

I QTC entrano nel log, e il punteggio cresce, solo quando sono salvati: 1 punto per QTC, a tutti e due. In trasmissione «Salva» controlla nominativo, serie, orari, numeri e limite di 10 per stazione. Una direzione che il regolamento non ammette si segnala, ma non si vieta. Nel Cabrillo escono come righe `QTC:`.

I testi di roger, AGN, pronto e chiusura si cambiano col tasto destro sul loro pulsante.

**QTC nel log.** Ogni QTC ha una riga sua nel log, in ordine di tempo e di un altro colore: nella colonna Modo c'è «RQTC» (ricevuto) o «SQTC» (mandato), come in N1MM, in Nominativo la stazione con cui l'hai scambiato, nelle colonne dello scambio la serie, l'ora, il nominativo e il numero, in fondo «QTC ricevuto» o «QTC mandato». Doppio clic o tasto destro per correggerlo, Canc per cancellarlo (chiede conferma); Ctrl+Maiusc+Z annulla, e toglie in un colpo solo una serie salvata insieme.

**Finestra QTC (Alt+Q).** Apre una finestra a parte per il nominativo nel campo o, se è vuoto, per l'ultimo QSO. Da europeo si apre in **Ricezione**: la serie ha già il numero di righe possibili (es. «/10», o «/3» se ne hai già ricevuti 7) e il cursore sul numero della serie, che lo dà chi la manda; le righe oltre il limite dei 10 QTC per stazione sono spente. In CW e SSB scrivi le righe dettate (Invio sul numero = riga successiva); in RTTY clicca sulle righe del testo ricevuto o incollale nel campo «Riga». **Ctrl+Invio** registra la serie; chiudendo la finestra valgono le stesse regole del riquadro. Da fuori Europa (o quando scegli «Invio») la finestra prepara la prossima serie dalla **coda** dei QSO non ancora passati: al massimo 10, mai i QSO della stazione stessa, entro i QTC che restano con lei, con il numero di serie che segue l'ultimo mandato; **Trasmetti serie** la manda (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** la registra e prepara la successiva.

**Promemoria.** Dopo un QSO con una stazione che può ancora darti QTC compare «QTC? 3 ancora possibili con W1AW»; **Maiusc+Alt+Q** manda «QTC?» in CW o RTTY (in fonia si chiede a voce). Scrivendo un nominativo, la riga sotto i campi dice «QTC: 7 ricevuti, 3 ancora possibili».

**Direzione dei QTC.** CW e SSB: solo dagli extraeuropei agli europei. RTTY: il regolamento DARC (§12) dice «Only QTC traffic must be performed between different continents», cioè tra stazioni di continenti diversi; per un europeo è lo stesso che «solo con il resto del mondo». Un europeo può quindi scambiarli in RTTY con tutto il mondo fuori Europa, ma il regolamento permette anche, per esempio, Giappone–Stati Uniti: il programma segue il regolamento.

**Peso dei moltiplicatori.** Nel WAE un paese nuovo vale ×4 sugli 80 m, ×3 sui 40 m e ×2 su 20, 15 e 10 m: la riga sotto i campi e la band map lo mostrano («+4 molt.»). Per gli europei W, VE, VK, ZL, ZS, JA, BY, PY e la Russia asiatica contano per area di chiamata: un portatile K1ABC/6 vale l'area dopo la barra (W6).

## 10. Radio, PTT, TUNE, radio in rete, amplificatori, rotori

Tutto si imposta in **Impostazioni › Radio, keyer e audio…**; con OK il collegamento riparte subito. Ogni casella è descritta nel capitolo 15.

### Collegamento della radio

| Collegamento | Uso |
|---|---|
| nessuna radio | frequenza e modo si cambiano a mano |
| porta COM / USB (Hamlib) | Hamlib dentro YA-CONTEST. Con **Porta condivisa** YA-CONTEST apre la porta e Hamlib passa da un ponte interno: CAT, PTT, CW e FSK possono stare sulla stessa porta (es. IC-7300) |
| Icom in rete LAN | protocollo di RS-BA1, come wfview: YA-CONTEST fa il login UDP e Hamlib parla CI-V dal ponte locale |
| Kenwood TS-890 / TS-990 in rete LAN | KNS: YA-CONTEST fa il login e Hamlib parla CAT dal ponte locale |
| rigctld esterno | il demone di Hamlib, all'indirizzo scritto (di serie 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) | la radio della stazione attraverso un server IP-TRX-CTRL accanto alla radio: CAT, PTT, CW e audio cifrati in rete (vedi «Stazione remota con IP-TRX-CTRL») |

L'elenco delle radio viene dalla libreria Hamlib caricata (altrimenti da `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache in cima, poi le altre marche. Scrivi le prime lettere per cercare. Il numero tra parentesi è il modello Hamlib.

Se la radio non risponde, o il cavo USB si stacca, il programma ritenta da solo: quando torna non serve riaprire le impostazioni. La frequenza letta va nella striscia; il modo della radio cambia il modo del programma (in un contest solo FT8/FT4, o con WSJT-X attivo, DATA/USB vale come FT8/FT4). Il programma ricorda l'ultima frequenza su ogni banda e modo. Se la radio rifiuta una frequenza (banda che non ha, limite superato), lo schermo e il log tornano su quella vera.

**DATA significa.** Molte radio usano il modo DATA (USB-D, LSB-D) sia per la RTTY sia per i messaggi vocali dal PC. In **Impostazioni › Radio, keyer e audio…** scegli che cosa vuol dire per il log: **secondo il contest** (di serie), **RTTY** o **SSB**. «Secondo il contest» vale SSB nei contest con la fonia e senza RTTY né digitali, RTTY negli altri. Con SSB la radio resta in DATA.

**CAT perso.** Se la radio non risponde più, la frequenza diventa rossa con la scritta «CAT perso» e il log continua con l'ultima letta. Al primo QSO una finestra chiede «Su che banda era il QSO con …?»: ← → cambia la banda, ↑ ↓ il modo, Invio conferma, Esc lascia com'è; poi non chiede più finché il CAT non torna. I QSO fatti così hanno «⚠» nella colonna Banda e finiscono fra quelli da rivedere (capitolo 5). Quando il CAT torna, lo schermo si riallinea alla radio. Si spegne con **Se il CAT cade** (capitolo 15).

**IC-9700: MAIN e SUB.** Il programma lavora col MAIN, da dove si trasmette. Quando cambi banda dal pannello della radio, e al collegamento, può comparire **ascolto 432,200 ?**: non si sa ancora se hai scelto il SUB o se è il MAIN che ha cambiato banda.

- **Lo controlla da solo** prima di trasmettere, di dare un numero o di registrare: passa un attimo al MAIN e torna al SUB.
- Se il MAIN è su un'altra banda il messaggio non parte e il QSO non si registra. Log, numero e rotore passano su quella banda: guarda il numero e ripeti.
- Se la radio sta già trasmettendo, o non risponde, non si trasmette e non si registra: lascia il PTT e ripeti.
- **Un clic su «ascolto»** lo decide subito: da lì in poi il MAIN è sulla frequenza che ascolti.

> ATTENZIONE: Col PTT a mano il programma non può controllare prima. Dopo un cambio di banda dal pannello fai clic su **ascolto** e poi trasmetti: fino ad allora amplificatore e rotore restano sulla banda di prima.

**RIT.** Ctrl+PagSu / Ctrl+PagGiù: RIT ±100 Hz (fino a ±9900 Hz), mostrato nello stato della radio.

**Filtro dedicato per ogni modo.** Quando cambia il modo, dal programma o dalla radio, YA-CONTEST manda alla radio la larghezza del filtro di quel modo: di serie 600 Hz in CW, 250 Hz in RTTY, 2400 Hz in SSB. **Ctrl+Maiusc+F** (o un clic su «Filtro … Hz» nella barra in basso) passa dallo stretto al largo e viceversa; se cambi il filtro dalla radio, la tua scelta resta fino al cambio di modo. Ogni radio ha le sue larghezze: se ne sceglie una più stretta di quella chiesta, il programma prova quella successiva. In trasmissione il filtro non si tocca; in AM e FM resta quello della radio. Funziona con Hamlib (cavo e rete), rigctld e IP-TRX-CTRL, se la radio lo permette.

**Filtro RTTY e toni.** In FSK (radio in modo RTTY) il filtro lo centra la radio sul proprio mark. In AFSK la radio è in LSB dati e il suo filtro è centrato a 1500 Hz: con mark 2125 un filtro da 250 Hz taglierebbe i toni, quindi il programma chiede la larghezza che li contiene (1700 Hz). Per avere davvero 250 Hz in AFSK usa mark **1415** con shift 170: i toni cadono al centro del filtro.

### Radio in rete con audio LAN

Per Icom e Kenwood in rete scrivi indirizzo IP, porta (0 = standard: Icom 50001, Kenwood 60000), utente e password della radio. Con **Audio dalla rete** la ricezione (CW, RTTY, cascata) e la trasmissione AFSK, dei messaggi vocali e del TUNE passano via LAN, senza scheda audio. Icom: flusso audio della radio (porta 50003). Kenwood: VoIP KNS (porta UDP 60001; nel menu della radio la sorgente di modulazione va su LAN).

> ATTENZIONE: L'audio in rete è da provare: i formati sono presi da wfview e open890. Con il Kenwood, se un altro programma (ARCP-890) è collegato alla radio, la radio rifiuta la connessione.

**Come in IP-TRX-CTRL.** Il collegamento diretto alle radio in rete usa alcune soluzioni di IP-TRX-CTRL (di IC8TEM):
- Icom: nella richiesta dei flussi va sempre l'identificativo completo della radio (16 byte), come IP-TRX-CTRL e MSHV-IC8TEM: serve all'IC-7300MK2;
- Icom: l'audio non viene mai chiesto a 24 kHz (le radio accettano quella combinazione ma poi non mandano audio): si usa 16 o 48 kHz;
- Icom: lo **scopio della radio** (comando CI-V 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) arriva sul flusso CI-V di rete e diventa il panadapter: in **Impostazioni › Radio › Panadapter › Sorgente** scegli «Spettro della radio». Le righe dello scopio non arrivano a Hamlib. Se la radio smette di mandarle (cambi nelle impostazioni dello scopio) il programma le riaccende dopo 5 secondi;
- Kenwood TS-890S: l'audio verso la radio parte attenuato (0,09, misura di open890rc ripresa da IP-TRX-CTRL), perché la radio arriva al fondo scala molto prima del PCM pieno. Controlla l'ALC la prima volta.

### Stazione remota con IP-TRX-CTRL

Con **IP-TRX-CTRL** (programma di IC8TEM) un PC accanto alla radio fa da **server**: comanda la radio (Hamlib, Icom o Kenwood in rete, TCI) e ne manda l'audio. Con il collegamento **IP-TRX-CTRL (server remoto)** YA-CONTEST prende il posto del client grafico di IP-TRX-CTRL: parla direttamente il suo protocollo, quindi **non servono porte seriali virtuali** né programmi in mezzo. Il logger è sul PC dell'operatore, la radio a casa o al club.

**Cosa passa.**
- **CAT**: frequenza, modo, split (VFO B). La frequenza della radio remota è la frequenza normale del programma: band map, log, cluster, RadioInfo UDP verso i band decoder seguono la radio remota.
- **PTT**: dal programma (macro, messaggi vocali, TUNE, PTT a mano); YA-CONTEST lo rinnova ogni 250 ms e il server lo toglie da solo dopo 1 secondo senza rinnovo (collegamento caduto in trasmissione). Il metodo PTT del PC (DTR/RTS, VOX) qui non conta: il PTT passa sempre dal server.
- **CW**: macro e testo digitato partono come testo, con la velocità di YA-CONTEST. Il server lo trasmette con il metodo scelto lì (keyer della radio via CAT oppure tasto su DTR/RTS): YA-CONTEST non lo deve sapere. Nella barra in basso (suggerimento di «Remoto…») e nelle impostazioni si legge come lavora il server, per esempio «PTT CAT · CW via CAT».
- **Audio in cuffia**: la ricezione arriva compressa (Opus, 16 kbit/s, 8 kHz) e va ai decodificatori CW e RTTY, alla cascata e alle **cuffie collegate al PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC). Con la riduzione del rumore accesa (Ctrl+Maiusc+N) passa per RNNoise in SSB, AM e FM.
- **Microfono e messaggi**: in SSB, AM e FM, durante il PTT, il microfono del PC va alla radio; i messaggi vocali (WAV), l'AFSK e il TUNE passano dall'audio di rete e hanno la precedenza sul microfono.
- **Panadapter** (flusso a banda larga, facoltativo): lo spettro della radio, se il server lo fornisce (sul server: Impostazioni › Panadapter). Sorgente del panadapter: «Spettro della radio».

> IMPORTANTE: L'audio della radio remota si ascolta solo dalle cuffie o dagli altoparlanti **collegati al PC**. La radio è lontana: la sua presa cuffie e il suo altoparlante sono alla stazione.

**Comandi della radio remota.** Nel pannello sotto la striscia della radio, finché il server è collegato, ci sono:
- **ATU**: accordatore d'antenna della radio, inserito o escluso (server 0.6.3 o successivo; spento se la radio non lo dichiara);
- **FIL**: la larghezza del filtro che la radio ha davvero; clic per cambiarla;
- **Sblocca ROS**: compare quando il server ha fermato la trasmissione per ROS alto. Controlla l'antenna, poi sblocca.

Se l'accordatore è disponibile il pulsante **TUNE** fa partire l'accordatura della radio remota. Con il server **0.6.3** l'accordatura può bloccare la trasmissione per qualche minuto: aggiorna il server alla 0.6.4. I rotori della stazione remota sono nel paragrafo «Rotori» (server 0.6.5 o successivo).

**Niente QSY in trasmissione.** Mentre si trasmette (PTT del programma o radio in trasmissione secondo il server) frequenza, modo e split non si cambiano: il programma lo dice con un avviso. Anche il server lo rifiuta (opzione «niente cambi di frequenza in trasmissione» di IP-TRX-CTRL).

**Preparare il server (una volta).**
1. Sul PC della radio installa IP-TRX-CTRL (versione 0.3.6 o successiva; provata la 0.5.4) e impostalo come **server** con radio e audio.
2. In **Impostazioni › PORTE APERTE SUL ROUTER** scegli due porte fisse, **Controllo** (TCP) e **Audio** (TCP e UDP), e premi **Usa queste porte**. Senza porte fisse il server ne sceglie di nuove a ogni avvio e YA-CONTEST non le saprebbe.
3. Da fuori casa: inoltra le due porte sul router della stazione verso il PC del server (o usa una VPN). In rete locale non serve nulla.

**Collegare YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento**: «IP-TRX-CTRL (server remoto)».
2. Linguetta **IP-TRX-CTRL**: indirizzo del server (IP, nome o indirizzo VPN), porta di controllo e porta audio.
3. **Abbinamento**, una volta sola: sul server apri «Abbina un nuovo client» e scrivi in YA-CONTEST il **numero di 10 cifre** (vale 10 minuti), poi **Abbina**. In alternativa il **codice fisso di 12 cifre** del server, se è attivo (i client abbinati così di solito partono in **solo ascolto**: si abilitano sul server). Confronta l'impronta mostrata (es. «BA7E 5C3B AB82 5F24») con quella del server, poi **OK**.
4. Scegli le cuffie e il microfono del PC e il **Flusso a banda larga**.

Il ritrovo automatico del server sui broker MQTT, il ciclo delle porte e l'UPnP del client grafico di IP-TRX-CTRL in YA-CONTEST non ci sono: indirizzo e porte si scrivono a mano.

**Flusso a banda larga: Automatico / Sempre / Mai.** Comandi e audio in cuffia passano sempre; il panadapter (e un audio verso la radio un po' migliore, Opus 24 invece di 16 kbit/s) solo se la linea regge.
- **Automatico** (consigliato): ogni 2 secondi il programma misura ritardo (ping), jitter e perdita dell'audio e quanta parte dell'audio atteso arriva. Se per due misure di fila la perdita supera il 3 %, il jitter i 40 ms, il ritardo i 400 ms o arriva meno dell'85 % dell'audio, la banda larga si **sospende**: restano solo comandi e audio in cuffia. Torna dopo 10 secondi di linea buona (perdita sotto l'1 %, jitter sotto 20 ms, ritardo sotto 250 ms); ogni nuova sospensione raddoppia l'attesa (fino a 2 minuti), così il panadapter non va e viene. Sono le stesse soglie di IP-TRX-CTRL 0.6.0.
- **Sempre**: il panadapter passa anche con linea cattiva (può togliere banda all'audio).
- **Mai**: solo comandi e audio in cuffia (linee mobili lente, a consumo).

Nella **barra in basso** compare «Remoto: banda larga» oppure «Remoto: solo comandi e audio» (evidenziato), con le misure nel suggerimento; nel panadapter, finché non arriva lo spettro, il motivo («banda larga sospesa, collegamento instabile»).

**Altri client.** Un server IP-TRX-CTRL lascia trasmettere un operatore per volta. Se c'è già qualcuno, YA-CONTEST riceve «server occupato» e riprova da solo ogni 30 secondi, oppure entra in **solo ascolto** (audio e radio, niente trasmissione). Se alla radio trasmette l'operatore locale, il server blocca la trasmissione remota per qualche minuto e lo dice.

**Sicurezza.**
- Tutto il traffico (comandi, audio, spettro) è cifrato con **AES-256-GCM**; ogni sessione ha chiavi nuove (scambio ECDH P-256 autenticato con la chiave dell'abbinamento: chi rubasse la chiave non potrebbe decifrare le sessioni registrate prima).
- La **chiave dell'abbinamento** sta nelle impostazioni di YA-CONTEST (impostazioni.json e le sue copie `.buona` e `.illeggibile`) come le password delle radio e dei servizi: non dare quei file ad altri. Per togliere l'accesso: sul server «togli l'accesso» a quel client, in YA-CONTEST «Dimentica».
- Numeri e chiavi non vanno mai nei registri: in `diagnosi/remoto.log` ci sono solo stati e misure della linea.
- Il **codice fisso** del server è comodo ma meno sicuro del numero temporaneo: dallo solo a persone fidate. Il server sospende gli abbinamenti dopo troppi codici sbagliati.
- Le porte del server aperte su internet accettano solo client abbinati; con una VPN non serve aprirle.
- Il CW e il PTT li decide sempre il server: tempo massimo di trasmissione, protezione ROS (trasmissione bloccata con ROS alto, sblocco dal server), operatore locale con la precedenza.

### SDRplay in ricezione CW e diversity

Come in NBMODES-IC8TEM, un ricevitore SDRplay (RSP1A, RSPdx, RSPduo…) può affiancare la radio nella ricezione del CW. Serve l'API di SDRplay, che si installa dal sito di SDRplay: non è inclusa in YA-CONTEST. Si accende in **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW**, con il decodificatore CW acceso.

- L'SDR segue la frequenza della radio da solo. Il suo centro sta 25 kHz a lato del segnale, così il disturbo al centro non lo copre.
- **LO lock** (di serie acceso, come il pulsante LO LOCK di SDRuno): il centro (LO) dell'SDR resta fermo e si sposta solo il canale; si ricentra solo quando la frequenza esce dalla banda ricevuta. Spento: si ricentra anche quando il segnale si avvicina al centro.
- Dall'IQ si ricava il canale CW, con il filtro largo come quello della radio e alla stessa nota (pitch).
- **Diversity** accesa: radio e SDR lavorano insieme. Il programma misura di continuo il ritardo fra i due (scheda audio contro USB) e lo compensa; ogni 10 ms il decodificatore ascolta il ricevitore con il segnale migliore, e cambia in meno di un quinto di secondo quando uno dei due va in evanescenza. Nella riga del CW si vede chi sta ricevendo, il rapporto segnale/rumore dei due e il ritardo.
- Diversity spenta: il decodificatore ascolta solo l'SDR.

> NOTA: La diversity lavora con l'audio della radio dalla scheda audio. Con le radio in rete (audio LAN) si può usare l'SDR da solo.

**TCI ed ExtIO.** Le sorgenti I/Q del panadapter e degli skimmer sono quattro: SDRplay, IC-7610 (sotto), TCI ed ExtIO. Si scelgono in **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q**.

- **TCI (SunSDR e compatibili)**: l'I/Q arriva da ExpertSDR via rete, senza altri programmi. Abilita il TCI in ExpertSDR, controlla **Indirizzo TCI**, poi scegli **TCI: ricevitore** (0 = il primo) e **TCI: larghezza dell'I/Q** (48, 96, 192 o 384 kHz). Il centro dello spettro è quello di ExpertSDR; YA-CONTEST lo sposta solo se la frequenza della radio esce dalla banda ricevuta. Se il collegamento cade riprova da solo.
- **ExtIO (DLL di Winrad/HDSDR, solo Windows)**: scrivi in **ExtIO: DLL del ricevitore** il percorso della DLL data dal costruttore, a 32 o a 64 bit. La DLL non è inclusa in YA-CONTEST e gira in un programma separato: se si blocca, il log continua. **ExtIO: finestra della DLL** mostra i suoi comandi (guadagno, antenna, campionamento); le sue impostazioni si ricordano per la volta dopo.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** apre una finestra a parte (si può spostare su un altro schermo) con lo spettro (sopra) e la cascata (sotto) di tutta la banda ricevuta dall'SDR (192 kHz di serie), anche fuori dal CW: se l'SDR non è già acceso, si accende per il panadapter. La finestra si apre solo quando la scegli tu: se la sorgente scelta manca usa lo spettro della radio o, se non c'è, il suo audio.

- la scala in alto è nella frequenza vera, anche con i transverter (della radio o dell'SDR);
- la **linea arancione** è la frequenza della radio; sotto il mouse una linea tratteggiata dice la frequenza del punto;
- **clic** su un segnale: la radio va su quella frequenza (con il transverter della radio, sulla IF giusta);
- **zoom**: il menu della larghezza (**tutto**, 100, 50, 20, 10, 5 o **3 kHz**) stringe lo spettro intorno alla frequenza della radio; anche con **+ / −** o **Ctrl + rotella**. Sotto i 30 kHz circa, con un SDR o con l'I/Q dell'IC-7610, lo spettro si ricalcola più fine e due stazioni CW a 50 Hz si vedono separate; con lo spettro ricevuto già fatto dalla radio si ingrandisce solo il disegno. La vista segue la radio e la larghezza scelta resta;
- **rotella**: dinamica della scala (da 20 a 100 dB); **Maiusc + rotella**: livello di base;
- con **LO lock** acceso la finestra resta ferma mentre la radio si sposta dentro la banda ricevuta; si sposta solo quando la frequenza esce dai bordi.

**Split dal panadapter.** **Tasto destro** su un punto dello spettro: la radio trasmette su quella frequenza e resta in ricezione dove si trova (split con il VFO B, via Hamlib o rigctld). La frequenza di trasmissione è la **linea rossa tratteggiata** (con «TX» e la frequenza in basso e nella barra in alto). Per spegnere lo split: **tasto destro sulla linea rossa** oppure il pulsante **Split off**. Se la trasmissione nei segmenti dei beacon è bloccata (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon**), lo split in quei segmenti viene rifiutato con un avviso; in split il blocco dei beacon controlla la frequenza di trasmissione, non quella di ricezione. Niente split durante la trasmissione.

**Spot sullo spettro.** Gli spot del cluster compaiono sopra lo spettro alla loro frequenza, come nella band map: nominativo in colore secondo lo stato (moltiplicatore, doppio barrato, nuovo), etichette disposte su più righe per non sovrapporsi (quelle che non trovano posto restano un trattino sulla frequenza). **Clic sul nominativo** = QSY, nominativo nel campo e S&P, come nella band map; il mouse sopra l'etichetta dice chi l'ha spottata e il commento. La casella **Spot** nella barra le nasconde.

**Contest VHF: chat ON4KST e cluster.** Con il modulo **YA-CONTEST-VHF** aperto e collegato alla chat ON4KST, i messaggi che contengono una frequenza della banda del contest («QRV 144.300», «cq 144,050 cw», «144300», anche l'abbreviazione «.370» che vale nella banda attuale) arrivano al panadapter: la stazione compare sullo spettro con l'etichetta **viola** e un riquadro. Nei contest VHF (bande da 50 MHz in su) a destra c'è una **colonna** con i messaggi ON4KST con frequenza (segnati KST) e gli spot del cluster della banda, i più recenti in alto; un clic su una riga = QSY e nominativo nel campo. La casella **Elenco** la mostra o la nasconde. Se non vuoi che il testo della chat sposti le stazioni, nelle impostazioni del modulo VHF spegni **Riconosci le frequenze annunciate nei messaggi**.

**Velocità, media e colori.** Nella barra del panadapter, e in **Impostazioni › Radio, keyer e audio… › Panadapter**:

- **righe/s**: velocità della cascata (da 2 a 40 righe al secondo);
- **media**: media dello spettro su circa N righe (1 = nessuna): una linea più calma fa vedere meglio i segnali deboli;
- **colori** della cascata: **blu notte** (di serie) e **NBMODES default**, le stesse di NBMODES-IC8TEM, poi classica, fuoco, grigi, fosforo, arcobaleno; la linea dello spettro è verde come in NBMODES-IC8TEM.
- **scala fissa** (non si adatta da sola): il **livello di base** (dB) è il colore più scuro della cascata e il fondo dello spettro, la **dinamica** (dB) va dal livello di base al colore più chiaro. **base − / base +** (o **Maiusc + rotella**) spostano il livello di base, la **rotella** cambia la dinamica; **base = rumore** mette una volta il livello di base appena sotto il rumore di adesso, poi resta fisso. La casella **Auto** (di serie spenta) fa seguire il rumore al livello di base. Livello e dinamica restano salvati.

All'apertura la cascata si riempie dall'alto: sotto c'è il colore più basso della tavolozza finché la storia non arriva in fondo. Con la casella **Sempre visibile** il panadapter si riapre da solo con il programma, nello stesso posto, e resta sopra la finestra principale. **Visualizza › Log sopra e spettro sotto** sistema le due finestre una sopra l'altra su tutto lo schermo (serve uno schermo alto almeno 1000 punti).

**Skimmer CW.** In HF e in VHF, nei contest che hanno il CW e con tutte e quattro le sorgenti I/Q, finché l'SDR riceve (panadapter aperto o ricezione CW dall'SDR), YA-CONTEST decodifica da solo il CW di tutta la banda ricevuta: trova le portanti strette sopra il rumore (le più forti per prime, fino a 24 insieme di serie), decodifica ognuna con il decodificatore classico e ne ricava i nominativi. **In VHF non serve che chiami CQ:** si segnalano anche i nominativi letti dentro un collegamento, anche se con l'antenna girata altrove ne senti uno solo. Così puoi girare l'antenna e provare a lavorarne uno. In HF chi risponde a un'altra stazione non entra nella band map. La scelta è in **Filtri › Skimmer: anche chi è in QSO** (capitolo 11). Chi chiama ha il rombo **pieno** e la scritta «CQ»; chi è in collegamento ha il rombo **vuoto** e «in QSO» (non si sa sempre chi dei due sta trasmettendo: «IK1ABC 599012» lo dice il corrispondente di IK1ABC). Ogni nominativo viene **verificato**: se è conosciuto (MASTER.SCP, archivi dei locatori, log, band map, chat ON4KST) entra subito; se è sconosciuto entra solo se è stato letto due volte o chiama CQ, e porta il «?» finché non lo si risente per più di un minuto. Le copie sbagliate di una stazione già verificata sulla stessa frequenza si scartano. Il locatore trasmesso subito dopo va accanto (SKM JN45). Gli spot dello skimmer hanno un **rombo azzurro** (pieno o vuoto) davanti al nominativo e «SKM» con la velocità a destra; nel panadapter l'etichetta ha un riquadro tratteggiato e nella colonna laterale la sigla SKM. La frequenza è quella vera della portante (con i transverter). I nominativi che finiscono in **/B** sono **beacon**, e lo sono anche tutte le decodifiche nei segmenti dei beacon (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): in **ambra**, in corsivo, con la scritta «beacon»; non sono né nuovi né moltiplicatori, Ctrl+Su/Giù li salta e il clic porta solo la radio ad ascoltarli, senza nominativo nel campo. Lo stesso vale per i beacon che arrivano dal cluster: si riconoscono da /B, dal segmento o dalla parola «beacon» nel commento. Se è spento, **si accende da solo** quando sullo spettro si vedono segnali CW (**Skimmer CW da solo** nelle impostazioni); se lo spegni a mano resta spento fino al prossimo avvio. La casella **Skimmer CW** nella barra del panadapter lo accende o lo spegne (accanto: canali aperti e nominativi trovati); in **Impostazioni › Radio, keyer e audio… › Panadapter** ci sono anche il numero di **canali** e l'**SNR minimo** (10 dB di serie, misurato nel canale di circa 100 Hz). La decodifica regge bene i segnali da circa 6 dB sopra il rumore in 500 Hz; sotto, o con QSB forte e manipolazione a mano irregolare, può perdere caratteri o sbagliarli: un nominativo con «?» nella band map è forse sbagliato (non è nel MASTER.SCP ma uno simile sì).

**Voci in SSB.** Con il panadapter aperto, nei contest che hanno la SSB, il programma riconosce dallo spettro dove qualcuno parla, senza ascoltare la voce, e mette **SSB?** sulla band map a quella frequenza. Se l'ingombro arriva a 1500 Hz la frequenza è assegnata alla SSB: il segno diventa **SSB**, con la larghezza accanto, e sullo spettro si vede il tratto occupato. Un clic (o Ctrl+Su/Giù) porta la radio lì, senza scrivere nulla nel campo. Il segno non dice chi è. Entro 500 Hz da una stazione già collegata in S&P e vista da meno di mezz'ora diventa grigio, «forse IK2ABC»: Ctrl+Su/Giù lo salta, un clic ci va lo stesso, perché può essere un'altra. Il grigio si spegne dal menu **Filtri**. Svanisce 20 secondi dopo l'ultima voce e torna se qualcuno riparla. Si spegne da **Filtri › Segnala le voci viste sul panadapter (SSB?)**; i secondi si cambiano in **Impostazioni › Rete… › Band map**. Servono segnali di circa 6–10 dB sopra il rumore e uno spettro largo almeno 12 kHz; la frequenza è giusta entro circa 100–200 Hz. Funziona anche dal panadapter del modulo VHF.

**Skimmer RTTY.** Con le stesse quattro sorgenti, nei contest che hanno la RTTY, trova le coppie di toni a 170 Hz e decodifica fino a 8 stazioni insieme a 45,45 Bd. I nominativi vanno nella band map con le stesse regole dello skimmer CW e il commento «RTTY». La frequenza dello spot è quella del **mark**: con un clic la radio va al posto giusto sia in FSK sia in AFSK su LSB. Ha il suo interruttore, separato da quello del CW: la casella **Skimmer RTTY**, nella barra del panadapter o nelle impostazioni.

**Spettro della radio con Kenwood e Yaesu.** Con la sorgente «Spettro della radio» il panadapter mostra lo scopio della radio anche con questi modelli. Il CAT continua a funzionare come prima.

- **Kenwood TS-890S e TS-990S in rete**: basta il collegamento LAN. È la strada più veloce.
- **Kenwood TS-890S e TS-990S via USB**: servono la porta condivisa (ponte interno) e 115200 baud, nella radio e nelle impostazioni. Il TS-890S manda circa una riga al secondo: va bene per guardare la banda, non per lo skimmer. Sulla radio lo spettro dev'essere acceso; sul TS-890S spegni EXPAND.
- **Yaesu FT-710**: lo spettro esce dallo stesso cavo USB, ma servono le librerie **D2XX** e **LibFT4222** di FTDI. Le scarichi dal sito FTDI (non sono incluse in YA-CONTEST) e scrivi la cartella in **Yaesu FT-710: librerie FTDI**. Nella radio metti **SCU-LAN10** su ON (OPERATION SETTING › GENERAL), spegnila, riaccendila, poi stacca e riattacca il cavo USB. Arrivano circa 11 righe al secondo.
- **Yaesu FTDX10 e FTDX101**: sul cavo USB lo spettro non esce. Serve un adattatore sulla presa ACC posteriore, come quello del progetto Yaesu_ACC_Spectrum di MM5AGM. Scegli la sua porta in **Yaesu: porta dell'adattatore**: è diversa da quella del CAT. Arrivano 25 righe al secondo; dell'FTDX101 si vede il ricevitore Main.
- **Yaesu FTX-1 e FT-991**, **Kenwood TS-590**: non mandano lo spettro al PC. Il box di rete SCU-LAN10 non è gestito.

> ATTENZIONE: queste sorgenti sono state provate con radio simulate e, per Yaesu, con registrazioni di radio vere, non ancora con una radio collegata. Controlla che un segnale di frequenza nota cada al posto giusto.

**Skimmer CW dallo scopio (beta).** Per le radio che mostrano lo spettro ma non lo fanno ascoltare, come l'IC-7300. Senza SDR, legge il CW dalle righe dello scopio: Icom con lo scopio via USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom in rete, IP-TRX-CTRL oppure le radio Kenwood e Yaesu elencate qui sopra. Scegli la sorgente «Spettro della radio»: lo skimmer si accende da solo quando lo spettro è più largo di 3 kHz, e si spegne con la casella **Skimmer CW dallo scopio (beta)**. Con le Icom via USB servono la porta condivisa (ponte interno), 115200 baud e nella radio **CI-V USB Port** su «Unlink from [REMOTE]». Con DeepCW la velocità massima leggibile è circa una parola al minuto per ogni riga al secondo (con 25 righe, circa 25 parole al minuto); col decodificatore classico, l'unico su Windows 7, circa la metà. Accanto alla casella ci sono le righe al secondo che arrivano e la velocità massima.

**SDR sulla presa IF della radio.** Alcune radio hanno un'uscita IF per un SDR: l'Elecraft K3 a 8215 kHz. Scegli come sorgente SDRplay o ExtIO, spunta **SDR sulla presa IF della radio** e scrivi la frequenza in **IF della radio (kHz)**. L'SDR resta fermo sulla IF anche quando fai QSY: è il programma a calcolare le frequenze vere. Un clic sullo spettro sposta la radio della differenza giusta, e gli spot degli skimmer hanno la frequenza vera di trasmissione delle stazioni.

- **Verso dello spettro sulla IF**: se una stazione più in alto della radio si vede sotto, scegli il verso opposto;
- **Tara qui**: la radio sposta un po' la IF con il modo e con il filtro. Sintonizza bene una stazione forte (in SSB e RTTY una portante, a battimento zero) e premi **Tara qui** nella barra del panadapter: il programma misura la differenza e la salva per quel modo. Le correzioni si possono anche scrivere a mano nelle impostazioni.

**IF 12 kHz delle Icom (beta).** IC-7300, IC-7300MK2, IC-705 e IC-9700 possono mandare sul cavo USB una IF a 12 kHz al posto dell'audio. Con la sorgente «IF 12 kHz di una Icom sul cavo USB» si vedono e si decodificano circa 10 kHz intorno alla radio. Questa uscita viene dopo il filtro, che in CW è stretto: perciò la radio riceve in **AM** e torna in **CW** a ogni messaggio, poi di nuovo in AM. Il messaggio parte quindi con un piccolo ritardo. Il CW si ascolta dalle cuffie del PC, non dalla radio. Uscendo dal CW o chiudendo il panadapter la radio torna com'era.

**La IF si accende e si spegne col modo.** Quando passi in CW il programma legge dalla radio se l'uscita USB è già su IF e la cambia solo se serve. Quando esci dal CW la rimette su audio (AF) e controlla che la radio l'abbia fatto. Tornando in CW la IF si riaccende da sola. Se il programma si era chiuso male e la radio è rimasta in AM, al riavvio la rimette in CW e lo dice. Con **Icom IF 12 kHz: anche in RTTY (beta)** tutto questo vale anche per la RTTY.

**Chi ti chiama in split.** In HF, in RUN e con lo split acceso, la colonna **Elenco** del panadapter mostra chi ti chiama: nominativo, frequenza e forza. Prima vengono i moltiplicatori e i nuovi; i già lavorati sono in grigio, in fondo. Con un clic l'ascolto va lì e il nominativo entra nel campo; la trasmissione resta dov'è. Lo skimmer dev'essere acceso.

**Audio della radio.** Mostra solo i circa 3 kHz del filtro. È il ripiego quando manca tutto il resto; lì lavora lo skimmer audio (capitolo 7).

**Se la sorgente scelta manca o si ferma** il panadapter passa da solo al ripiego. Quando la sorgente torna, il programma avvisa e ferma il panadapter: premi **Riapri con…** nella barra quando ti fa comodo.

> ATTENZIONE: la presa IF e la IF a 12 kHz sono state provate solo con segnali e radio simulati. Alla prima prova controlla che una stazione di frequenza nota cada al posto giusto.

Chiudendo la finestra l'SDR si spegne, se non serve al CW.

### IC-7610: I/Q dalla porta USB 3 per panadapter e skimmer

L'IC-7610 ha sul retro una presa **USB 3** che manda l'I/Q del ricevitore: 1,92 milioni di campioni al secondo, cioè circa **±960 kHz** intorno alla frequenza della radio. YA-CONTEST la può usare al posto di un SDRplay come sorgente del **panadapter** e degli **skimmer CW e RTTY**: stesso spettro, cascata, etichette degli spot, clic = QSY, tasto destro = split, zoom. In HF si vede quasi una banda intera; in VHF, con la radio sulla IF di un transverter, la scala mostra le frequenze vere (144 MHz, non 28 MHz) grazie al transverter della radio (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**). Gli skimmer con l'IC-7610 lavorano su circa ±200 kHz intorno alla frequenza della radio (il loro I/Q è ridotto a 480 kS/s per non pesare sul PC). Il canale CW in diversity resta solo dell'SDRplay.

**Cosa serve.**

- Il **driver D3XX di FTDI** (la presa USB 3 dell'IC-7610 è un chip FTDI FT60x, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Lo installa l'utente dal sito FTDI (pagina «D3XX drivers»): su Windows FTD3XX.dll, su Linux libftd3xx.so, su macOS libftd3xx.dylib. **Non è incluso in YA-CONTEST** e il programma lo carica solo se c'è; senza, il panadapter IC-7610 dice che manca e il resto del programma funziona come sempre. Icom distribuisce il driver anche nel suo pacchetto I/Q per HDSDR (da verificare con la versione installata).
- Un **buon cavo USB 3** collegato **direttamente** al PC, senza hub. Se il dispositivo sparisce dopo un po', ricollega il cavo o spegni e riaccendi la radio.
- Il CAT della radio collegato come sempre (USB 2, LAN o COM): il centro dello spettro è la frequenza letta via CAT.
- Nessun altro programma (HDSDR o simili) deve tenere aperta la porta I/Q nello stesso momento.

**Impostazioni** (**Impostazioni › Radio, keyer e audio… › Panadapter**):

- **Sorgente I/Q**: scegli **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX**: vuoto = cerca la libreria nei percorsi standard; altrimenti il file (es. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) o la cartella che la contiene. Accanto c'è scritto se la libreria è stata trovata;
- **IC-7610: spostamento del centro (Hz)** e **IC-7610: spettro invertito**: vedi sotto.

All'apertura del panadapter YA-CONTEST apre la presa USB 3, accende l'uscita I/Q della radio (comando CI-V 1A 0B 01) e la spegne sempre alla chiusura (1A 0B 00), anche quando si esce dal programma. Se la radio non c'è o il cavo si stacca, il panadapter lo scrive e riprova da solo ogni 3 secondi. Quando la radio cambia frequenza il centro dello spettro la segue e la cascata scorre di lato invece di ripartire.

**Da verificare alla prima prova con la radio.** Due cose non si sono potute provare senza un IC-7610:

1. **Dove sta il centro.** YA-CONTEST considera centro dell'I/Q la frequenza della radio letta via CAT (VFO MAIN). Sintonizza un segnale noto (un beacon, una portante del calibratore, una stazione in CW a battimento zero) e guarda se la linea arancione della radio cade sul segnale. Se il segnale appare spostato di una quantità fissa, scrivi la differenza in **spostamento del centro (Hz)** (positiva se il centro dell'I/Q è sopra la frequenza della radio). Controlla anche se l'I/Q segue il ricevitore MAIN o il SUB e la frequenza mostrata dalla radio (ad esempio in CW o con il RIT); se segue il SUB, tieni la frequenza di lavoro sul MAIN.
2. **Spettro invertito.** Alza la frequenza della radio di qualche kHz: i segnali sullo spettro devono spostarsi verso sinistra. Oppure metti la radio qualche kHz sotto un segnale noto: deve comparire a destra della linea arancione. Se è al contrario, spunta **spettro invertito**.

**Linux: permessi sul dispositivo USB.** Senza permessi l'IC-7610 compare ma non si apre (il panadapter lo dice). Crea come amministratore il file `/etc/udev/rules.d/60-ic7610.rules` con una riga che dà l'accesso al gruppo del tuo utente, non a tutti (niente `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Poi `sudo udevadm control --reload-rules && sudo udevadm trigger`, controlla di essere nel gruppo (`groups`; se manca: `sudo usermod -aG plugdev $USER` e nuovo accesso) e ricollega il cavo. Al posto di `plugdev` puoi usare un gruppo apposta a cui appartiene solo il tuo utente.

> NOTA: Il protocollo della presa USB 3 (comandi CI-V sul tubo 0x02, risposte sullo 0x82, I/Q a 16 bit sullo 0x84) è quello documentato da ic7610ftdi di Christoph Berg DF7CB (licenza MIT). Con YA_FAKE_IC7610=1 nell'ambiente il panadapter IC-7610 usa una radio simulata, per provare l'interfaccia senza radio.

### Transverter

In **Impostazioni › Radio, keyer e audio… › Transverter**:

- **Tabella per banda…**: dice su quali bande la radio lavora col transverter, e con quale oscillatore (qui sotto). La radio lavora sulla frequenza intermedia (es. 28 MHz) e il transverter porta in banda (es. 144 MHz con oscillatore a 116 MHz). Il programma mostra, registra e manda al cluster la frequenza vera; quando cambi frequenza (bandmap, campo nominativo, macro) alla radio arriva la frequenza intermedia giusta.
- **SDR sulla IF della radio** (di serie acceso): l'SDR collegato sulla frequenza intermedia del transverter della radio fa la stessa sottrazione, RF − oscillatore: con 144,350 MHz e oscillatore 116 MHz l'SDR va a 28,350 MHz, non a 144,350.
- **Sull'SDR**: un SDR che riceve dietro un suo transverter (ha la precedenza sulla casella sopra).
- **Oscillatore sopra**: per i transverter in cui la frequenza vera è oscillatore meno IF. Nella tabella per banda è la casella **sopra**.

### Tabella per banda: transverter, amplificatore e PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** ha una riga per ogni banda. Cambiando banda vale da sola la riga giusta. Una banda che non tocchi lavora come sempre: radio diretta, amplificatore e tempi del PTT generali.

| Colonna | Cosa fa |
|---|---|
| Radio | diretta, oppure col transverter |
| Oscillatore (MHz) | l'oscillatore del transverter di quella banda (es. 116 per i 144 MHz da 28 MHz) |
| sopra | l'oscillatore sta sopra: la frequenza vera è oscillatore meno IF |
| ampli | tolta = su quella banda l'amplificatore non lavora |
| W max | potenza massima dalla radio: un promemoria quando arrivi sulla banda, dal programma o dal pannello della radio, e al collegamento. Il programma non la regola |
| ritardo PTT (ms), coda PTT (ms) | vuoti = quelli generali |
| preampl. sul palo | il PTT resta chiuso almeno per il **Ritardo minimo col preamplificatore** prima del segnale |

Il **Ritardo minimo col preamplificatore** è in alto nella stessa finestra: 200 ms di serie, da 50 a 1000. Vale per CW, voce, RTTY e digitali. Se con quell'oscillatore la radio dovrebbe andare su una frequenza impossibile, il programma lo dice, non trasmette e non cambia niente: frequenza, modo e nominativo restano quelli di prima. Vale anche per spot, sked e QSO «Da finire».

**Due bande con la stessa frequenza intermedia** (per esempio 432 con oscillatore 404 e 1296 con 1268, tutte e due da 28 MHz): passando dall'una all'altra la radio resta ferma, ma amplificatore e dispositivo SO2R seguono la banda vera. Se l'amplificatore deve andare in STBY, antenne e transverter comandati dal dispositivo SO2R cambiano solo dopo la conferma. Se la conferma non arriva leggi «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere».

### Beacon

In **Impostazioni › Radio, keyer e audio…** la casella **Beacon** (di serie accesa) blocca la trasmissione nei segmenti dei beacon: 144,400–144,500, 432,400–432,490 e 1296,800–1296,994 MHz (frequenza vera, anche con il transverter). Ci si può andare ad ascoltare per collaudare la frequenza; se si prova a trasmettere (macro, CW, voce, TUNE) compare un avviso e la radio non va in trasmissione.

### PTT e ritardi

| PTT | Come |
|---|---|
| cat | comando CAT alla radio |
| dtr / rts | linea della **Porta PTT**; vuota = la porta del CW se il CW è su DTR/RTS (es. DTR = CW, RTS = PTT), altrimenti la porta del CAT |
| vox | nessun comando dal programma |

| Ritardo | Di serie | Cosa fa |
|---|---|---|
| Ritardo PTT → CW | 50 ms | attesa tra PTT e primo segno CW (radio e relè dell'ampli) |
| Ritardo PTT → RTTY | 150 ms | nota del mark (AFSK) o PTT chiuso sul mark (FSK) prima del primo carattere |
| Ritardo PTT → voce | 100 ms | nella finestra delle macro; si conta la parte che il PTT non ha già atteso |
| Coda del PTT | 30 ms | il PTT resta chiuso dopo la fine del messaggio |

Ritardo e coda si possono cambiare banda per banda nella **Tabella per banda…**; dove c'è il preamplificatore sul palo il ritardo non scende sotto il minimo scelto.

**PTT non rilasciato.** La radiofrequenza nel cavo USB, o il CAT che cade mentre trasmetti, può lasciare la radio in trasmissione. Se il programma chiede di tornare in ricezione e non ha conferma, accanto alla frequenza compare in rosso **«PTT non rilasciato: controlla la radio»** e il comando si ripete ogni secondo finché la radio risponde; **Esc** ritenta subito. La scritta sparisce da sola. Se succede spesso, metti ferriti sui cavi.

**Tempo massimo di trasmissione** (di serie 120 secondi, capitolo 15): se un messaggio o il PTT comandato dal programma resta in aria di più, la trasmissione si ferma, CQ automatico compreso; un avviso arriva 10 secondi prima. Il conto riparte a ogni messaggio e a ogni carattere scritto in diretta. Il microfono e il tasto della radio non si toccano.

**Guardiano.** Insieme al programma parte un secondo processo YA-CONTEST, senza finestra. Se il programma cade o viene chiuso a forza mentre trasmette, il guardiano riporta subito la radio in ricezione; se il programma resta bloccato, lo fa dopo 5 secondi. In ricezione non fa niente, e si chiude col programma. Con una porta seriale e il programma bloccato del tutto può agire solo dopo che lo chiudi da Gestione attività. Con IP-TRX-CTRL ci pensa il server.

> ATTENZIONE: Queste protezioni non sono state provate con radio vere, e non possono niente se la radio non ascolta più il PC: tieni a portata di mano l'interruttore della radio o dell'amplificatore.

### TUNE

Il pulsante **TUNE** trasmette una portante per i secondi di **TUNE (secondi)** (di serie 5, da 1 a 60). Ripremi TUNE, o Esc, per fermare. Durante un messaggio TUNE non parte; una macro CW su DTR/RTS premuta durante il TUNE parte alla fine.

| Modo | Cosa trasmette |
|---|---|
| CW, SSB | la radio passa in CW col tasto giù; col keyer audio una nota continua al pitch del CW, la radio resta in SSB |
| CW via CAT soltanto | portante fissa in RTTY, sul mark, col PTT |
| RTTY | in AFSK la sola nota del mark; in FSK il PTT chiuso con la linea a riposo sul mark |

A fine accordatura la radio torna nel modo di prima.

### Amplificatori

Sezione **Amplificatore** della finestra della radio:

| Modello | Collegamento |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM serie S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, o rete |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, o rete |
| FlexRadio PowerGenius XL | rete |

Lo stato compare nella barra in basso: OPER/STBY/TX, banda, potenza, ROS, temperatura e un eventuale guasto (con ⚠, in colore d'allarme). **Clic** sullo stato: OPER/STBY. **Ctrl+clic**: reset degli allarmi. Con **Banda automatica** l'ampli segue la banda della radio, mai durante la trasmissione. Con un SPE Expert il **tasto destro** apre il suo pannello.

**Pannello SPE Expert** (Impostazioni › Pannello SPE Expert…): OPER, STBY, TUNE, antenna, ingresso, potenza L/M/H, luce del display, spegnimento, e gli strumenti: potenza, ROS d'antenna e prima dell'ATU, tensione, corrente, temperature. In trasmissione valgono solo STBY e luce; TUNE solo in STBY. Se l'ampli non mostra l'effetto di un tasto il programma lo dice e non lo ripete: guarda il display. Col Taurus 1.0K ci sono solo OPER/STBY, luce e strumenti. Si toglie con **Pannello SPE Expert** nella sezione Amplificatore.

**Accendi…** accende l'Expert dal PC col solo cavo USB, dopo una conferma. Non per rete, non con la RS-232, non con l'Expert 1K-FA né col Taurus 1.0K.

> ATTENZIONE: L'accensione dal PC non è mai stata provata su un amplificatore vero.

> ATTENZIONE: I protocolli degli amplificatori sono stati provati con simulatori costruiti sui documenti ufficiali, non su un amplificatore vero. Dettagli in `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Bande dell'amplificatore

L'amplificatore lavora solo sulle bande **ammesse**: quelle che il modello copre, meno quelle che escludi tu in **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (per esempio i 6 m senza antenna, o i 60 m se non vuoi l'ampli lì: sull'Italab i 60 m passano dal filtro dei 40 ed è una tua scelta). Anche una banda senza la spunta **ampli** nella **Tabella per banda…** è esclusa.

| Modello | Bande coperte |
|---|---|
| ACOM serie S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, 60 m compresi |
| ACOM 2000A | 160–10 m, senza 60 e 6 m |
| PowerGenius XL | 160–6 m, senza 60 m |

Quando la radio va su una banda non ammessa, secondo **Fuori dalle bande ammesse**:

- **STBY automatico** (di serie): l'ampli va in STBY e si trasmette senza; nessun comando di banda verso quella banda. Prima di ogni trasmissione del programma (CW, RTTY, voce, tastiera CW) il programma aspetta che l'ampli confermi lo STBY: se non lo conferma entro un secondo, non trasmette. Anche su una banda ammessa aspetta fino a un secondo che l'ampli confermi la banda: se non la conferma lo mette in STBY e trasmette con la sola radio.
- **Blocca la trasmissione del programma**: niente PTT finché non torni su una banda ammessa.
- **Solo avviso**.

Con **Rimetti OPER** l'ampli torna in OPER da solo al ritorno su una banda ammessa, ma solo se lo STBY l'aveva messo il programma, senza allarmi e dopo che l'ampli ha confermato la banda giusta. Mai comandi di banda, STBY o OPER mentre si trasmette. Un cambio di banda o uno STBY chiesto mentre si trasmette parte appena si torna in ricezione.

Le bande del contest **non bloccano mai** l'amplificatore: fuori contest si lavora anche per i diplomi, WARC e 60 m compresi. Con **Avvisa quando la banda non è del contest aperto** compare solo un avviso.

> ATTENZIONE: Il programma controlla solo le trasmissioni che passano da lui. PTT a pedale, VOX o tasto collegato alla radio, e gli amplificatori che seguono la radio da soli (CAT, BCD, Flex), sfuggono al controllo: il programma può solo mettere l'ampli in STBY. Dopo un cambio di banda aspetta di leggere STBY prima di premere il PTT. Per un blocco sicuro serve l'hardware (per esempio la linea INHIBIT del KPA500 e del KPA1500).

#### ACOM 2000A: riscaldamento, alta tensione e «non risponde»

All'accensione le valvole del 2000A si scaldano per **2 minuti e mezzo** (manuale ACOM, par. 4.1; meno se lo riaccendi entro un minuto dallo spegnimento). In questo tempo l'amplificatore resta in STBY e si trasmette solo con la radio.

- Nella barra in basso compare **RISCALDAMENTO 2:13** con il conto alla rovescia. Il conto parte dal messaggio «accensione eseguita» dell'amplificatore, o dall'impulso di accensione mandato dal programma.
- **OPER resta bloccato** finché l'amplificatore non conferma l'alta tensione: messaggio «HV ON», passaggio in OPERATE, oppure misura dell'alta tensione sopra 1000 V. Se il conto arriva a zero senza conferma, la barra mostra **RISCALDAMENTO: attesa alta tensione** e OPER resta bloccato. Il clic su OPER mostra il motivo.
- Se il programma si collega a un 2000A già acceso, l'alta tensione arriva in un paio di secondi dalle misure (coppia «pl» nelle misure di serie). Finché non arriva, la barra mostra **HV non confermata**.
- Dopo lo spegnimento (comando o pulsante del telecomando) compare **RAFFREDDAMENTO** con i minuti passati: le ventole girano finché l'amplificatore non si spegne da solo.

**Amplificatore non risponde: è acceso?** Se l'amplificatore (ACOM S o 2000A) non manda nulla per 5 secondi, compare questo avviso. Se il programma sa accenderlo (linee DTR/RTS, di serie tutte e due), l'avviso ha il pulsante **Accendi**: manda l'impulso sulle linee DTR/RTS della porta (3 secondi per il 2000A, 1 per gli S). Il protocollo del 2000A non ha un comando di accensione: serve il cavo che porta DTR/RTS all'ingresso di accensione. Finché l'amplificatore tace, anche il **clic sullo stato** dell'ampli lo accende invece di fare OPER/STBY. Dopo uno spegnimento comandato l'avviso non compare, ma il clic per accendere resta.

**Messaggi d'errore del 2000A.** L'amplificatore manda gli errori come numero (Exx) e parametro. Né il protocollo né il manuale ufficiale dicono a quale testo corrisponde ogni numero, quindi la barra mostra «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM». Il testo vero è sul display. Sotto, i messaggi della tabella 8-1 del manuale ACOM 2000A (luglio 2020), tradotti, con il rimedio consigliato. Gli avvisi V1–V4 (togli il pilotaggio, pilotaggio troppo alto, dati utente persi, avviso batteria) hanno già il loro nome.

| Messaggio sul display | In italiano | Cosa fare |
|---|---|---|
| ADC - OVERFLOW | convertitore A/D fuori scala | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | guasto dell'unità di controllo d'antenna | controlla il cavo fra la presa INTERFACE e l'unità d'antenna |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | relè d'antenna chiuso (o aperto) quando non dovrebbe | CTR |
| ARC FAULT | scarica (arco) | riprova; controlla cavo, selettore, antenna e terra (contatti allentati, isolamento) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | protezione automatica: pilotaggio tolto | il pilotaggio non è stato tolto entro 10 s da «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | guasto del commutatore di banda | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | guasto o tensione di polarizzazione troppo bassa | SP5; CTR |
| CAT CONNECTION FAULT | guasto del collegamento CAT | controlla il cavo CAT e le impostazioni CAT di amplificatore e radio |
| COVER INTERLOCK OPEN | interruttore di sicurezza del coperchio aperto | controlla il coperchio; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF presente nel momento sbagliato | potenza indotta da un trasmettitore vicino? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | frequenza di pilotaggio fuori gamma | controlla la frequenza della radio; SP5 |
| DRIVE POWER TOO HIGH | pilotaggio troppo alto | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | corrente di griglia schermo / anodica eccessiva | RPA |
| FREQUENCY VIOLATION | frequenza non consentita | serve l'abilitazione del rivenditore per quella banda (licenza) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | aria d'uscita della valvola anteriore / posteriore troppo calda | prese d'aria (dietro) e uscita (sopra le valvole) libere; RPA |
| G1: EXCESSIVE GRID CURRENT | corrente di griglia controllo eccessiva | RPA |
| G2: CURRENT TOO HIGH | corrente di griglia schermo troppo alta | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | guasto del circuito della griglia schermo | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | tensione di griglia schermo troppo alta / bassa | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | corrente / tensione dei filamenti fuori limite | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | filamenti accesi prima dell'inizio del tempo d'attesa | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | alta tensione troppo alta / bassa | RETE |
| HV TOO LOW AT POWER ON | alta tensione troppo bassa all'accensione | controlla il collegamento del trasformatore (manuale ACOM, par. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | corrente di griglia schermo / controllo / anodica presente quando dovrebbe essere zero | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | relè d'ingresso chiuso quando dovrebbe essere aperto | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | guasto del condensatore LOAD / TUNE | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | dati memorizzati persi: controlla la batteria | manuale ACOM, par. 8.2 |
| LOW BATTERY DATA IS IN DANGER | batteria scarica, dati a rischio | manuale ACOM, par. 8.2 |
| LOW AIRFLOW | flusso d'aria insufficiente | prese d'aria libere; RPA |
| LOW GAIN | guadagno basso | RPA; controlla il cavo fra l'uscita della radio e l'ingresso dell'ampli |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | conflitto del microprocessore / guasto del QSK | SP5 (per il QSK anche CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | tensione dei motori troppo alta / bassa | RETE (troppo bassa: controlla anche il trasformatore) |
| REFLECTED POWER TOO HIGH | riflessa troppo alta | controlla cavo, selettore, antenna e terra; regola l'antenna per il ROS minimo o usa un accordatore; prova un'altra antenna; RF indotta da un trasmettitore vicino? |
| REMOVE AND REDUCE DRIVE POWER | togli e riduci il pilotaggio | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF sull'anodo / in griglia quando dovrebbe essere zero | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | tensione di schermo presente prima della fine dell'attesa | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | alimentazione interna fuori limite | RETE |

Abbreviazioni: **SP5** = spegni l'amplificatore per 5 minuti e riprova; **RPA** = riduci il pilotaggio della radio e fai l'AUTO TUNE; **RETE** = controlla la tensione di rete e che corrisponda al cambiatensione; **CTR** = controlla il cavo di comando dalla radio all'ingresso KEY-IN.


### Rotori

Da uno a quattro rotori, in **Impostazioni › Rotori d'antenna…**. Il rotore configurato nelle versioni precedenti diventa da solo il rotore 1. Senza rotori la finestra principale resta com'era.

| Tipo | Collegamento |
|---|---|
| YA-ROT su questo PC | comandi UDP sulla porta 12000 e posizione di ritorno sulla 12001 (in YA-ROT dev'essere attivo l'ascolto «PstRotator») |
| YA-ROT server in rete | protocollo rotctld: porta 4533 per il primo rotore, 4534 per il secondo… |
| Stazione remota (IP-TRX-CTRL) | rotore 1–4 del server, o tutti insieme, sullo stesso collegamento della radio (server 0.6.5 o successivo) |
| Hamlib | modello Hamlib del rotore e porta |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | porta seriale |
| PstRotator | comandi UDP (di serie 127.0.0.1:12000) |
| Formato N1MM | UDP, porta 12040 |

**Per ogni rotore**: nome, colore (lancetta e lobo sulla mappa), **bande servite** (nessuna spunta = tutte), larghezza del lobo, antenna bidirezionale, correzione della lettura, **scostamento** per quando si girano insieme (180 = antenna montata all'indietro), elevazione (se il rotore ce l'ha). La **rampa** fa partire e fermare il rotore piano: 50% della velocità, poi 75%, poi 100%, e il contrario prima di arrivare, con i secondi di ogni tratto a scelta. Funziona con lo Yaesu GS-232B e con rotctld (YA-ROT server): gli altri controllori non hanno un comando di velocità. Il lobo serve per la mappa, per l'avviso «fuori dal fascio» e per la rotazione automatica; da 50 MHz in su, col modulo VHF aperto, vale la larghezza per banda scritta nel modulo.

**Pannello.** Una riga sotto la striscia della radio: a sinistra il rotore comandato (**Tutti** = quelli della banda in uso; cambiando banda si torna su Tutti e nessuna antenna si muove), i gradi da scrivere a mano (con l'elevazione: `120/35`), **±°** (passi di 1, 2, 5 e 10 gradi nei due versi: i clic in fila si sommano), **→ DX**, **LP** (percorso lungo), **⟲** e **⟳** (giro libero) e **STOP**; poi un riquadro per rotore con la rosa, la posizione, la destinazione e, se sono più d'uno, i suoi **→ DX** e **STOP**. Se nessun rotore serve la banda in uso, il pannello lo dice. Si spegne dalla linguetta **Opzioni**. Con il **giro libero** l'antenna gira in quel verso finché non premi STOP, o fino al fine corsa o al bordo di un settore vietato; serve un rotore che dica la sua posizione. Da 50 MHz in su, accanto a STOP, compare l'avviso quando la stazione scritta è fuori dal fascio, oppure la direzione consigliata dal modulo VHF: **Gira** porta l'antenna lì. Con **Vento forte** acceso nelle opzioni (di serie è spento) il programma legge il vento da Open-Meteo ogni quarto d'ora e, oltre la soglia, propone di mettere l'antenna lungo il vento; non la muove da solo. Se il giro d'ascolto del modulo VHF si ferma perché hai girato l'antenna in altro modo, compare **Giro in pausa** con **Riprendi** e **Torna a …°**: l'antenna si muove solo col clic.

| Tasto | Cosa fa |
|---|---|
| Alt+L / Alt+Maiusc+L | gira i rotori della banda verso la stazione nel campo nominativo / percorso lungo |
| Ctrl+Maiusc+B | **ferma tutti i rotori** |

Dopo uno **STOP** il programma dice «fermo» solo quando vede l'antenna ferma. Se lo STOP non arriva lo ripete per due minuti e te lo dice; se l'antenna gira ancora dopo tre STOP, togli corrente al controllore. EasyComm I non ha il comando di STOP.

**Settori vietati.** Si scrivono uno per riga, in gradi e in senso orario, con un nome se vuoi: `120-150 tetto del vicino`. Un secondo intervallo sulla stessa riga, o un nome con dentro due numeri uniti dal trattino (`casa 12-14`), viene rifiutato. Il modo di prima, senza nomi e col punto e virgola (`300-20; 90-110`), va ancora bene. Si vedono in rosso sulle rose e sulla mappa (si tolgono dalla linguetta **Opzioni**), e il giro d'ascolto salta le tappe che ci cadono dentro. Il rotore non ci va e, se è comandato direttamente, sceglie una strada che non li attraversa; se non c'è, non si muove e il programma dice quale settore lo impedisce. Con YA-ROT, PstRotator, il formato N1MM e il server remoto si controlla solo la destinazione, perché la strada la decidono loro.

**Sicurezza.** Se il rotore è comandato ma la posizione non cambia per 10 secondi, oppure gira da più di 120 secondi, il programma lo ferma e avvisa (**Rotore bloccato** e **Giro più lungo**, 0 = controllo spento). Serve un rotore che dica la sua posizione.

Dopo un fermo di sicurezza rotazione automatica, Luna e giro d'ascolto non muovono più quel rotore finché non lo giri tu a mano la prima volta; lo STOP non basta. Il programma lo ricorda: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano».

Se il rotore non parte affatto, il comando può essersi perso: il programma lo ripete due volte, con un avviso, prima di fermarlo. Il tempo totale prima dello stop resta lo stesso.

> IMPORTANTE: Lo STOP e i controlli del programma non sostituiscono i fine corsa del rotore.

**Rotazione automatica** (linguetta **Opzioni**): si sceglie separatamente per HF, per 50 e 70 MHz e da 144 MHz in su, fra **mai**, **solo se fuori dal fascio** e **sempre**. In HF di serie è **mai**, e chi l'aveva accesa prima la ritrova da 50 MHz in su. Quando il locatore della stazione nel campo nominativo è noto (scritto, dalla call history o dalla chat KST), dopo 1,2 secondi senza scrivere il rotore gira verso di lei; non si muove per differenze sotto i 3°. Mentre chiami CQ (RUN) non gira mai da sola, su nessuna banda: compare «fuori dal fascio» con **Gira** (in HF solo se per quella banda la rotazione automatica è accesa). Mentre trasmetti, anche col PTT premuto a mano, non parte. Dopo uno STOP o un comando a mano (gradi, **→ DX**, giro libero) l'antenna non riparte da sola per quella stazione, nemmeno se ne correggi il nominativo: il pannello scrive «… è a 45°: fuori dal fascio» con **Gira**, e la rotazione automatica riprende con la stazione dopo. Non parte neanche per una stazione ripresa dai QSO «Da finire». Da 50 MHz in su, senza locatore, la direzione resta sconosciuta. Nei contest via Luna non gira mai da sola: lì c'è **Luna**, nel pannello dei rotori. Con un clic l'antenna insegue la Luna, in azimut e, se il rotore ce l'ha, in elevazione, spostandosi ogni 2° (il passo e l'elevazione minima sono nelle opzioni); se la Luna è bassa aspetta che salga. STOP, o qualunque altro comando al rotore, spegne l'inseguimento. Il pulsante compare nei contest con EME o MOON nel nome, come l'ARRL EME.

**Corsa e overlap.** Inizio e fine della corsa vanno di serie da 0 a 360°. Alcuni rotori girano oltre il giro completo, fino a 450° (es. Yaesu G-450/G-800/G-1000 con il GS-232, molti SPID): con la **Fine della corsa** oltre 360 il programma prende la **strada più breve** dalla posizione attuale. Se l'antenna è a 400° (cioè 40° nell'overlap) e chiedi 30°, il rotore va a 390° invece di tornare indietro di 370°; da 350° verso 10° passa per il nord e si ferma a 370°. Vale per GS-232, SPID, EasyComm e Hamlib (controlla che il modello accetti più di 359°). **Nord passante (fine corsa a Sud)** è per i rotori che attraversano il nord; il loro overlap sta a Sud e si scrive in **Overlap a Sud** (SPID, EasyComm e Hamlib; il GS-232 no). La verifica guidata chiede fine corsa, overlap e settori per ogni rotore, e ha **Prova: gira di 10°**, che parte solo col clic. YA-ROT, PstRotator e il server remoto gestiscono la corsa da sé.

### SO2R: dispositivo OTRSP

YA-CONTEST comanda i commutatori SO2R con il protocollo **OTRSP** (Open Two Radio Switching Protocol di K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI e simili. Si imposta in **Impostazioni › Radio, keyer e audio › SO2R**.

| Casella | Di serie | Cosa fa |
|---|---|---|
| Dispositivo | nessuno | OTRSP |
| Porta COM del dispositivo | | porta seriale (anche virtuale) del commutatore |
| Velocità | 9600 | 9600 8N1 secondo il protocollo |
| Cuffie | solo la radio col fuoco | mono (RX1/RX2), stereo con la radio 1 a sinistra (RX1S/RX2S), stereo invertito (RX1R/RX2R) |
| Banda al dispositivo | spenta | a ogni cambio di banda manda BAND1 e AUX1 con il codice BCD Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), per le uscite ausiliarie usate come decodificatore di banda |

Cosa fa il programma:

- All'avvio chiede nome e firmware (**?NAME**, **?FW**) e li mostra nella barra; alcuni dispositivi non rispondono, e i comandi partono comunque. Poi manda **TX1** e la scelta delle cuffie per la radio col fuoco.
- **Prima di ogni trasmissione** del programma (CW, RTTY, voce, TUNE) porta il fuoco di trasmissione sulla radio che trasmette (TX1/TX2) e aspetta 20 ms per i relè. **Mai durante la trasmissione**: il comando viene rifiutato.
- Le cuffie seguono la radio col fuoco, nel modo scelto. Se il dispositivo non sa fare lo stereo, o l'invertito, usa quello che sa fare (regola del protocollo).
- Se il dispositivo chiede di interrompere la trasmissione (evento **$AB**, per esempio perché hai cambiato radio dal suo pannello durante il PTT), il programma la interrompe.
- PTT e CW possono passare dalle linee RTS (PTT) e DTR (CW) della stessa porta: scegli quella porta per il PTT (rts) e per il CW (dtr) nella linguetta **Trasmissione**.

**Prova manuale**: il pulsante **Prova manuale…** apre un pannello con TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, l'uscita AUX1 e le query «?» (ping), ?NAME, ?FW, ?TX e ?RX. Sotto c'è il registro di quello che passa sulla porta. Usa il dispositivo già acceso, oppure apre la porta scelta nella finestra.

> ATTENZIONE: Oggi YA-CONTEST comanda **una radio sola**: il fuoco è sempre sulla radio 1, e la radio 2 si prova solo dal pannello manuale. Per il SO2R completo mancano la seconda radio (CAT), la seconda riga d'inserimento, i tasti per scambiare il fuoco e lo stereo (come Ctrl+Alt di DXLog) e il CQ alternato fra le due radio. Il protocollo è stato provato con un dispositivo simulato, non con un commutatore vero.

## 11. Cluster e spot

In **Impostazioni › Rete…**, sezione **Cluster / RBN / skimmer**, scegli un nodo dall'elenco: 58 nodi pubblici con skimmer CW/RTTY (file `data/clusters.csv`), prima i server RBN, poi i nodi italiani, quelli europei e il resto del mondo. Accanto al nome c'è il tipo di skimmer. Oppure scegli uno dei due **indirizzi tuoi** (host:porta). Con **Connetti all'avvio** il programma si collega col tuo nominativo; di serie è spento. Se il cluster non manda più niente per 15 minuti il programma si ricollega da solo e lo dice nella barra in basso.

| Attività | Nodo consigliato |
|---|---|
| Contest CW | un nodo vicino con skimmer CW |
| Contest RTTY | `telnet.reversebeacon.net:7000`, o un cluster con RTTY abilitato (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

In contest il flusso RBN è di centinaia di spot al minuto: meglio un nodo vicino con i filtri lato server. I comandi dei filtri sono in `docs/CLUSTER.md`.

### La bandmap

Il pannello **Bandmap e cluster** mostra gli spot della banda attuale alla loro frequenza, senza limite di numero (uno spot sparisce solo quando scade, di serie dopo 30 minuti), su un righello verticale come in QARTest:

- **righello a sinistra** con le frequenze; **clic sul righello**: la radio va su quella frequenza (il suggerimento sotto il mouse dice dove);
- **linea arancione**: la frequenza della radio; la band map la segue;
- **segno «CQ»** con una linea tratteggiata (solo HF): dove stavi chiamando; un clic ci torna in RUN, come Ctrl+Q;
- **segno tenue «non chiamata»**: una stazione scritta in S&P e lasciata prima di chiamarla (capitolo 5). Non va al cluster;
- **rotella**: scorre la banda; **Ctrl + rotella** o i pulsanti **+ / −** nel titolo: zoom (la scelta resta);
- le etichette vicine non si sovrappongono: scendono di una riga, con un trattino che punta alla frequenza vera;
- in tutte le disposizioni automatiche la band map è la prima colonna a sinistra;
- **Ctrl+A**: fa apparire o scomparire la band map (nella disposizione grande la colonna si chiude e il log si allarga);
- in **Impostazioni › Rete…**, sezione **Band map**: l'**ordine** (frequenze crescenti o decrescenti dall'alto verso il basso) e gli **spazi liberi**: se la casella è attiva, le zone della banda lontane da ogni spot almeno 500 Hz (CW, RTTY, digitali) o 3,5 kHz (SSB, AM, FM) si colorano col colore scelto (di serie verde trasparente, #3338B000); i due valori si cambiano lì. Sono calcolati solo dagli spot ricevuti: uno spazio senza spot non è per forza libero in aria. In VHF e UHF restano fuori i segmenti dei beacon, quello che sta oltre la banda (146 MHz sui 2 m) e, in fonia, il pezzo basso di CW ed EME (sotto 144,150). Dai 50 MHz in su, in fonia, la distanza dipende dalla forza vista sullo spettro: 3 kHz dalle voci deboli, fino a 10 kHz da quelle fortissime. Se il CQ automatico parte vicino alla frequenza di chiamata (es. 144,300) compare un avviso, ma il CQ parte lo stesso. Nella stessa sezione scegli **quanto restano gli spot**, da 5 a 240 minuti: una durata per quelli scritti da persone (cluster e chat) e una per quelli automatici (RBN e skimmer), di serie 30 e 30. La stessa durata vale per il panadapter. Se con l'RBN la band map è troppo piena, abbassa la seconda;

- colori come in N1MM: in verde chi vale almeno due moltiplicatori diversi, in rosso chi ne vale uno, in azzurro i nuovi, in grigio barrati i doppi; in grigio spento (non barrati) le stazioni che il regolamento non ti lascia collegare (ARRL DX dall'Italia: chi non è W/VE). Restano visibili, contano come frequenze occupate negli spazi liberi per il CQ e Ctrl+Su/Giù le salta; lo stato si ricalcola sul log a ogni cambiamento, per banda e per modo; I moltiplicatori sono in evidenza: nominativo su fondo pieno verde o rosso.
- **il commento dello spot conta**: il programma ci legge i valori dello scambio che servono al contest aperto e li usa per dire se lo spot è un moltiplicatore. Riconosce i riferimenti IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), i locatori («JN61FW»; con due locatori nella forma «IO91<ES>JN70» vale il secondo, quello della stazione spottata), le zone CQ («Z14», «zone 14», «CQZ 14») e ITU («ITU 28»), i codici degli elenchi del contest (province, stati USA, province VE, sezioni…) quando nel commento ce n'è uno solo o c'è la parola chiave («PROV NA», «STATE IN», «DOK P03»). Le parole comuni che somigliano a codici (IN, OR, ME, NA, TO…) valgono solo dopo la parola chiave. Quello che uno spot ha detto resta noto per la stazione anche quando arriva uno spot dopo senza commento (es. dall'RBN); se il commento non dice nulla valgono il log, la call history, il paese (IOTA) e i locatori noti;
- nei contest IOTA accanto al nominativo c'è il riferimento letto; se il moltiplicatore è già lavorato nel modo dello spot ma manca nell'altro modo sulla stessa banda compare **→SSB** (o **→CW**), e all'arrivo dello spot un breve messaggio in basso («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Vale per tutti i contest i cui moltiplicatori contano per modo;
- gli spot di bande fuori dal contest non entrano; gli spot di modi fuori dal contest non si mostrano (il modo è quello dichiarato dallo spot, altrimenti si deduce dalla frequenza);
- **un posto solo**: di una stazione resta solo l'ultimo spot per banda e modo; se due spot sono entro 1 kHz vale la frequenza più precisa. Gli spot incerti («forse …») non hanno il fondo pieno dei moltiplicatori;
- **clic** su uno spot: QSY, nominativo nel campo e passaggio in S&P, come N1MM. La radio prende anche il **modo dello spot**, se lo spot lo dice, se il contest ha un modo solo, o se la frequenza è in un tratto chiaro della banda (20 m: CW fino a 14070, SSB da 14112; 144, 432 e 1296 MHz: CW sotto ,150, SSB da lì in su), e solo se il contest lo prevede; nei tratti incerti il modo non cambia;
- **split e RIT** si spengono andando su uno spot, scrivendo una frequenza o cambiando banda; girando il VFO restano. Se il commento dice dove ascolta la stazione («UP 2», «DN 1», «QSX 14205») lo spot lo mostra, e **un secondo clic sullo stesso spot accende lo split** su quella frequenza. «UP» senza numero vale 1 kHz in CW e digitali, 5 kHz in fonia;
- **Ctrl+Su / Ctrl+Giù**: spot precedente o successivo sulla banda, saltando i doppi, gli spot «forse …» e quelli nascosti dai filtri;
- **tasto destro** su uno spot: toglierlo, oppure **… è di…** per dare alla stazione il paese giusto (capitolo 5);
- **durante la trasmissione** (messaggio CW, RTTY o vocale, tastiera CW, PTT chiuso, oppure la radio che dice di essere in TX, anche col PTT del microfono o il pedale) il clic sugli spot e sul righello, Ctrl+Su/Giù, il clic sulle etichette e sullo spettro del panadapter e i QSY chiesti dal modulo VHF **non spostano la radio**: compare solo l'avviso «In trasmissione: QSY bloccato». Così un clic distratto non cambia frequenza (e banda dell'ampli o del band decoder) mentre esce RF. Si fermano anche il giro d'ascolto e la rotazione automatica. Se la radio risulta sempre in trasmissione, spegni **Trasmissione letta dalla radio** (capitolo 15).

**Filtri.** Il pulsante **Filtri** nel titolo della band map apre un menu; le scelte restano da un avvio all'altro e valgono anche per le etichette del panadapter (e del panadapter del modulo VHF) e per Ctrl+Su/Giù:

- **Mostra i collegati sulla loro frequenza**: le stazioni collegate in S&P restano sulla band map dove le hai lavorate, per il tempo scelto in **Tieni i collegati per** (di serie 1 ora). Se uno spot del cluster le dà altrove, si spostano subito. I QSO fatti in Run non si segnano: lì la frequenza è la tua;
- **Segnala le voci viste sul panadapter (SSB?)**: vedi il panadapter;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù**: di serie acceso;
- **Scarta gli spot FT8 e FT4**: di serie acceso, toglie gli spot che gli skimmer FT8 di alcuni cluster mandano a decine sulla stessa frequenza. Si riconoscono dal modo, dal commento o dalla frequenza. Non vale se stai lavorando in FT8 o FT4 o in un contest solo digitale;
- **Nascondi i doppi**;
- **Nascondi i già collegati (banda e modo)**: anche le stazioni che il regolamento lascerebbe ricollegare;
- **Solo moltiplicatori**;
- **Nascondi oltre 800 km (dai 50 MHz in su)**: di serie spento; i km si cambiano in **Impostazioni › Rete…**. Chi non ha un locatore noto resta, e così chi ti ha scritto in chat o ha uno sked con te;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»**: di serie acceso;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)**: di serie acceso;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»**: di serie acceso;
- **Skimmer: anche chi è in QSO**: se mostrare anche le stazioni che lo skimmer di questo PC sente rispondere a un'altra, senza chiamare CQ. Si sceglie a parte **in HF** (di serie spento) e **dai 50 MHz in su** (di serie acceso);
- **Punti minimi**: solo gli spot che varrebbero almeno quei punti (le stazioni non collegabili spariscono);
- le **fonti**: spot del cluster, RBN e skimmer del cluster, skimmer di questo PC, chat ON4KST (solo panadapter);
- **Mostra tutto** toglie i filtri.
- **Avvisa quando mi spottano**: un avviso quando il tuo nominativo compare nel cluster mentre chiami CQ, e in particolare se la frequenza o il nominativo sono sbagliati. Di serie è acceso. Se il regolamento della tua categoria vieta il cluster, non usarlo.

Con un filtro acceso il pulsante è in grassetto e dice quanti spot nasconde, es. «Filtri (12)». Le stazioni grigie non collegabili restano visibili finché un filtro non le toglie. Gli spot nascosti **contano comunque** come frequenze occupate negli spazi liberi per il CQ: un doppio nascosto non fa apparire uno spazio libero dove in aria c'è qualcuno.

Senza cluster il pannello dice «Cluster non collegato: Impostazioni › Rete.».

**Mandare uno spot.** La macro `{SPOT}` (di serie CW F10) manda `DX frequenza nominativo` per il nominativo nel campo. **Alt+F3** fa lo stesso; a campo vuoto manda l'ultimo QSO fatto qui, con la **sua** frequenza, se ha meno di 10 minuti. **Ctrl+Alt+F3** segnala te stesso: nei contest dove il programma sa che è vietato chiede prima conferma (**Manda lo stesso** o **Annulla (Esc)**); negli altri controlla tu il regolamento.

### Aperture di banda (dagli spot)

**Visualizza › Aperture di banda (dagli spot)…** mostra, per ogni banda HF di questa postazione e continente, quante stazioni diverse sono state sentite dal tuo continente negli ultimi 10 minuti e l'andamento delle ultime 3 ore. Con almeno 5 stazioni la banda è in evidenza: è aperta. Un clic sulla banda ci porta la radio. Serve il cluster collegato, meglio se con l'RBN.

### Dove mi sentono (RBN)

**Visualizza › Dove mi sentono (RBN)…** mostra quali skimmer sentono il tuo CQ: per ogni banda di questa postazione e continente quanti sono negli ultimi 15 minuti, l'intensità mediana e l'andamento delle ultime 3 ore. Sotto c'è l'elenco degli skimmer, dal più forte. Serve per scegliere banda e antenna, o per vedere se conviene cambiare frequenza. Gli skimmer sentono solo CW e RTTY, e serve un nodo del cluster che mandi gli spot RBN.

## 12. Multi-operatore

Più copie di YA-CONTEST in rete condividono il log, con l'interlock di trasmissione. Si imposta in **Impostazioni › Rete…**, sezione **Multi-operatore (più PC in rete)**.

1. Tutte le postazioni aprono lo stesso contest.
2. Su una postazione: **Collega più postazioni** acceso, **Questa postazione** = principale.
3. Sulle altre: secondaria, con l'**Indirizzo della principale** (es. 192.168.1.10).
4. **Nome della postazione** diverso su ognuna (es. RUN1, MULT; vuoto = nome del PC). Se due PC hanno lo stesso nome, il secondo viene rifiutato con un messaggio che dice di cambiarlo.
5. Stessa **Porta TCP** (di serie 12070). La **Parola segreta** la crea da sola la principale: sulle altre non va scritta.
6. **Trasmettitore**: 1 (run) o 2 (mult / TX2).

**Far entrare un PC.** La prima volta una secondaria chiede di entrare: in alto, sui due PC, compare lo stesso codice di 6 cifre. Se coincide, sulla principale premi **Accetta**. Il PC riceve la parola e resta fra i **PC di fiducia** (**Impostazioni › Rete…**): le volte dopo entra da solo. Dopo un **Rifiuta** quel PC non insiste: **Chiedi di nuovo** riprova.

Se un PC di fiducia si presenta con una chiave diversa, la rete si ferma e chiede: **È lo stesso PC** solo se l'hai reinstallato o ci hai messo una versione più vecchia. **Togli**, sulla principale, fa uscire un PC e cambia la parola; gli altri ricevono da soli quella nuova.

Un PC con una versione più vecchia non sa chiedere: aggiornalo, oppure copiaci la parola a mano (**Mostra** o **Copia** sulla principale). Aggiorna tutti i PC insieme, mai a gara in corso.

I QSO e i QTC di ogni postazione arrivano nel log delle altre; modifiche e cancellazioni pure. Un log già pieno parte con la prima sincronizzazione. Lo stato del collegamento compare nella barra in basso. Accanto al log c'è il file `.multiop.json` con lo stato della condivisione. Nei contest con il progressivo il numero si **prenota dalla postazione principale** quando trasmetti lo scambio (in fonia quando passi dal nominativo allo scambio): è quello che va nel log e, finché la rete funziona, due operatori non mandano mai lo stesso. Se il QSO salta, il numero resta un buco nella serie. Se la principale non risponde, un avviso dice che si usa il contatore di quel PC.

**Log diverso.** Se il log di una secondaria ha un altro nominativo (anche se è vuoto), o QSO lontani più di 3 ore da quelli della rete, non si scambia nessun QSO finché non scegli: **Log nuovo vuoto** (si riempie coi QSO della rete; quello di adesso resta in archivio), **Unisci** (i due log diventano uno, per tutti) o **Annulla** (la postazione resta scollegata; **Collega**, nella striscia in alto, riprova). Un log di prova fatto poco prima della gara può sembrare uguale: controlla tu.

**Ora dei PC.** Se l'orologio di una postazione e quello della principale differiscono di più di 2 secondi, compare un avviso. Gli orologi non vengono cambiati: sincronizzali nel sistema operativo.

**CLEARLOG e cancellazioni.** In rete il log è uno solo. **CLEARLOG** si può dare solo dalla postazione principale e svuota il log di tutte, dopo averne fatto una copia (capitolo 16). Anche un QSO cancellato con Canc sparisce da tutte: se l'ha fatto un'altra postazione, la domanda dice quale.

### Postazioni in rete e messaggi (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (**Alt+J** o **Alt+I**, che la chiudono anche) apre una finestra che dice che cosa fa ogni postazione: operatore, banda, frequenza, modo, RUN o S&P, QSO fatti, ultimo QSO e le bande che può usare (colonna **Sue bande**). La tua riga è evidenziata; il pallino giallo è di chi trasmette. Se un'altra postazione ha scelto bande che sono anche tue, in alto lo dice una striscia: **Va bene così** la toglie. Non blocca niente.

- **Messaggi.** Scrivi in basso e premi **Invio**: il cursore torna nel nominativo. **Alt+G** porta subito a scrivere. In **A:** scegli **tutti** o una postazione sola, anche con un clic sulla sua riga. L'asterisco segna i messaggi scritti solo a te.
- **Passa nominativo** manda alla postazione scelta il nominativo nel campo, la frequenza e il modo. Chi lo riceve trova il pulsante **Vai a …** e lo spot nella sua band map.
- Quando arriva un messaggio la finestra compare da sola e il cursore resta nel nominativo. Se togli **Compare da sola quando arriva un messaggio**, a finestra chiusa il messaggio si legge nella barra in basso.

I messaggi restano finché il programma è aperto.

### Se la principale si ferma

Se la principale risponde ma non fa entrare il PC, la striscia dice «Non collegato» e il motivo: parola segreta, orologio, nome già usato, contest diverso. In quel caso **Diventa principale** non compare: ce ne sarebbero due.

Dopo 5 secondi senza risposta, sulle secondarie compare in alto la striscia «Rete caduta dalle …». Ognuno continua a registrare sul suo PC.

1. Su **un solo PC** premi **Diventa principale** e conferma: da lì in poi progressivi e permessi di trasmettere li dà lui.
2. Le altre postazioni della stessa rete locale si collegano lì da sole e i QSO si uniscono, senza doppioni. Con una VPN, o se il firewall blocca gli annunci (UDP, stesso numero della porta TCP), cambia a mano l'**Indirizzo della principale** in **Impostazioni › Rete…**.
3. Quando la vecchia principale torna, chiede che cosa fare: **Diventa secondaria** o **Resta principale**.

I progressivi mandati da due postazioni mentre la rete era caduta vengono segnalati (**Vedi** mostra l'elenco), mai cambiati: i corrispondenti hanno copiato quelli. La striscia della rete caduta si spegne in **Impostazioni › Rete… › Rete caduta**.

### Regole di trasmissione

Con **Regole di trasmissione** su «Automatica (dal contest e dalla categoria)» le regole vengono dal regolamento del contest aperto e dalla categoria (capitolo 4):

| Categoria | Contest | Regole |
|---|---|---|
| single-op | tutti | un segnale alla volta; i cambi di banda solo se la categoria li limita (es. EUHFC: 10 cambi di banda e modo per ora) |
| MULTI-OP, LIMITED o UNLIMITED | tutti | un segnale per banda |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | due segnali su bande diverse, al massimo 8 cambi di banda per ora per trasmettitore |
| MULTI-OP, TWO | ARRL DX | come sopra, con 6 cambi per ora |
| MULTI-OP, TWO | IARU HF | due segnali su bande diverse |
| MULTI-OP, ONE | CQ WW CW e SSB, All Asian, ARI DX, Russian DX, SAC | run più stazione mult su un'altra banda, solo nuovi moltiplicatori; 10 minuti per banda |
| MULTI-OP, ONE | CQ WW RTTY | run più stazione mult su un'altra banda, solo nuovi moltiplicatori; al massimo 8 cambi di banda per ora per trasmettitore |
| MULTI-OP | WAE | run più stazioni mult su altre bande, solo nuovi moltiplicatori; 10 minuti per banda solo per la run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | un segnale alla volta, al massimo 10 cambi di banda per ora |
| MULTI-OP, ONE | IARU HF | un segnale alla volta, 10 minuti per banda |
| MULTI-OP, ONE | WW Digi | un segnale alla volta, al massimo 8 cambi di banda per ora |
| MULTI-OP, ONE | ARRL 10 m | un segnale alla volta |

Gli altri contest seguono la loro definizione. La finestra dice quale regola vale per il contest aperto. Le altre voci dell'elenco forzano un regolamento.

Prima di ogni trasmissione (macro, voce, TUNE, tastiera CW) la postazione chiede il permesso; se le regole non lo permettono la trasmissione non parte e la barra in basso dice perché. La stazione mult trasmette solo se il nominativo in corso è un nuovo moltiplicatore, dove la regola lo chiede.

**TX VIETATO.** Quando la regola non lascia trasmettere, sopra il log lampeggia un riquadro rosso con la scritta gialla **TX VIETATO**, il motivo e quanto manca: «20 m libera alle 18:32 · mancano 4:10», «cambi finiti: libera alle …», «stazione mult: solo nuovi moltiplicatori», «è la banda della run», o quale postazione sta trasmettendo. CW, RTTY, digitali, messaggi vocali e TUNE sono bloccati, anche se la rete cade; **il microfono no**: in fonia decidi tu. Un QSO fatto mentre la regola lo vietava resta nel log e finisce fra quelli da rivedere (capitolo 5). Il riquadro si spegne in **Impostazioni › Rete… › TX VIETATO**; il blocco resta.

**Un operatore, due PC e due radio.** Il messaggio di un QSO ferma il CQ dell'altra radio, anche quello automatico; per riprenderlo premi F1. Se l'altra sta mandando il messaggio di un QSO, il tuo aspetta e parte da solo quando finisce, al massimo per 30 secondi; **Esc** lo toglie. Qui il segnale dell'altra radio non fa comparire **TX VIETATO**.

**Più operatori sulla stessa banda.** Il QSO vince sul CQ. Se un'altra postazione è in QSO, il tuo CQ automatico si ferma, la riga della trasmissione dice chi si aspetta («CQ: aspetto, POSTO2 è in QSO con DL1ABC») e poi riprende da solo. Il QSO dell'altra vale finché ha il nominativo nel campo, e per 45 secondi dalla sua ultima trasmissione. F1 premuto a mano, senza CQ automatico, parte subito. Si spegne in **Impostazioni › Rete… › CQ automatico e QSO degli altri**.

**Chi ha fatto il QSO.** Scrivi **RUN** o **MULT** nel campo del nominativo per dire se questo PC è il trasmettitore 1 o 2. Anche con un PC solo valgono per i QSO che seguono, se la categoria ha due segnali. Il numero va nell'ultima colonna del Cabrillo e si corregge in **Modifica QSO**.

> ATTENZIONE: Le regole vengono dalle definizioni dei contest e i regolamenti cambiano da un anno all'altro: controllale prima della gara. Il multi-operatore è stato provato solo con prove simulate, non con due PC veri in rete: fai una prova prima del contest.

### IAC in gruppo: più operatori, ognuno col suo nominativo

Nell'IAC ogni nominativo lo usa solo il suo titolare. Un gruppo può operare con un log solo, dallo stesso PC o da più PC in rete: ogni operatore ha i suoi doppi, i suoi bonus, i suoi punti e i suoi file EDI. Con un nominativo di sezione (IQ) il log resta unico, con gli operatori nel campo operatori.

**Gli operatori.** In **Impostazioni › Operatori, ognuno col suo nominativo…** premi **Aggiungi un operatore** e scrivi nominativo, locatore, watt, nome, e-mail, PClub (il codice della sezione ARI, 3 caratteri) e, se serve, la sottocategoria. Locatore e watt vuoti sono quelli del titolare del log. In cima ci sono le regole da sapere prima di cominciare. Se correggi un nominativo, anche quello del titolare, cambia nei QSO già fatti e nelle voci da finire, qui e sulle altre postazioni collegate; chi lì sta operando con quel nominativo prende quello giusto. Un log nuovo lo comincia il titolare.

**Cambiare operatore.** Clic sul nominativo accanto a **Operatore:**, sotto i campi, e scegli chi opera adesso; oppure scrivi **OPON** e Invio. Da lì nominativo, locatore e potenza sono i suoi nei messaggi, nei QSO e nel punteggio. Nel log la colonna **Operatore** dice di chi è ogni QSO. Riaprendo il log si riparte da chi operava.

**Più PC in rete.** Ogni QSO resta di chi l'ha fatto. Ma **i dati degli operatori non passano in rete**: nominativo, locatore e il resto vanno scritti su ogni PC. Passa solo la correzione di un nominativo, ai PC collegati in quel momento: su un PC che era scollegato correggilo anche lì. Se arriva un QSO di un operatore che lì non c'è, nella riga **Operatore** compare **⚠ NOMINATIVO: da completare**: clic, controlla nominativo e locatore, poi **OK**. I suoi QSO non contano per gli altri; finché il locatore è vuoto i km si contano da quello del titolare. Se al posto del nominativo c'è «?», scrivi chi ha fatto quei QSO.

**Copia dal log precedente.** Prepara un elenco, **non registra QSO**: il regolamento vuole che ogni operatore faccia davvero il suo.

- L'elenco mostra le stazioni collegate dall'operatore di prima, o da un altro che scegli, su quella banda e in quella tornata.
- Un clic su una stazione, o **Alt+D** per la prima, mette nei campi il nominativo e il locatore, da confermare. La frequenza non cambia e non si trasmette niente.
- Chiama la stazione e fai il QSO: entra nel log con Invio, con il suo rapporto e la sua ora. Poi la stazione sparisce dall'elenco.

**Un EDI per operatore e per banda.** **File › Prepara i log EDI per l'invio…** li scrive tutti insieme; con **File di:** scegli di chi guardare il controllo. Ognuno manda i suoi. La sottocategoria (NEWBIE, PORTATILE) va nelle note del file. Se importi il file EDI, Cabrillo o ADIF di un operatore che nel log non c'è, entra nel gruppo coi suoi QSO; il riepilogo prima dell'importazione lo dice. Poi controlla i suoi dati fra gli operatori.

**Che cosa esce, e con quale nominativo.** Un QSO esce solo col nominativo di chi l'ha fatto. Dove il servizio tiene un nominativo solo, gli altri QSO restano fuori e un avviso dice quanti sono.

| Uscita | QSO che partono | Nominativo |
|---|---|---|
| LoTW, e QRZ dalla finestra d'invio | quelli di chi opera adesso; per gli altri cambia operatore e ripeti | chi opera, con la sua Station Location e la sua chiave QRZ |
| QRZ, mentre operi | quelli del titolare | titolare |
| Club Log | quelli di un operatore solo | quello scritto in **Nominativo del log**; se è vuoto, il titolare |
| QLog, ADIF, CSV, etichette QSL | tutti | ognuno il suo |
| Vie d'invio UDP | tutti; se la via ha un **nominativo di stazione**, solo i suoi | ognuno il suo |
| Cabrillo e riepilogo | quelli di chi opera adesso | chi opera |
| EDI | tutti, un file per operatore e per banda | ognuno il suo |
| Punteggio online | il punteggio di chi opera adesso | chi opera |
| Copia nel log di stazione | quelli del nominativo di quel log | quello del log di stazione |

> NOTA: Un avviso compare se il tuo nominativo ha /QRP, /P o /M, o se in gruppo sei in CW o in digitale: il regolamento li vieta, il programma non blocca. Mai due operatori in trasmissione insieme. La riga **Operatore** si spegne con **Operatori in gruppo** (capitolo 15).

## 13. Rete: Club Log, QRZ, QLog, punteggio online, WSJT-X

Tutto in **Impostazioni › Rete…**; con OK i collegamenti ripartono.

### Altri programmi (UDP)

**Messaggi UDP come N1MM** (verso 127.0.0.1:12060): RadioInfo e spot, per programmi come HamContestMap, rotori, statistiche e **band decoder di rete**. I QSO partono dalle vie d'invio. Più destinazioni si separano con uno spazio, es. `127.0.0.1:12060 192.168.1.255:12060` (la seconda è il broadcast della rete di casa).

**RadioInfo** parte **subito** a ogni cambio di banda, di modo, di trasmissione (inizio e fine TX), di split o di frequenza di TX, di Run/S&P, e quando la frequenza si sposta più della soglia **RadioInfo subito oltre (Hz)** (di serie 1000 Hz; gli spostamenti piccoli si sommano). I cambi fitti, come il VFO girato in fretta, si raccolgono: al massimo 5 pacchetti al secondo, e parte sempre l'ultimo stato. Senza cambi parte comunque ogni 10 secondi, come N1MM. Il pacchetto ha i campi della documentazione di N1MM: `Freq` e `TXFreq` in **decine di Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` e `FocusRadioNr` (oggi 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (l'operatore di turno), `FunctionKeyCaption` (l'ultimo tasto F usato), `RadioName` e `IsConnected` (la radio collegata via CAT).

**Band decoder di rete.** I band decoder che leggono il RadioInfo di N1MM, come lo **StationLink 8** e il **GhostBD** di HRS (Ham Radio Server), commutano antenne e filtri da `Freq` e `RadioNr`: aggiungi alla destinazione l'indirizzo del band decoder (o il broadcast della rete) con la porta che ascolta, di solito 12060. Nello StationLink la scala è «Hz per unit = 10». Con l'invio immediato il band decoder commuta un attimo dopo il cambio di banda, non fino a 10 secondi dopo.

**Vie d'invio dei QSO**: ogni QSO registrato parte su tutte le vie accese, quante se ne vogliono, ciascuna con il suo formato, indirizzo e porta (più destinazioni con «;»):

| Formato | Per | Note |
|---|---|---|
| N1MM (XML) | HamConnect di HamAward (127.0.0.1:12060), N1MM e programmi che lo leggono | anche le correzioni e le cancellazioni dei QSO |
| WSJT-X ADIF | log di stazione che ricevono i QSO da WSJT-X (es. Log4OM sulla 2237), altre istanze di log | come il messaggio «Logged ADIF» di WSJT-X |
| ADIF | log che accettano un QSO in ADIF via UDP | testo ADIF puro |

Il **nominativo di stazione** di una via sostituisce il tuo in quella via: serve per un Award su HamAward, che vuole il nominativo della stazione speciale. In gruppo nell'IAC invece la via manda solo i QSO di quel nominativo (capitolo 12). Di serie ci sono due vie: HamConnect/N1MM e il log di stazione sulla 2237 (spenta).

> ATTENZIONE: Non mandare una via alla stessa porta su cui YA-CONTEST riceve da WSJT-X: due programmi sulla stessa macchina non possono ascoltare la stessa porta (salvo multicast). I QSO di YA-CONTEST che tornano indietro vengono comunque ignorati.

**WSJT-X / JTDX / MSHV / NBMODES** (di serie spento, porta 2237): le decodifiche compaiono nel Testo ricevuto, i QSO registrati da WSJT-X entrano da soli nel log («Registrato da …»), con il locatore decodificato se lo scambio non lo contiene; lo stesso QSO arrivato due volte si scarta. Il modo segue WSJT-X solo se la radio è in DATA o se non c'è il CAT; in CW, SSB e FM resta quello della radio. Nei contest senza fonia lo segue anche in SSB. Senza CAT la banda la dice WSJT-X: 28,074 MHz sono i 10 metri, oppure i 144 MHz se nella **Tabella per banda…** c'è quel transverter e il contest è solo VHF. Se il contest non ammette quel modo il QSO non entra nel log: resta in quello di WSJT-X, e un messaggio lo dice. Se la porta è già usata da un altro programma (JTAlert, GridTracker, un altro logger) usa l'**Indirizzo multicast** 224.0.0.1, lo stesso in WSJT-X (Impostazioni › Reporting › UDP Server): così ricevono tutti. Contano solo i programmi che girano su questo PC; se il tuo WSJT-X è su un altro computer accendi **Da un altro PC**.

### Punteggio online

Il punteggio online pubblica il tuo punteggio dichiarato su tabelloni in tempo reale mentre il contest è in corso. **Di serie è spento**: YA-CONTEST non manda niente finché non lo accendi tu.

**Come si accende.** In due modi, a scelta:

- per un solo contest: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio**, oppure **Impostazioni › Rete… › Questo contest**;
- per tutti i contest: **Impostazioni › Rete… › Tutti i contest**.

I contest nuovi partono sempre spenti, a meno che tu non abbia scelto **Tutti i contest**.

**Cosa si invia e a chi.** Ogni **n minuti** (di serie 5, da 2 a 60) parte un messaggio XML `<dynamicresults>`, lo stesso formato di N1MM, Win-Test, DXLog e QARTest. Contiene:

- nominativo, operatori (solo i nominativi) e club;
- la categoria del contest: operatore, assistenza (ASSISTED o NON-ASSISTED), bande, potenza, modo, trasmettitori, stazione, tempo e overlay;
- zona CQ e ITU, sezione o provincia, prefisso DXCC e locatore;
- per ogni banda QSO, punti e moltiplicatori; poi i totali e il punteggio.

Il log non viene inviato: niente nominativi collegati, niente e-mail, niente indirizzo. Scegli i server:

| Server | Come si invia | Account |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST a `https://contestonlinescore.com/post/`, XML in UTF-8, autenticazione HTTP Basic | Profilo gratuito su contestonlinescore.com/profile: **Nominativo COSB** e **Password COSB**. Il nominativo principale autentica anche gli altri nominativi del profilo. |
| **contestscope.com** (ContestScope) | Nessun invio a parte: ContestScope mostra i punteggi arrivati a COSB | Spuntarlo accende COSB. L'account ContestScope serve solo per le viste personali (MY RACE, Cockpit). |
| **contest.run** (Live Score di R4WW) | POST a `http://contest.run`, stesso XML | Facoltativo. Senza **utente** e **password** l'invio è anonimo e durante la gara il nominativo appare in parte nascosto. Con un utente registrato (gratuito, deve coincidere con il nominativo del contest) il punteggio è protetto. L'indirizzo documentato non è cifrato. |
| **Altri server** | Uno per riga, stesso XML (es. `https://hamscore.com/postxml/`), con **Utente** e **Password** comuni | Secondo il server. |

Alcuni contest hanno nomi diversi da un server all'altro, e YA-CONTEST li adatta da solo. Per esempio il Contest delle Sezioni ARI diventa ARI-SEZIONI. L'IARU R1 VHF diventa VHF-REG-1 su COSB e REG1-50, REG1-145 o REG1-432-UP su contest.run, secondo la banda della categoria.

**Errori e ritentativi.** La barra mostra un avviso solo quando l'esito cambia. Gli avvisi sono in italiano: nominativo o password non accettati, contest chiuso o non riconosciuto, categoria rifiutata, server non raggiungibile. Senza rete, o con il server momentaneamente fuori uso, l'invio si ritenta dopo 1, 2, 4… minuti, mai più spesso dell'intervallo scelto. Gli errori che non si risolvono da soli, come una password sbagliata o un contest chiuso, si riprovano solo all'intervallo successivo. Conta solo l'ultimo punteggio: quelli intermedi non inviati si scartano. **Ultimo invio** mostra l'esito e **Invia ora** manda subito, con le impostazioni già salvate.

**Quando parte.** Il punteggio parte da solo durante la gara e fino a 6 ore dopo la fine. Se riapri il log più tardi per correggerlo non parte più niente; **Invia ora** lo manda comunque, una volta. Se il programma non conosce le date del contest, parte sempre.

> NOTA: Rispetto alle versioni precedenti l'invio è passato al formato documentato da contestonlinescore.com: XML grezzo con nominativo e password. Prima si inviava un campo di form senza autenticazione. Se avevi acceso **Invia il punteggio**, la scelta resta e vale per tutti i contest. Al primo avvio un avviso ricorda di inserire nominativo e password COSB. Se non l'avevi acceso, resta spento.

> ATTENZIONE: Alcuni regolamenti limitano ciò che una stazione NON-ASSISTED può guardare durante la gara. ContestScope, per esempio, nasconde i dettagli di banda secondo la categoria dichiarata. Controlla il regolamento del contest.

### Backup

**Cartella di copia (anche cloud)**: per esempio la cartella di OneDrive o Dropbox, o una chiavetta. Scrivila o sceglila con **Sfoglia…**. Il log si copia ogni 10 QSO e ogni 10 minuti in un file nuovo, `… .copia-data-ora.yalog`; restano le ultime 5 copie di ogni log.

Se la cartella manca, quando apri un contest nuovo una striscia gialla in alto la propone: **Scegli la cartella…**, **Non chiedermelo più** o **Chiudi** (casella **Senza cartella**). Se la copia smette di riuscire, per esempio perché la chiavetta si è staccata, la striscia lo dice col motivo finché non riprende; il log aperto non è toccato.

### Club Log

Con **Invia i QSO a Club Log** ogni QSO appena registrato va a clublog.org nel contest **DXpedition**; con **Anche nei contest** in tutti i contest. Senza rete i QSO restano in coda e partono quando torna. Se Club Log rifiuta un QSO, la barra in basso dice quale e perché, e gli altri continuano a partire. Servono **E-mail**, **Password** (meglio la «Application Password» di Club Log), **Nominativo del log** (vuoto = quello del contest aperto) e la **Chiave API**, che Club Log dà su richiesta al suo helpdesk.

**File › Invia tutto il log a Club Log** manda tutto il log in un file: per il primo invio o dopo una lunga assenza di rete. In gruppo nell'IAC partono solo i QSO di un nominativo (capitolo 12).

### QRZ.com

**Cerca i nominativi su QRZ**: dopo una breve pausa di scrittura, sotto il campo compaiono nome, città, locatore, QSL manager e LoTW. Dati completi con l'abbonamento XML di QRZ; senza, solo una parte. **Invia i QSO al logbook QRZ** (DXpedition, o anche nei contest) con la **Chiave API del logbook**, che si copia dalle impostazioni del logbook su qrz.com. In gruppo nell'IAC partono da soli solo i QSO del titolare (capitolo 12).

> NOTA: Nei contest che vietano le banche dati di nominativi (WRTC) il check partial usa solo i nominativi già lavorati, l'N+1 e QRZ sono spenti.

**LoTW e QRZ a contest finito.** **File › Invia i QSO a LoTW e QRZ…** manda alle due piattaforme i QSO del log aperto che non hai ancora inviato. Vale per ogni contest e per il log di stazione. Spunta dove inviare e premi **Invia**; sotto ogni voce compare l'esito, e nel log resta segnato cosa è già partito. In gruppo nell'IAC partono solo i QSO dell'operatore di turno (capitolo 12).

- **LoTW** passa da **TQSL** dell'ARRL, che devi avere installato col tuo certificato. Scegli la **Station Location** (deve essere del nominativo usato nel log). La password del certificato, se c'è, la chiede TQSL.
- **QRZ.com** vuole la **Chiave API del logbook**, nelle impostazioni del logbook su qrz.com. I QSO partono uno alla volta, circa due al secondo: 1000 QSO sono una decina di minuti. **Ferma** interrompe; la volta dopo si riparte da dove eri.

I doppi e i QSO «Non contare» non si inviano. Un QSO corretto dopo l'invio torna tra quelli da inviare. **Invia di nuovo anche i QSO già inviati** ricomincia da capo: QRZ e LoTW riconoscono i doppioni.

### QLog

[QLog](https://github.com/foldynl/QLog) è il logbook di stazione di OK1MLG. Con **Invia i QSO a QLog** (Impostazioni › Rete › QLog) ogni QSO registrato va anche nel log di QLog, in tutti i contest (i doppi no). **File › Invia tutto il log a QLog** manda il log intero e salta i QSO che QLog ha già (stesso nominativo, banda, modo e minuto): si può ripetere senza creare doppioni. Ci sono due **Metodi**:

- **Database (qlog.db)**: YA-CONTEST scrive direttamente nel file di QLog. **File qlog.db** vuoto = quello di serie: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** per un altro file. Prima di scrivere YA-CONTEST controlla la versione dello schema del log (provata fino alla 45) e le colonne che servono: se non le riconosce non scrive e lo dice. Con **Copia di sicurezza** accesa, prima della prima scrittura di ogni sessione copia qlog.db accanto all'originale (`qlog.db.yacontest-data-ora.bak`, si tengono le ultime 5). **Prova** apre il file in sola lettura e ne mostra lo schema.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST manda ogni QSO come lo manda WSJT-X all'**Indirizzo UDP di QLog** (di serie 127.0.0.1:2237; in QLog: Impostazioni › WSJT-X). È il metodo più sicuro mentre QLog è aperto: QLog registra il QSO da sé, col suo profilo di stazione. Se anche YA-CONTEST riceve da WSJT-X sulla 2237, cambia una delle due porte.

Cosa passa: nominativo, data e ora, frequenza, banda, modo e sottomodo, rapporti, scambio inviato e ricevuto (STX/SRX e STX_STRING/SRX_STRING), locatore e distanza se ci sono, CONTEST_ID (nome Cabrillo del contest), operatore, nominativo e locatore della stazione, paese DXCC, continente, zone CQ e ITU (da cty.dat), potenza, commento. I campi ADIF senza una colonna in QLog (come lo scambio completo di YA-CONTEST) vanno nel campo «fields» di QLog e tornano fuori nei suoi export ADIF.

> ATTENZIONE: Con il metodo Database e QLog aperto, i QSO sono nel file subito, ma la tabella del log di QLog non si aggiorna da sola: QLog rilegge la tabella quando cambi filtro o cerchi, quando registri un QSO in QLog o al riavvio. YA-CONTEST scrive solo righe nuove e non tocca mai quelle di QLog: **le correzioni e le cancellazioni fatte in YA-CONTEST non arrivano a QLog** (con nessuno dei due metodi); vanno ripetute in QLog.

## 14. Esportazioni e invio del log

Menu **File › Esporta**:

| Voce | File |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = giorno del primo QSO), Cabrillo 3 con l'intestazione e la categoria del contest, il punteggio dichiarato e i QTC. Si apre la stessa finestra di **Prepara il Cabrillo per l'invio** |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | un file per banda (REG1TEST), mai bande diverse nello stesso file: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, nella cartella che scegli; se il regolamento vuole un nome suo si usa quello (Romagna: `NOMINATIVO_432F.edi`); il modo di ogni QSO in SSB/CW si ricava dai due rapporti (2 cifre = fonia, 3 cifre = CW): 1 SSB, 2 CW, 3 trasmesso SSB e ricevuto CW, 4 trasmesso CW e ricevuto SSB. Per un QSO misto basta correggere il rapporto ricevuto. I rapporti che finiscono con s, a o m (59s, 55a) restano come li hai scritti e non cambiano il modo |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, punti e moltiplicatori per banda, doppi, QTC, ODX, punteggio |

Particolarità del Cabrillo, secondo i regolamenti:

- LOCATION: stato o sezione per USA e Canada, «DX» per gli altri; per ARI Sezioni e 40/80 il codice ASC (o NM);
- RST nello scambio solo se il contest lo prevede;
- progressivo ricevuto a 3 cifre («7» → «007»);
- riferimenti IOTA nella forma con trattino (EU-031) nei contest con campo IOTA;
- colonna del trasmettitore per WRTC, per i multi-two e per i multi-single che ammettono la stazione mult;
- CQ WW RTTY: «DX» per le stazioni fuori da USA e Canada; IOTA: CATEGORY-DXPEDITION.

**Importare.** **File › Importa › Log Cabrillo, ADIF o EDI…** mostra prima un riepilogo di tutti i file scelti: nominativo, date, QSO nuovi e già nel log, e gli avvisi (altro contest, altro nominativo, fuori orario). Con **Importa** il programma fa una copia del log accanto all'originale e aggiunge i QSO, saltando quelli già presenti (stesso nominativo, banda, modo e minuto; se nel file ce ne sono due nello stesso minuto e nel log uno solo, l'altro entra). Nei contest WAE dal Cabrillo (anche quello di N1MM) entrano pure i **QTC**, ricevuti e mandati, senza ripetere quelli che ci sono già. **File › Importa › Definizione di contest N1MM (.udc)…** aggiunge un contest (salvato in `contest` nel profilo): controlla punti e moltiplicatori, l'UDC non li descrive tutti. **Modifica › Annulla ultima modifica al log** toglie tutto insieme, QTC compresi, anche alle altre postazioni.

**Importare un file EDI.** Nel riepilogo un QSO è già nel log se ha la stessa stazione e banda entro 10 minuti (dove il modo conta per i doppi, CW e fonia sono due QSO). Le righe `ERROR` restano fuori.

L'invio del log all'organizzatore si fa dal suo sito o per e-mail, con il file Cabrillo (o EDI) esportato.

### Preparare il Cabrillo per l'invio

**File › Prepara il Cabrillo per l'invio…** ricontrolla il log e prepara il file, in una finestra sola:

- la **categoria** scelta e le altre possibili, con QSO, punti, moltiplicatori e punteggio di ognuna e quanti QSO resterebbero fuori; **Passa a questa** la cambia;
- il **punteggio dichiarato**: quello della tua categoria, non di tutto il log (se per esempio sei in 20 m contano i 20 m);
- **dove si manda** e la scadenza, calcolata dal regolamento: controllala sul sito del contest;
- le **segnalazioni**: dati mancanti (nome, e-mail, operatori), scambi incompleti, zone a 00, QSO fuori orario, bande o modi non previsti, e quello che trova la verifica del regolamento. Doppio clic su una riga: correggi il QSO.

**Salva il Cabrillo…** scrive il file; si può salvare anche se restano segnalazioni. **Ricontrolla** rifà il conto. **Log inviato** segna nel log che l'hai mandato, e si toglie premendolo di nuovo; c'è anche nella finestra dei log EDI.

**File › Quale categoria?…** mostra solo il confronto fra le categorie, anche durante la gara. Il controllo si spegne lì o in **Dati e categoria**: allora il punteggio dichiarato è quello di tutto il log.

**Log ancora da mandare.** All'avvio una finestra ricorda i log di gara finiti e non ancora segnati come inviati, con la scadenza e il tempo che resta (fino a 7 giorni dopo): **Apri il log**, **Log inviato** o **Ricordamelo la prossima volta**. Si spegne nella stessa finestra o in **Dati e categoria**.

### Preparare i log EDI per l'invio

**File › Prepara i log EDI per l'invio…** scrive subito un file EDI per ogni banda lavorata in `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (nella versione portatile in `profilo/EDI`; con **Cambia cartella…** ne scegli un'altra), più il rapporto `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, e li controlla come fanno i robot di correzione (robot IARU/ARI, VHFcc, rapporti UBN). In alto il riepilogo per banda: QSO, doppi, punti, punteggio, ODX, sezione e categoria. Sotto le segnalazioni, banda per banda e prima gli errori: locatori mancanti, non validi o a 4 caratteri; locatore diverso da quello delle banche dati (call history, MasterVHF, CALL3, vhf.csv: si vedono tutti e due) o da quello dato dalla stessa stazione su un'altra banda; locatore uguale al tuo; frequenza fuori dalla banda del file; doppi non segnati; QSO fuori dalle date o più lunghi della durata del contest; RST e progressivi mancanti, non numerici, ripetuti o con buchi; codice di modo che non torna con gli RST; nominativi non validi; intestazione incompleta (PCall, PWWLo, PSect, PBand, RName, e-mail in RHBBS, operatori per il multi-operatore, TName); punti, totali e ODX ricalcolati; distanze insolite sulle microonde. In Europa il locatore non si cambia durante il contest: un QSO inviato con un altro locatore, o file di bande diverse con PWWLo diversi, sono errori. Un clic su una segnalazione seleziona il QSO nel log (doppio clic sul log per correggerlo); poi **Ricontrolla e riscrivi**. Se la sezione del regolamento non è stata scelta, la finestra lo dice e **Dati e categoria…** la fa scegliere. **Apri cartella** mostra i file pronti da caricare sul sito del contest. Se hai cambiato a mano un file EDI il programma non lo riscrive da solo: chiede **Tieni il mio** o **Riscrivi**. Un file tenuto resta com'è anche se poi correggi il log; **Ricontrolla e riscrivi** chiede di nuovo.

**Dove si manda.** In alto ci sono l'indirizzo a cui mandare i log, la scadenza e le note del regolamento, con **Apri** per andare al sito o alla posta. Il programma non manda niente da solo. Se le bande scadono in giorni diversi, la colonna **Entro il**, accanto a ogni banda, dice la sua data; in alto e nel promemoria all'avvio c'è la più vicina. In gruppo nell'IAC c'è un file per ogni operatore e per ogni banda (capitolo 12).

**Sezione e dati della stazione.** La sezione si sceglie banda per banda nella tabella. **Stazione per banda…** tiene potenza, antenna, altezza e radio di ogni banda, e vale per tutti i contest; una casella vuota prende il dato unico della stazione. Se gli operatori scritti nel file non sono quelli che hanno fatto i QSO, una riga lo dice e **Usa chi ha fatto i QSO** li sistema; **Elenco della stazione** torna a quello di prima. Le scelte fatte banda per banda valgono solo per quel log; se cambi sezione o operatori in **Dati e categoria**, valgono quelli nuovi su tutte le bande.

**QSO a 0 punti.** I QSO «Non contare» escono come riga `ERROR`. Quelli fatti dopo la fine, oltre le 6 ore della categoria, senza locatore o col locatore a 4 caratteri dove ne servono 6 restano nel file con 0 punti, fuori dai totali.

Il controllo segnala anche: nominativo mai visto e quasi uguale a uno noto dallo stesso locatore, locatore diverso da quello solito di una stazione, nominativi di più di 14 caratteri, righe oltre 75 caratteri, lettere accentate, voci ripetute o fuori ordine nell'intestazione.

### Statistiche e verifica dei log

**File › Statistiche e verifica dei log…** crea pagine web da pubblicare: punteggio, QSO per ora e per banda, continenti, moltiplicatori, paesi e una mappa da ingrandire con paesi DXCC, call area, quadrati e gruppi IOTA. Nei contest con il locatore ci sono anche le distanze e i QSO più lontani. Le pagine si aprono anche senza Internet e si copiano così come sono su qualunque spazio web.

**Il contest aperto**: la pagina del tuo log.

**Una cartella di log**: i log Cabrillo, EDI o `.yalog` di più stazioni, per esempio quelli ricevuti da chi organizza una gara. Il programma riconosce il contest, ricalcola i punteggi e cerca ogni QSO nel log del corrispondente. Gli esiti sono:

| Esito | Significato |
|---|---|
| confermato | i due log concordano |
| non verificabile | l'altra stazione non ha mandato il log: il QSO vale |
| nominativo errato | il QSO è nel log di una stazione dal nominativo quasi uguale: annullato |
| scambio errato | lo scambio scritto non è quello trasmesso: annullato |
| non nell'altro log | l'altra stazione ha mandato il log, ma il QSO non c'è: annullato |
| banda diversa | le due stazioni l'hanno scritto su bande diverse: annullato |
| orario diverso | i due orari distano troppo: il QSO vale, con un avviso |
| non ammesso | fuori orario, banda non prevista o non permesso dal regolamento: annullato |

Differenza d'orario ammessa e penalità si scelgono nella finestra. L'RST non si confronta. Le righe QTC del WAE non si incrociano. La classifica è un calcolo del programma, non il risultato ufficiale del contest.

**Confronto fra 2–4 log dello stesso contest**: una pagina con punteggio e QSO ora per ora, QSO e moltiplicatori per banda, pause e stazioni collegate da uno solo. Per ogni stazione elenca i moltiplicatori mancati, con l'ora e il nominativo di chi li ha collegati. Va bene anche il tuo log di anni diversi. La pagina contiene i QSO di tutti i log confrontati: pubblicala solo se chi li ha fatti è d'accordo.

Sotto la mappa di ogni stazione, **Rivedi il contest** mostra i collegamenti nell'ordine in cui sono arrivati; con il cursore si va a un'ora precisa.

Nei contest CW la verifica elenca anche i caratteri copiati male più spesso, per esempio 5 scritto H: a ciascuno i propri nel rapporto privato, quelli di tutti nella pagina iniziale.

Il risultato va in `Documenti/YA-CONTEST/statistiche`: la cartella `sito` è da pubblicare; la cartella `rapporti-privati` ha un file per stazione con i suoi errori e **non va pubblicata**: si manda a ciascuno il suo. Nelle pagine non ci sono nomi, e-mail, indirizzi né locatori precisi della stazione, solo il quadrato (JN70).

I gruppi IOTA compaiono sulla mappa se hai scaricato l'elenco (**Impostazioni › Banche dati**): pieni quelli collegati sulla banda scelta, col solo contorno quelli collegati su altre bande. Nelle pagine finiscono solo i gruppi collegati, non l'elenco.

Lo stesso senza finestre, da riga di comando:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Il primo comando ha bisogno solo di `--statistiche`, il secondo di due log; il resto si può omettere.

## 15. Impostazioni, una finestra alla volta

### Bande di questa postazione

Si apre da sola la prima volta su ogni PC, mai durante un contest, e si riapre da **Impostazioni › Bande di questa postazione…** (anche dal menu **Aiuto**). Segna le bande che puoi usare da qui: le altre spariscono da pulsanti, avvisi degli spot e tabelle, ma non si bloccano.

- Se la radio va su una banda non scelta, il programma la segue, registra e lo dice una volta, con **Aggiungila** o **Nascondi**.
- I QSO già a log si vedono e contano sempre.
- Se chiudi la finestra senza rispondere restano tutte le bande.
- Per vedere sempre tutto spegni **Impostazioni › Nascondi le bande che questa postazione non usa**.

### Verifica guidata

In una nuova installazione si apre da sola al primo avvio; chi aggiorna vede invece, una volta sola, una guida breve con le sole **opzioni nuove**. Non si apre durante un contest. Si riapre quando vuoi da **Aiuto › Verifica guidata delle impostazioni…**, e quella breve da **Aiuto › Opzioni nuove di questa versione…**. Si vedono solo i passi che servono alle tue bande e ai tuoi apparati; **Mostra tutto** li mostra tutti e 16:

| Passo | Cosa controlla |
|---|---|
| Lingua | lingua di menu e finestre |
| Stazione | nominativo e locatore |
| Bande di questa postazione | le bande che usi da questo PC, e se il modulo VHF si apre da solo |
| Radio | collegamento CAT, con la prova «leggi frequenza e modo» (legge soltanto) |
| Trasmissione | PTT, CW e RTTY, con una prova in aria |
| Audio | scheda audio della radio, con la misura del livello (solo ascolto) |
| Messaggi F1–F6 | i primi sei messaggi |
| Avvisi in gara | modo o banda non ammessi, fine della gara, voci già collegate in grigio |
| Contest VHF | locatori, QSO a metà, spazio per il CQ, e la procedura guidata del modulo VHF |
| Cluster e rete | cluster, punteggio online e gli altri servizi |
| Rotore e amplificatore | solo se li comandi dal PC: bande di ogni rotore, fine corsa, settori vietati e la prova di 10° |
| Banche dati e ora | cty.dat, MASTER.SCP e l'orologio del PC |
| Copia di sicurezza | la cartella delle copie del log |
| Aggiornamenti | se cercarli e installarli da solo |
| Funzioni facoltative | scrittura libera, Spazio che salta i rapporti, riascolto degli ultimi 30 secondi, spot lontani nascosti: tutte spente di serie |
| Riepilogo | che cosa resta da controllare, e da dove cominciare: un contest, il log di stazione o il log di prova. Con **Fine** resta aperto il log che c'è |

Accanto a ogni passo c'è ✓ (a posto), **!** (da controllare) o **–** (non usato). **Avanti** (anche Invio) e **Indietro** si spostano; **Salta questo passo** va oltre e il riepilogo te lo ricorda; **Finisci dopo** (o Esc) chiude, e al prossimo avvio si riparte da lì; **Non mostrarla più** la spegne. Le scelte sono quelle delle finestre di questo capitolo: la guida apre le stesse finestre. Al primo avvio si spegne anche da **Impostazioni › Verifica guidata al primo avvio**. Nella guida breve **Finisci dopo** ricorda il passo, ma non si riapre da sola: la ritrovi in **Aiuto**. Si spegne da **Impostazioni › Opzioni nuove dopo un aggiornamento**.

> ATTENZIONE: Nel passo **Trasmissione** il pulsante TUNE trasmette davvero, per i secondi scelti. Collega prima un carico fittizio, o metti la potenza al minimo su una frequenza libera della banda della tua antenna. Parte solo con un clic o con la barra spaziatrice, mai con Invio; Esc lo ferma. Nel passo **Rotore e amplificatore** il pulsante **Prova: gira di 10°** muove davvero l'antenna, solo con un clic; **STOP** la ferma.

### Stazione

| Casella | Cosa fa |
|---|---|
| Nominativo | il tuo nominativo |
| Locatore (6 caratteri) | per distanze, azimut e contest VHF |
| Zona CQ, Zona ITU | ricavate dal nominativo (cty.dat) a ogni cambio; cambiale solo se operi da un'altra zona |
| Sezione / stato (ARRL, RAC…) | stato o sezione per USA e Canada; tutti gli altri «DX», che si compila da solo |
| Provincia | sigla della provincia (es. NA): ARI DX, 40/80, contest italiani |
| Codice ASC Sezione ARI | es. C08: va nel campo LOCATION per ARI Sezioni e 40/80; vuoto = non socio (NM) |
| Club e numero socio | per i contest di club (es. INORC 123, MF 456); vuoto = progressivo |
| Riferimento IOTA | solo se trasmetti da un'isola (es. EU-031) |
| Potenza (W) | |
| Antenna | |

Con OK il contest si riapre e i punti si ricalcolano.

### Radio, keyer e audio

**Radio (CAT con Hamlib)**

| Casella | Di serie | Cosa fa |
|---|---|---|
| Collegamento | nessuna radio | capitolo 10 |
| Radio | | modello dall'elenco di Hamlib |
| Porta COM del CAT | | solo per porta COM/USB |
| Indirizzo IP della radio | | solo per la rete LAN |
| Porta di rete | 0 | 0 = standard (Icom 50001, Kenwood 60000) |
| Utente della radio | | Icom: utente del menu Rete della radio; Kenwood: amministratore o utente KNS |
| Password della radio | | |
| Audio dalla rete | spenta | ricezione e trasmissione audio via LAN |
| Account Kenwood | amministratore | tolto = utente registrato KNS (il TS-990S ha un solo account) |
| Velocità | 19200 | baud della porta CAT |
| Porta condivisa (ponte interno) | accesa | necessaria quando CAT, PTT e keying stanno sulla stessa porta |
| Indirizzo rigctld | 127.0.0.1:4532 | |
| Cartella di Hamlib | vuota | vuota = libhamlib nella cartella del programma e nei percorsi standard |
| DATA significa | secondo il contest | che cosa vuol dire il modo DATA della radio: secondo il contest, RTTY o SSB (capitolo 10) |
| Se il CAT cade | acceso | frequenza in rosso, conferma della banda al primo QSO e QSO segnati da rivedere (capitolo 10) |

**Tasto Invio** (capitolo 5)

| Casella | Di serie | Cosa fa |
|---|---|---|
| Con Invio | ESM | ESM come N1MM, o stile CT/QARTest |
| Scrittura libera | spento | tutto il QSO nel campo del nominativo, in qualsiasi ordine (capitolo 5) |
| Con Spazio | spento | Spazio salta i rapporti già scritti (59, 599); Tab passa sempre per tutti i campi |
| Run/S&P automatico | acceso | F1 mette in RUN, girando il VFO via dal CQ si passa in S&P; solo in HF |
| Cambio di stazione in S&P | acceso | girando il VFO il nominativo non ancora chiamato si toglie dal campo; solo in HF, oltre 300 Hz in CW e RTTY e 1 kHz in fonia |
| Paese sconosciuto | acceso | avvisa se cty.dat non conosce il nominativo |
| Con e senza /P | acceso | avvisa se la stazione è già a log con o senza /P, /QRP, /M, /A |
| Manca un pezzo | acceso | con ESM in RUN, nei contest col locatore, Invio chiede solo quello che manca: LOC? o NR? |
| Doppi in RUN | acceso | con ESM Invio lavora anche i doppi; spento, manda il tasto con «QSO B4» (di serie F7) |
| Modo o banda non ammessi | acceso | avviso sotto i campi, guardando la banda in uso; il QSO si registra lo stesso |
| Fine della gara | acceso | conto negli ultimi 15 minuti; i QSO fatti dopo valgono 0 |
| QSO a metà in VHF | acceso | da 50 MHz in su Alt+A li mette nell'elenco «Da finire» |
| Operatori in gruppo | acceso | nell'IAC, la riga «Operatore» sotto i campi e le stazioni da rifare (capitolo 12) |
| Locatore mai sentito | acceso | segna i QSO col locatore proposto e non confermato |
| Locatore e paese | acceso | avvisa se in quel quadrato non si conoscono stazioni di quel paese; non nei contest via Luna |
| Nominativi in attesa in CW | spento | in RUN, con un nominativo in attesa, Invio chiude il QSO e chiama il prossimo in un messaggio solo |
| QSO incompleto | avvisa che il QSO non è valido | con Ctrl+Invio: chiede, oppure salva e consuma il numero |

**Trasmissione**

| Casella | Di serie | Cosa fa |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) | 50 | 0–1000; si cambia per banda nella Tabella per banda |
| Ritardo PTT → RTTY (ms) | 150 | 0–2000 |
| Coda del PTT (ms) | 30 | 0–2000; si cambia per banda nella Tabella per banda |
| Trasmissione letta dalla radio | accesa | chiede alla radio se sta trasmettendo, anche col PTT del microfono o il pedale; spegnila se la radio risulta sempre in trasmissione |
| IC-9700: MAIN e SUB | acceso | log, numeri e rotore restano sul MAIN (capitolo 10); spento, seguono il ricevitore scelto sulla radio |
| Tempo massimo di trasmissione (s) | 120 | 0–3600; ferma messaggi e PTT del programma rimasti in aria. 0 = nessun limite, sotto i 15 vale 15 (capitolo 10) |
| Porta PTT (DTR/RTS) | vuota | capitolo 10 |
| Manipolazione CW | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer | vuota | vuota = porta del PTT se il PTT è su DTR/RTS di un'altra porta (interfaccia a due linee: DTR = CW, RTS = PTT), altrimenti porta del CAT |
| Velocità CW (WPM) | 28 | 10–60; poi si cambia con PagSu/PagGiù |
| Peso del CW | 50 | 25–75 |
| Audio e PTT via TCI | spenta | SunSDR / ExpertSDR: messaggi vocali, AFSK e TUNE in RTTY via TCI, PTT compreso |
| Indirizzo TCI (host:porta) | 127.0.0.1:40001 | |
| TUNE (secondi) | 5 | 1–60 |
| Numeri tagliati in CW | solo 5NN | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» nel progressivo inviato (es. 001 → TT1) |
| Trasmissione RTTY | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK | vuota | capitolo 8 |
| Tono mark (Hz) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (di serie acceso), il pulsante **Tabella per banda…** (transverter, amplificatore, tempi del PTT e preamplificatore di ogni banda), SDR sulla IF della radio e il transverter dell'SDR: capitolo 10.

**Filtri della radio**

| Casella | Di serie | Cosa fa |
|---|---|---|
| Filtro per ogni modo | acceso | a ogni cambio di modo la radio prende il filtro di quel modo |
| CW, stretto / largo (Hz) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) | 250 / 500 | 200–3000, attorno ai toni |
| SSB, stretto / largo (Hz) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW**

| Casella | Di serie | Cosa fa |
|---|---|---|
| Decodificatore CW | acceso | testo CW dall'ingresso audio |
| DeepCW | acceso dove c'è | grigia se il modello o ONNX Runtime non ci sono (pacchetto Windows 7) |
| Numeri abbreviati | acceso | nel progressivo ricevuto N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) | 500 | larghezza usata quando la radio non comunica la sua: il decodificatore cerca lì e la cascata la mostra |
| Pitch CW (Hz) | 600 | tono del CW in ricezione impostato sulla radio |
| Nominativo dal decodificatore | acceso | in S&P il nominativo riconosciuto va da solo nel campo vuoto; in RUN è solo proposto |
| Decodifica guidata da MASTER.SCP e call history | acceso | nominativi del decodificatore e degli skimmer (CW e RTTY) confrontati con MASTER.SCP, call history, log e band map; incerti con «?», testo ricevuto mai riscritto |
| Skimmer audio (banda passante del ricevitore) | acceso | decodifica insieme tutti i CW dentro il filtro della radio e li mette nella band map (SKM) |
| Canali dello skimmer audio | 8 | segnali decodificati insieme (1–16) |
| SNR minimo dello skimmer audio (dB) | 10 | 4–30; più basso = più segnali deboli ma più errori |

**Audio**: **Ingresso (dalla radio)** e **Uscita (verso la radio)**, di serie le schede predefinite. Poi la **riduzione del rumore in SSB** (RNNoise, spenta di serie), l'**Uscita per l'ascolto** (le cuffie o gli altoparlanti **del PC**: l'audio ripulito si sente solo lì, non dalla radio; per il riascolto va scelta), la **Miscela** (70 %) e la **Riserva audio** (30 ms), il **Riascolto degli ultimi 30 secondi** (spento di serie) e il **Registratore dei QSO**: capitolo 9.

**Schermo**: **Disegno software** per finestra nera, sfarfallio o blocchi con driver video vecchi; vale dal prossimo avvio.

**Amplificatore**: Modello, Porta COM dell'ampli, Velocità (0 = standard del modello), Indirizzo IP (ampli in rete; vuoto = porta COM), Porta di rete (0 = standard), Banda automatica (di serie accesa), Pannello SPE Expert (di serie acceso).

**SO2R (dispositivo OTRSP)**: Dispositivo (di serie nessuno), Porta COM del dispositivo, Velocità (9600), Cuffie (di serie solo la radio col fuoco), Banda al dispositivo (spenta) e il pulsante **Prova manuale…**. Dettagli nel capitolo 10, «SO2R: dispositivo OTRSP».

**Rotori d'antenna**: finestra a parte (**Impostazioni › Rotori d'antenna…**), con la linguetta Opzioni (rotazione automatica, avviso fuori dal fascio, settori vietati in rosso) e quattro linguette Rotore (capitolo 10).

### Rete

| Sezione | Caselle |
|---|---|
| Cluster / RBN / skimmer | Cluster (elenco o indirizzo tuo), Indirizzo tuo n. 1 e n. 2, Connetti all'avvio |
| Band map | ordine, spazi liberi con colore e distanze; Tieni gli spot scritti da persone (30 minuti) e Tieni gli spot automatici (30 minuti), da 5 a 240; distanza del CQ dai 50 MHz in su, da una voce debole (3000 Hz) e da una fortissima (10000 Hz); Frequenza di chiamata (avviso, acceso); Distanza per «Nascondi oltre… km» (800) (capitolo 11) |
| Altri programmi | Messaggi UDP come N1MM, Destinazione e RadioInfo subito oltre (Hz); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (spento), Porta UDP, Indirizzo multicast |
| Punteggio online | Questo contest, Tutti i contest, Ogni (minuti), contestonlinescore.com con Nominativo e Password COSB, contestscope.com, contest.run con Utente e Password, Altri server con Utente e Password, Ultimo invio e Invia ora |
| Aggiornamento automatico | Cerca da solo le versioni nuove; Versione nuova (scaricala e installala quando chiudo il programma); Questa installazione: tipo, ultimo controllo ed eventuale comando a mano (capitolo 2) |
| Backup | Cartella di copia; Senza cartella (proponila quando apro un contest nuovo); Log di una versione più nuova (avviso, acceso) |
| Club Log | Invia i QSO, Anche nei contest, E-mail, Password, Nominativo del log, Chiave API |
| QRZ.com | Cerca i nominativi, Utente, Password, Invia i QSO al logbook, Anche nei contest, Chiave API del logbook |
| QLog | Invia i QSO a QLog, Metodo (Database o UDP), File qlog.db e Sfoglia, Copia di sicurezza, Schemi più recenti, Indirizzo UDP di QLog, Prova |
| Multi-operatore | Collega più postazioni, Questa postazione, Nome, Indirizzo della principale, Porta TCP, Parola segreta, PC di fiducia, Regole di trasmissione, Trasmettitore; Rete caduta (striscia in alto, accesa); TX VIETATO (riquadro rosso sopra il log, acceso); CQ automatico e QSO degli altri (acceso) |

Il significato è nei capitoli 11, 12 e 13.

### Macro e messaggi vocali

Sezioni **Macro CW** e **Macro RTTY** (12 righe ciascuna; nella sezione RTTY anche **A capo automatico**) e **Fonia (SSB)**, ognuna anche **in S&P** (facoltativa: vuoto = lo stesso messaggio di RUN): capitoli 6 e 9. Col tasto destro su un pulsante F si cambia un messaggio solo.

### I menu in breve

| Menu | Voci |
|---|---|
| File | Nuovo contest, Apri log, Log di stazione, Log di prova, Cancella il log di prova, Apri cartella dei log; **Esporta** (Cabrillo, ADIF, EDI, CSV, etichette QSL, riepilogo); **Importa** (log Cabrillo, ADIF o EDI, definizione N1MM, macro N1MM); Invia i QSO a LoTW e QRZ; Copia questo contest nel log di stazione; Invia tutto il log a Club Log; Invia tutto il log a QLog; Prepara i log EDI per l'invio; Prepara il Cabrillo per l'invio; Quale categoria?; Verifica del regolamento; Esci (Alt+E); Statistiche e verifica dei log |
| Modifica | Annulla ultima modifica al log (Ctrl+Maiusc+Z); Modifica QSO selezionato o l'ultimo (Ctrl+Maiusc+S); Cancella QSO selezionato (Canc); Non contare / conta di nuovo il QSO selezionato (X-QSO); Chiedi prima di cancellare sì/no; Metti in attesa il nominativo scritto (Alt+A); Nota per il QSO in corso (Alt+N); Cambia il rapporto ricevuto (Alt+V); Cambia il rapporto inviato (Alt+Maiusc+V) |
| Visualizza | Moltiplicatori per banda e per modo (Ctrl+M); Ore di attività e pause (Ctrl+O); Andamento del rate (Ctrl+R); Postazioni in rete e messaggi (Alt+J); Scrivi un messaggio alle postazioni (Alt+G); Punteggio (Alt+S); Band map mostra/nascondi (Ctrl+A); Panadapter (SDRplay / IC-7610); Log sopra e spettro sotto; Apri il modulo VHF; Riduzione del rumore in SSB (Ctrl+Maiusc+N); Filtro della radio stretto / largo (Ctrl+Maiusc+F); Mappa nei contest VHF sì/no; Righe del log (tutte, ultime 5, 10, 15, 20); Disposizione pannelli; Caratteri e dimensione; **Tema** (i sei temi di NBMODES più Arancione, Verde e Rosso); Aperture di banda (dagli spot); Dove mi sentono (RBN) |
| Impostazioni | Stazione; Dati e categoria di questo contest; Operatori, ognuno col suo nominativo; Verifica guidata al primo avvio sì/no; Opzioni nuove dopo un aggiornamento sì/no; Bande di questa postazione; Nascondi le bande che questa postazione non usa sì/no; Modulo VHF da solo nei contest VHF sì/no; Radio, keyer e audio; Rotori d'antenna; Rete; Macro e messaggi vocali (con il pulsante per la cartella `voce`); **Banche dati** (scarica cty.dat e MASTER.SCP, apri la cartella `dati`, elenco IOTA: pagina dei download e cartella, ricarica le banche dati) |
| Aiuto | Manuale d'uso (Maiusc+F1; ricerca nel testo Ctrl+F, punto successivo F3), Manuale in PDF, Tasti rapidi (Alt+H); Verifica guidata delle impostazioni; Opzioni nuove di questa versione; Bande di questa postazione; Regolamenti cambiati, Controlla adesso i regolamenti; Aggiornamenti del programma (Controlla adesso, Installa ora, Torna alla versione precedente, controllo automatico, installazione alla chiusura, versioni di prova); file di diagnosi; Informazioni e crediti; Registro dettagliato |

## 16. Tasti rapidi

| Tasto | Cosa fa |
|---|---|
| Invio | ESM o registrazione stile CT (capitolo 5); dopo un clic sul log torna al campo nominativo |
| Ctrl+Invio | registra anche se un campo non passa il controllo; con lo scambio incompleto chiede (capitolo 5) |
| Spazio, Tab | campo successivo, rapporti compresi; con la scrittura libera, nel nominativo Spazio separa i pezzi |
| Maiusc+Tab | campo precedente |
| Alt+V / Alt+Maiusc+V | va al rapporto ricevuto / inviato, con la seconda cifra già scelta |
| Ins | suo nominativo + scambio (in fonia F5 + F2); a campo vuoto ripete lo scambio dell'ultimo QSO |
| + (anche del tastierino) | stile CT: F3 (TU) e registra |
| F1–F12 | macro CW/RTTY o messaggi vocali |
| Esc | ferma la trasmissione (anche TUNE e coda dei messaggi vocali), ovunque sia il fuoco |
| Ctrl+F1 / Ctrl+F2 | modo avanti / indietro fra quelli del contest (come QARTest) |
| Alt+F1 / Alt+F2 | banda avanti / indietro fra quelle del contest e di questa postazione |
| Alt+F9 / Alt+F10 | velocità CW −2 / +2 WPM |
| Ctrl+T | tune (solo in CW) |
| Ctrl+Home / Ctrl+Fine | primo / ultimo QSO del log |
| Alt+E | esce dal programma; in gara, in trasmissione o con un QSO scritto a metà chiede prima (**Chiudi** C, **Resta** R) |
| Ctrl+A | fa apparire o scomparire la band map / cluster |
| Ctrl+O | ore di attività e pause (capitolo 5) |
| Ctrl+B / Ctrl+Maiusc+B | gira i rotori della banda verso la stazione / ferma tutti i rotori |
| Ctrl+Maiusc+F | filtro della radio stretto / largo in CW, RTTY e SSB (capitolo 10) |
| Ctrl+Maiusc+N | riduzione del rumore in SSB (RNNoise) accesa / spenta; si sente solo dalle cuffie collegate al PC (capitolo 9) |
| Alt+F3 | spot al cluster del nominativo nel campo; a campo vuoto, dell'ultimo QSO con la sua frequenza, se ha meno di 10 minuti |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: il proprio nominativo sulla frequenza attuale (chiede conferma dove il programma sa che è vietato; negli altri contest controlla tu) |
| Alt+T | comando al cluster |
| Alt+N | nota per il QSO in corso (resta nel log) |
| Ctrl+Maiusc+S | modifica il QSO selezionato o l'ultimo (progressivo inviato) |
| Alt+R / Alt+S / Alt+Z / Alt+M | porta in vista il riquadro Punti (rate, sommario, zone, moltiplicatori) |
| Ctrl+R | finestra «Andamento del rate» (QSO per ora, migliori 60/10 minuti, proiezione, obiettivo) |
| Ctrl+M | finestra dei moltiplicatori per banda e per modo |
| Alt+W | cancella la riga di inserimento |
| Alt+U | RUN / S&P |
| Ctrl+Q | torna alla frequenza e al modo del CQ, in RUN |
| Alt+A | in RUN mette in attesa il nominativo scritto e libera il campo; da 50 MHz in su, se gli hai già risposto, lo mette fra i QSO da finire |
| Alt+D | in gruppo nell'IAC, con **Copia dal log precedente** aperto: la prima stazione da rifare va nei campi (capitolo 12) |
| Alt+O / Alt+P / Alt+X | con un avviso del modulo VHF a video, sulla prima riga: Vai, Rispondi, Sposta, Riprova o Scrivi in chat / aspetta 5 minuti (solo sked) / chiudi |
| Alt+Y / Alt+Maiusc+Y | riascolta gli ultimi 30 secondi ricevuti / li salva in un file (capitolo 9) |
| Alt+J, Alt+I | multi-operatore: postazioni in rete e messaggi, apre e chiude (capitolo 12) |
| Alt+G | multi-operatore: scrive un messaggio a tutte le postazioni o a una sola |
| Ctrl+Maiusc+Z | annulla l'ultima modifica al log |
| Ctrl+Z | sessione QTC (contest WAE): ricezione, poi trasmissione, poi chiusa |
| Alt+Q | finestra QTC del WAE: ricezione, o invio della serie da fuori Europa |
| Maiusc+Alt+Q | chiede «QTC?» in CW o RTTY |
| Ctrl+K, Alt+K | in CW la tastiera CW; in RTTY il riquadro del testo libero |
| Ctrl+Su / Ctrl+Giù | spot precedente / successivo non doppio, non incerto e non nascosto dai filtri (passa in S&P; non in trasmissione) |
| PagSu / PagGiù | velocità CW ±2 WPM |
| Ctrl+PagSu / Ctrl+PagGiù | RIT ±100 Hz |
| Alt+L | rotore verso la stazione |
| Alt+Maiusc+L | rotore, percorso lungo |
| Canc (sul log) | cancella il QSO selezionato, dopo conferma |
| Alt+H | finestra dei tasti rapidi (anche **Aiuto › Tasti rapidi**) |

**Comandi nel campo nominativo** (come QARTest: si scrivono e si conferma con Invio):

| Comando | Effetto |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | cambia modo |
| BM | fa apparire o scomparire la band map (= Ctrl+A) |
| RPT / NORPT | CQ automatico acceso / spento: con RPT acceso, in RUN, F1 (o Invio col campo vuoto) fa partire il CQ, che si ripete da solo dopo una pausa di 3 s dalla fine del messaggio; si ferma appena si scrive un nominativo, se cambi frequenza, con Esc, con un'altra macro, passando in S&P, se il messaggio non parte o con NORPT |
| RPTn | come RPT con una pausa di n secondi (es. RPT5), che resta come impostazione |
| CWABBREV o CWA | numeri abbreviati nel progressivo CW, a ogni comando il passo successivo: nessuno → 0 = T → 0 = T e 9 = N |
| NOCWABBREV o NOCWA | progressivo CW con le cifre (599 resta 5NN) |
| LEADINGZERO o LZ / NOLEADINGZERO o NOLZ | progressivo CW con o senza zeri iniziali (001 / 1) |
| IMPORTCAB | importa un log Cabrillo, ADIF o EDI |
| RUN / MULT | questo PC è RUN (TX1) o MULT (TX2); con un PC solo vale per i QSO che seguono, se la categoria ha due segnali |
| OPON | cambia l'operatore attuale (va nei QSO, anche in quelli di WSJT-X); aprendo un altro log si torna a quello della stazione. Nell'IAC sceglie l'operatore del gruppo, che porta il suo nominativo |
| CLEARLOG | cancella tutti i QSO e i QTC del log, dopo aver scritto CANCELLA per conferma. Prima ne fa una copia accanto al log (restano le ultime 5): se la copia non riesce non cancella niente. In multi-operatore solo dalla postazione principale |
| SAVELOGX | copia del log nella radice dell'unità X (solo Windows), es. SAVELOGE; se non riesce lo dice |
| un numero | QSY: frequenza in kHz (o solo i kHz dentro la banda attuale) |

| Mouse | Dove | Cosa fa |
|---|---|---|
| clic / tasto destro | pulsante del modo | modo successivo (in HF anche RTTY) / tutti i modi |
| tasto destro | pulsante F | apre la macro di quel tasto, nella serie in uso (RUN o S&P) |
| clic | banda nella striscia | QSY su quella banda |
| clic / Ctrl+clic | stato dell'ampli | OPER/STBY / reset degli allarmi |
| tasto destro | stato dell'ampli (SPE Expert) | pannello dell'Expert |
| doppio clic | riga del log | modifica il QSO |
| clic / tasto destro | stazione fra i QSO «Da finire» | rimette frequenza, modo e campi / gira l'antenna o la toglie |
| clic / tasto destro | «↺ 30 s» nella barra in basso | riascolta gli ultimi 30 secondi / li salva in un file |
| clic | nominativo nel Check partial | nel campo nominativo |
| clic | spot | QSY, modo dello spot, nominativo, S&P; un secondo clic su uno spot «UP 2» accende lo split |
| clic | segno «CQ» nella band map | torna al CQ, come Ctrl+Q |
| clic / Maiusc+clic / tasto destro | Testo ricevuto | nominativo / scambio / lettere ↔ cifre |
| Ctrl+clic | nominativo nel Testo ricevuto (CW e RTTY) | in attesa (capitolo 5) |
| tasto destro | Testo ricevuto in CW, o lontano dalle parole in RTTY | menu «Cancella il testo» |
| tasto destro | band map | toglie lo spot sotto il mouse, quelli della banda o tutti; «… è di…» |
| tasto destro | riga del log | modifica il QSO |
| Ctrl+tasto destro | riga del log | menu di quel QSO: modifica, non contare, cancella, «… è di…», riascolta; e righe a vista |
| tasto destro | spazio vuoto del log | righe a vista; per il QSO selezionato: modifica, non contare, cancella, «… è di…», riascolta |
| clic su − e +, rotella | velocità CW accanto a TUNE | ±1 WPM |
| clic, rotella | cascate | capitoli 7 e 8 |

## 17. Regolamenti: controllo mensile e contest inclusi

### Contest inclusi

Le definizioni sono 435 file JSON in `data/contests/`; l'elenco completo, con codice Cabrillo, modi e stato delle regole, è in `docs/CONTEST.md`. Ogni definizione viene dal regolamento ufficiale; quelle segnate «da verificare» (una cinquantina) vanno confrontate con il regolamento prima della gara. Gli elenchi dei valori ammessi (province, stati, sezioni, contee…) sono in `data/lists/`; nella stessa cartella si possono aggiungere i file `.sec` di N1MM e `.mlt` di QARTest.

### Controllo mensile

Una volta al mese, due minuti dopo l'avvio e senza disturbare, il programma scarica le pagine ufficiali dei regolamenti (301 contest hanno l'indirizzo) e le confronta con la volta prima. Il primo controllo registra solo la situazione di partenza.

- **Aiuto › Controlla adesso i regolamenti**: controllo subito (qualche minuto).
- **Aiuto › Regolamenti cambiati…**: data dell'ultimo controllo e i contest la cui pagina è cambiata; clic su una riga apre la pagina ufficiale. Ricontrolla il regolamento e, se serve, punti e moltiplicatori.

Se ci sono regolamenti cambiati, un messaggio nella barra in basso lo dice.

## 18. Problemi e file di diagnosi

### Errori

Un errore imprevisto non chiude il programma: la trasmissione si ferma, compare l'avviso **Errore imprevisto** col motivo e si continua.

Gli errori si scrivono in `errori.log` nella cartella `diagnosi` del profilo (**Aiuto › Apri cartella della diagnosi**). Oltre 2 MB il file diventa `errori.log.1` e se ne apre uno nuovo.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** salva uno zip dove scegli, con:

- `sistema.txt`: versione, sistema, processori, AVX2, audio, DeepRTTY, DeepCW, contest, QSO, banche dati, radio;
- `errori.log` (e `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: le impostazioni senza password, chiavi, e-mail, utenti e indirizzi.

Niente parte da solo: lo zip lo mandi tu se vuoi.

### Registro dettagliato

**Aiuto › Registro dettagliato › Acceso** scrive in `dettaglio.log` (cartella `diagnosi`) cosa fa il programma, con tempi ed errori. È spento di base: accendilo, ripeti il problema e crea il file di diagnosi. Nello stesso menu scegli gli argomenti (radio, audio, rete, panadapter, contest) e cancelli il registro.

L'argomento **Tutti gli spot e la band map** scrive ogni riga del cluster, gli spot scartati col motivo, le stazioni spostate, i segni SSB? e i clic. Sono tante righe: se non servono, spegnilo.

Le ore sono in UTC e le righe uguali e ravvicinate si contano. Restano al massimo 4 file da 5 MB. Password, chiavi ed e-mail si tolgono e il locatore si accorcia a 6 caratteri; restano i nominativi e i messaggi trasmessi.

Se il programma non si apre, avvialo con `--verboso`: registra tutto dal primo istante, solo per quella volta. Il modulo VHF scrive in `dettaglio-vhf.log`.

### Problemi frequenti

| Problema | Cosa fare |
|---|---|
| «il PTT non è pronto» | la porta del PTT non c'è o la radio non risponde: controlla cavo e **PTT** in Impostazioni › Radio. Al messaggio dopo il programma riprova |
| «Hamlib non trovata» | Windows: Hamlib è nel pacchetto; Linux: installa `libhamlib4`; macOS: Hamlib da Homebrew; oppure scrivi la **Cartella di Hamlib** |
| «La porta del CAT è aperta da Hamlib» | accendi **Porta condivisa (ponte interno)** per usare DTR/RTS sulla stessa porta |
| «CAT perso», frequenza in rosso | la radio non risponde: controlla cavo, alimentazione e porta. Il log continua; conferma la banda al primo QSO (capitolo 10) |
| «PTT non rilasciato: controlla la radio» | guarda se la radio è ancora in trasmissione e, se serve, spegnila; Esc ritenta. Spesso è radiofrequenza nel cavo USB (capitolo 10) |
| la porta seriale non si apre su Linux | aggiungi l'utente al gruppo `dialout` |
| RTTY in FSK non trasmette | controlla porta e linea FSK, oppure scegli AFSK |
| «WSJT-X non collegato» | la porta 2237 è usata da un altro programma: usa l'indirizzo multicast 224.0.0.1 |
| decodificatore CW non disponibile | l'ingresso audio può essere occupato: il programma riprova 5 volte; controlla l'**Ingresso** audio |
| finestra nera, sfarfallio, blocchi | **Disegno software** in Radio, keyer e audio; oppure avvia con `--render=software` (o `--render=wgl` per OpenGL) |
| il PC è lento col decoder C | la modalità leggera parte da sola sui PC senza AVX2 con 1–2 processori; la variabile `YA_DEEPRTTY=low` la forza, `full` la toglie |
| «Nessuna banca dati» | copia Master.dta, MASTER.SCP o call history nella cartella `dati`, o scarica MASTER.SCP dal menu |
| «Cluster non collegato» | scegli un nodo e accendi **Connetti all'avvio**; serve il nominativo in Stazione |

### Prove senza radio

Le variabili d'ambiente `YA_RTTY_WAV` e `YA_CW_WAV`, con il percorso di un file WAV, fanno da audio della radio, in tempo reale e a ripetizione: servono a provare i decodificatori RTTY e CW senza radio.

## 19. Licenza e crediti

YA-CONTEST è software libero: GNU General Public License v3.0 o successiva (file `LICENSE`). Nessuna garanzia. Autore: IC8TEM.

| Parte | Crediti |
|---|---|
| Motore RTTY | IonoTTY di OK2ZAW (GPL-3) |
| Decoder C | DeepRTTY di e04, eseguito come in IonoSpotter |
| Decodificatore e cascata CW | CWKey di IZ0JNY (GPL-3), co-sviluppo IC8TEM; tavolozza da IP-TRX-CTRL di IC8TEM |
| DeepCW | rete di e04 (deepcw-engine, MIT), porting in C# di IZ0JNY, con ONNX Runtime (MIT, Microsoft) |
| CAT e rotori | Hamlib (LGPL-2.1) |
| Rotori e CALL3 | idee e driver da YA-ROT di IC8TEM |
| Icom in rete | porting da wfview (GPL-3), a sua volta basato su kappanhang (HA2NON, ES1AKOS, W6EL) |
| Scopio Kenwood e Yaesu | manuali dei comandi Kenwood; formati (solo i dati) da wfview e n1mm-scope-bridge di N0RC (GPL-3), Yaesu_ACC_Spectrum di MM5AGM (GPL-3), open890 e ts890-n1mm-spectrum di G4IVV (MIT) |
| Stazione remota IP-TRX-CTRL | protocollo, cifratura, abbinamento, codec e scopio Icom ripresi da IP-TRX-CTRL di IC8TEM (AGPL-3.0, riusato dall'autore in YA-CONTEST sotto GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), da libopus di Xiph.Org e altri |
| Italab | da PC Controller 1K di IC8TEM |
| Ringraziamenti | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Idea | Grazie a IU1DOF Mario per l'idea |
| Audio | miniaudio |
| Riduzione del rumore in SSB | RNNoise 0.1.1 di Jean-Marc Valin, Xiph.Org e Mozilla (BSD-3-Clause, file `RNNOISE-BSD.txt`) |
| Paesi | cty.dat di AD1C (country-files.com) |
| Zone CQ e ITU | HB9HIL/hamradio-zones-geojson (MIT) |
| Mappa delle statistiche | coste e confini Natural Earth (pubblico dominio); stile della mappa e call area da YA-PROP di IC8TEM (GPL-3), aree ricavate dal sito di Tim Makins EI8IC |
| Invio a QLog | formato del database e dei messaggi UDP ricavato dal codice di QLog di OK1MLG (GPL-3) |
| Interfaccia | Avalonia (MIT); caratteri Inter e Roboto Mono (SIL Open Font License) |
| Idee per l'RTTY | MMTTY (AFC, ATC, cascata), 2Tone di G3YYD (raised cosine, mute di un tono, Repeat Match) |
| Messaggi vocali | come WavPTT |
| Modulo VHF | chat ON4KST e aircraft scatter da NBMODES-IC8TEM (GPL-3, IC8TEM); formato del protocollo ON4KST da KST4Contest di DO5AMF (GPL-3); formato UDP di AirScout di DL2ALF; bande dal nome in chat, idea ed esempi da wtKST di DL2ALF e DL8AAU (GPL-3); terreno Copernicus DEM (DLR, Airbus, UE/ESA) |
| Ispirazione | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Regole dei contest | dai regolamenti ufficiali degli organizzatori |

**Aiuto › Informazioni e crediti** mostra versione e crediti dentro il programma.

## 20. Modulo VHF: chat ON4KST e aircraft scatter

Il modulo VHF è un secondo programma, **YA-CONTEST-VHF**, pensato per un secondo schermo durante i contest VHF/UHF. Si installa insieme a YA-CONTEST (nel menu Start: «YA-CONTEST VHF») ma parte solo se YA-CONTEST è già avviato: altrimenti un avviso e si chiude. Se ne apre uno solo per volta: aprendolo di nuovo un avviso ti dice che c'è già. Così il programma principale resta leggero. Nei contest VHF che usano una delle bande di questa postazione si apre da solo, senza prendere la tastiera, e si chiude insieme al programma. Nei contest che hanno anche bande HF si apre solo quando la radio va su una di quelle bande da 50 MHz in su. Se lo chiudi tu, non torna finché non cambi contest. Si apre anche da **Visualizza › Apri il modulo VHF**; si spegne da **Impostazioni › Modulo VHF da solo nei contest VHF**.

> NOTA: Il collegamento fra i due programmi è locale (127.0.0.1, porta 12071). Si attiva in **Impostazioni › Rete… › Collegamento modulo VHF** (acceso di serie).

### Cosa prende da YA-CONTEST

- il tuo nominativo e il tuo locatore, il contest e le sue bande;
- il log: chi hai già collegato e su quali bande;
- la banda della radio;
- il nominativo che stai scrivendo nel campo: se è nella chat, diventa la stazione scelta.

Dal modulo puoi mandare a YA-CONTEST il nominativo scelto (**Metti nel campo**, o doppio clic sull'utente) e far girare il rotore verso di lui (**Gira il rotore**); dagli sked anche la frequenza e il modo (vedi **Sked** più sotto). Il locatore entra come proposto, da confermare. Se nei campi c'è un QSO completo non registrato, il primo comando avvisa e il secondo va; in trasmissione il comando non viene eseguito.

### Procedura guidata del modulo VHF

**Procedura guidata**, accanto a **Impostazioni…**, imposta il modulo una pagina alla volta: collegamento, chat, avvisi, aerei, antenna, giro d'ascolto, terreno e tropo, panadapter, funzioni facoltative. Mostra solo le pagine utili alle bande del contest e agli apparati collegati; **Mostra tutto** le mostra tutte.

- **Avanti** conferma e salva la pagina; **Salta** la lascia com'era.
- **Finisci dopo** (o Esc) esce e tiene quello che hai confermato; **Annulla** rimette tutto com'era.
- **Prova la chat** e **Prova le fonti** partono solo col clic.
- La prima volta una riga in alto la propone, mai durante un contest: **Comincia** la apre, **Togli questa riga** la toglie per sempre.

### Chat ON4KST

Serve un account su on4kst.org (nominativo e password). Scrivili nella **Procedura guidata** o in **Impostazioni…** del modulo; la password viaggia in chiaro, quindi usane una solo per la chat. La stanza si sceglie da sola in base alla banda (50/70 MHz, 144/432 MHz, microonde…) oppure a mano, ed è sempre scritta nella barra di stato. Se cambi banda e ne serve un'altra compare **Passa a …**: si cambia solo se lo premi.

- A sinistra i messaggi: in arancione quelli per te, in giallo quelli della stazione scelta, in grigio i tuoi.
- A destra gli utenti con locatore, distanza IARU in km, azimut, prossima finestra di aircraft scatter (✈) e bande già collegate. In **verde** chi è da collegare sulla banda attuale, in **grigio** chi hai già collegato; in corsivo chi è assente. **Nascondi già collegati** li toglie dall'elenco. Molti scrivono le bande nel nome («Ronny 2m-9cm», «23/13/6/3», «SWL»): il modulo le mostra dopo un «+», e in **azzurro** chi dichiara solo altre bande. Sopra l'elenco scegli l'ordine (nominativo, azimut, distanza), la distanza massima in km, **Nascondi assenti** e **Solo questa banda**; chi non dichiara bande resta sempre in elenco.
- **Invio** manda il messaggio; con **Diretto a …** acceso diventa un «/cq NOMINATIVO …» per la sola stazione scritta lì accanto. Quel nominativo lo cambi tu scegliendo una stazione; mentre scrivi non cambia da solo, neanche se in YA-CONTEST metti un altro nominativo nel campo.
- I **pulsanti dei messaggi pronti** (Sked ora, Ti chiamo, Aspetta, Grazie…) scrivono il testo nella riga: lo rileggi e lo mandi tu. Si cambiano in **Impostazioni…**, uno per riga, «scritta | testo», al massimo 12; nel testo valgono `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` e `{TIME+10}`. Elenco vuoto = nessun pulsante.
- In contest, se nel messaggio ci sono i dati del QSO (rapporto con numero o locatore) un avviso lo dice, perché molti regolamenti vietano di passarli in chat; per mandarlo serve un secondo Invio.
- Se stai leggendo i messaggi vecchi l'elenco non si sposta: **↓ N nuovi** porta in fondo.
- Quando qualcuno ti scrive, o la chat cade, compare una striscia gialla anche in YA-CONTEST: **Rispondi** (Alt+O) prepara la risposta. Se nella casella c'è già un messaggio per un'altra stazione resta lì, e il modulo lo dice: mandalo o cancellalo, poi rispondi.

> ATTENZIONE: Il modulo non scrive mai in chat da solo: ogni messaggio parte da te.

### Sked

Sotto gli utenti c'è il riquadro **Sked**. Il modulo legge i messaggi fra te e un'altra stazione (diretti, oppure pubblici con il tuo nominativo) e riconosce le proposte di sked con frequenza e ora, per esempio «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Capisce le parole degli sked (proposte, conferme, «grazie del QSO», rinunce, «fra 5 minuti», «adesso») in inglese, italiano, tedesco (anche svizzero, austriaco e lussemburghese), francese (anche belga), olandese/fiammingo, danese, svedese, norvegese, islandese, finlandese, estone, lettone, lituano, polacco, ceco, slovacco, sloveno, croato, serbo, bosniaco, montenegrino, macedone, bulgaro, russo, ucraino, bielorusso, rumeno, ungherese, albanese, greco, turco, spagnolo, catalano, galiziano, basco, portoghese, maltese, irlandese, gallese, georgiano e armeno (anche scritti in lettere latine e senza accenti). Per ogni sked: ora UTC, nominativo, locatore (dal messaggio o dall'elenco utenti), frequenza, banda, modo e stato.

| Stato | Quando |
|---|---|
| proposto | una delle due stazioni ha proposto frequenza e ora |
| confermato | è arrivato un «ok», «cfm», «rr», «va bene»… (anche nello stesso messaggio della proposta) |
| fatto | il QSO con quella stazione su quella banda è nel log di YA-CONTEST, oppure in chat è arrivato «tnx qso» |
| scaduto | sono passati 15 minuti dall'ora fissata senza QSO |
| annullato | uno dei due ha rinunciato in chat |

- Tre minuti prima (si cambia in **Impostazioni…**) e all'ora compare una striscia gialla, qui e in YA-CONTEST, che resta finché non rispondi: **Vai** (Alt+O), **Aspetta** 2, 5 (Alt+P) o 10 minuti, oppure ✕ (Alt+X). La riga dello sked diventa **arancione**, e all'ora **viola** per due minuti. Con **Suono** si sente anche il suono di avviso del sistema.
- Avvisano gli sked confermati e le proposte degli altri, non i tuoi inviti senza risposta: quelli restano in giallo e si tolgono 5 minuti dopo l'ora.
- Un avviso compare anche se due sked sono a meno di 5 minuti, o se dopo 5 minuti il QSO non c'è: **Sposta …** e **Riprova…** preparano il messaggio, lo mandi tu.
- **Vai** (o doppio clic sulla riga, o Invio): YA-CONTEST va sulla frequenza dello sked (quella vera: al transverter pensa il programma), mette il modo, il nominativo e il locatore nel campo e, con **Gira il rotore** attivo e un rotore configurato, gira l'antenna verso la stazione. **Maiusc+clic** su Vai (o la voce del menu col tasto destro) gira per il percorso lungo. In trasmissione **Vai** non fa niente e l'avviso resta.
- **Nuovo…**, **Modifica…** ed **Elimina** (o il tasto Canc) servono per gli sked presi a voce, per telefono o in un'altra chat. Col tasto destro puoi anche cambiare lo stato.
- Gli sked si salvano per sessione, nella cartella `sked` del profilo: riaprendo lo stesso log ritrovi l'elenco.

> NOTA: Il riconoscimento è prudente: un messaggio senza frequenza dentro le bande del contest, o senza un'ora o una parola da sked (sked, QRV, pse, try, ok…), non crea niente. Se manca uno sked, aggiungilo con **Nuovo…**.

### Aircraft scatter

Scelta una stazione, il modulo cerca gli aerei che nei prossimi 15 minuti passano sopra l'orizzonte radio di entrambi, vicino al percorso (corridoio di 25 km). Per ognuno mostra l'inizio, la durata, il volo, il livello di volo, la distanza dal percorso e l'elevazione vista da te e dal DX. In viola le finestre aperte adesso, in rosso quelle che si aprono entro 3 minuti. **Testo AS in chat** prepara un messaggio con l'ora del riflesso più forte fra 2 e 15 minuti, da rileggere e inviare; la riga **Da proporre** dice quale aereo e a che ora.

**Avviso del riflesso.** Un minuto prima del riflesso più forte verso la stazione scelta compare un avviso, senza suono: **Scrivi in chat…** (Alt+O) prepara il messaggio. Antenna e radio non si muovono. Si spegne in **Impostazioni…**, sezione **Avvisi**.

**Zona forte** dice per quanti secondi l'aereo passa vicinissimo alla linea fra le due stazioni, dove il riflesso è molto più forte: a metà di un percorso di 650 km sono circa 5 km per lato a 144 MHz e 1,7 km a 432 MHz. **Riflessi laterali (beta)**, da accendere nelle impostazioni, serve quando un monte chiude la linea diretta: elenca gli aerei fuori linea visti da tutte e due le stazioni. Dovete puntare tutti e due l'aereo, non l'altra stazione; un clic sulla riga gira la tua antenna. La perdita ha due stime, una ottimista e una prudente, perché mancano ancora misure. Per vedere i monti serve il terreno Copernicus; con AirScout attivo l'elenco non compare.

**Rain scatter e FM.** In microonde, quando il segnale rimbalza sulla pioggia, la voce in SSB arriva spesso impastata: in FM di solito si capisce meglio. Il regolamento IARU Regione 1 ammette CW, SSB e FM; altri contest limitano la FM ad alcune bande, e il programma avvisa solo dove non è ammessa (nel Contest Romagna vale da 10 GHz in su). Il rapporto di un segnale riflesso si può chiudere con «s», per esempio 59s; con «a» se arriva via aurora.

Le fonti degli aerei, provate in quest'ordine:

| Fonte | Cosa serve |
|---|---|
| server VRS (Virtual Radar Server) | indirizzo, utente e password; **Importa il file .feed di AirScout** li legge dal file che usi già con AirScout |
| airplanes.live | una chiave API (oggi i piani sono a pagamento) |
| adsb.fi | niente: dati aperti, solo per uso personale |
| OpenSky | client_id e client_secret del tuo account; le richieste consumano crediti giornalieri |

Le credenziali restano nel file `modulo-vhf.json` del tuo profilo, su questo computer: non finiscono nei log né nei file di diagnosi.

### AirScout

Se usi AirScout di DL2ALF, attiva il suo server nelle opzioni di AirScout (UDP, porta 9872): il modulo gli chiede il percorso verso la stazione scelta e mostra gli aerei più vicini con il loro «potenziale» (100 = utile adesso, 50 = può diventarlo). **Mostra in AirScout** apre il percorso nella sua mappa. Se AirScout non risponde per 30 secondi, il modulo usa il calcolo interno.

### Terreno (Copernicus)

Senza AirScout il modulo può controllare anche la visibilità ottica sul terreno, tua e del DX verso l'aereo, con il modello digitale Copernicus (GLO-90, circa 90 m; GLO-30 a richiesta). Le tessere si scaricano solo se attivi **Scarica il terreno Copernicus** e solo lungo il percorso; restano nella cartella `dem` del profilo. In memoria il terreno occupa al massimo 300 MB. In **Impostazioni…**, alla voce **Terreno sul disco**, leggi quanto spazio occupa e con **Svuota** lo cancelli (il primo clic chiede conferma); le zone che servono si riscaricano. L'altezza della tua antenna si scrive nella **Procedura guidata** o in **Impostazioni…**, dove c'è anche il fattore k (4/3 di serie).

> NOTA: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Strumenti VHF: Tropo, Nel fascio, Multibanda, MS / EME

In basso, accanto alla linguetta **Aircraft scatter**, ci sono cinque linguette di aiuto per il contest. Le impostazioni stanno in fondo a **Impostazioni…** del modulo, nella parte «Strumenti VHF». La prima, **Puntamento**, dice dove conviene girare l'antenna: somma i chilometri delle stazioni ancora da collegare in ogni direzione (chat ON4KST, cluster, sked dei prossimi 10 minuti e, con poco peso, le banche dati dei locatori) e fa scendere le direzioni ascoltate da poco. **Gira**, o un clic sulla rosa, porta l'antenna lì. Il **Giro d'ascolto** passa da una direzione all'altra con i tempi che scrivi (azimut/secondi, es. `325/60, 0/60`), con quelli presi **Dalle migliori direzioni** o **Dai quadratini più popolati**: aspetta mentre trasmetti o c'è un nominativo nel campo, e va in pausa se giri l'antenna in altro modo. Le tappe nei settori vietati si saltano. Mentre chiami CQ l'antenna non si muove da sola, nemmeno nelle pause, e il giro riparte un minuto dopo l'ultimo CQ. Con **Gira anche mentre chiamo CQ, ogni N CQ** (spenta di serie, N = 3) fa N CQ per direzione, ascolta tutta la pausa dopo l'ultimo, poi gira; il CQ automatico aspetta che l'antenna sia arrivata, al massimo un minuto e mezzo. Se premi F1 tu, il CQ parte subito. Accanto a ogni tappa ci sono la città e i quadratini a 6 caratteri con più stazioni in quella direzione (es. «Roma JN61FU 23, JN61GV 23»), contati nella banca dati del robot IARU (iaru.oevsv.at) entro 750 km da te; la distanza si cambia in **Quadratini entro km**. **Tutti i quadratini** apre l'elenco completo, quadrato per quadrato e per tutti i paesi: un clic gira l'antenna lì. Sotto ci sono i passi di **±1, ±2, ±5 e ±10** gradi, il **giro libero** nei due versi e lo **STOP**. Con **Conta la previsione tropo** le stazioni oltre i 200 km pesano di più dove la tropo è aperta. Vale da 144 MHz in su; a 50 e 70 MHz con la sua casella; in HF è spento. Senza rotore resta un promemoria per girare a mano.

**Tropo** — previsione della propagazione troposferica per le prossime 72 ore, calcolata con il motore di **LIVETROPOVHF** di IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): le mappe dell'indice tropo di William Hepburn (dxinfocentre.com) e di F5LEN (tropo.f5len.org) si leggono colore per colore e si campionano lungo il cerchio massimo dal tuo locatore verso i paesi principali (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Nord Africa…). Nella casella accanto ad **Aggiorna** si sceglie la sorgente: le due mappe o una sola, oppure **propria (GFS)**, quella di serie: la previsione «Propria» di LIVETROPOVHF calcolata dal modulo con i profili del modello GFS (NOAA). Copre circa 1000 km intorno al tuo quadrato a 4 caratteri, ogni 3 ore per 3 giorni, con lo stesso indice da 0 a 10, per i 144 MHz. Scarica circa 1,5 MB in un minuto e mezzo, se lo scaricamento è acceso, a ogni corsa nuova del modello (quattro al giorno); se NOAA non risponde prova con Open-Meteo. I condotti sottili vicino al suolo possono sfuggirle.

- La tabella ha una riga per direzione (azimut e distanza) e una colonna ogni 6 ore; il numero è l'indice medio sul percorso, con i colori della legenda di Hepburn. «Fino a» è la distanza fin dove la media resta da 3 in su.
- La rosa a sinistra mostra le stesse direzioni all'ora scelta in **Ora**: il raggio colorato arriva fin dove il condotto resta aperto.
- In alto la migliore apertura prevista, con l'azimut a cui girare l'antenna e le bande da provare (indice 2–4: 144; 4–6: anche 432; 6–8: anche 1296; da 8: condotto, anche le microonde), limitate alle bande del contest.
- Clic su una riga (o sul raggio): dettagli e **Gira il rotore** verso quella direzione.
- Le mappe si scaricano come fa LIVETROPOVHF (stesse pagine, stessi file, ogni 6 ore) e si conservano nella cartella `tropo` del profilo: riaprendo il modulo entro 6 ore non si riscaricano. Se la linea cade a metà, per le ore mancanti restano le mappe di prima e si riprova dopo un'ora. Se indichi la cartella di un **LIVETROPOVHF** installato e lì ci sono mappe recenti (cartella `Dati`), il modulo usa quelle senza scaricare niente; **Apri LIVETROPOVHF** avvia il programma per la mappa completa e gli spot in tempo reale.

**Mappa tropo**, il pulsante in alto nel modulo, apre una finestra con la previsione calcolata da YA-CONTEST sui dati del modello meteo GFS. I colori vanno da debole a molto forte: con le frecce guardi le prossime 24 ore, con i pulsanti in alto cambi banda. La finestra non toglie la tastiera al campo del QSO e la metti dove vuoi.

Appena si apre, il modulo cerca da solo i condotti, cioè gli strati d'aria che portano il segnale lontano. Linea verde verso un paese: condotto probabile; arancione: possibile; viola tratteggiata: dati insufficienti; grigia sottile: nessun condotto. Una linea verde o arancione tratteggiata vuol dire che il condotto arriva più tardi, alle ore scritte sotto il paese. Con un clic su un paese leggi in basso fra quali quote sta il condotto, se la tua antenna è dentro, in quali ore (UTC) e su quali bande. **Gira a…** gira l'antenna; da sola non si muove mai.

La prima volta servono circa due minuti per scaricare i dati, che puoi annullare; poi al massimo una volta ogni 6 ore. In **Impostazioni…**, nella parte «Strumenti VHF», spegni il pulsante, la ricerca automatica o lo scaricamento, e scrivi la quota del terreno: se è vuota vale quella del terreno già scaricato o, se manca, quella del modello, che vicino a coste e monti può essere lontana dal vero. Le maglie sono di circa 100 km: la previsione dice dove provare, non garantisce il collegamento.

> NOTA: L'indice è una previsione modellistica: conferma sempre con i beacon e con gli spot del cluster.

**Nel fascio** — chi c'è adesso dentro il lobo dell'antenna. L'azimut arriva dal rotore di YA-CONTEST (con **Segui il rotore**); senza rotore lo scegli a mano. La larghezza del fascio per banda si imposta in **Impostazioni…** (di serie 30° sui 144, 20° sui 432, 12° sui 1296). Finché il modulo è aperto vale anche per l'avviso «fuori dal fascio» di YA-CONTEST.

- Fonti: utenti della chat ON4KST (in grassetto), spot del cluster da 50 MHz in su con locatore (dal commento o dalle banche dati), banche dati dei locatori (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, dalle stesse cartelle di YA-CONTEST).
- In grigio chi hai già collegato sulla banda attuale, in arancione con ★ i quadrati nuovi; in fondo l'elenco dei quadrati nuovi in quella direzione. Ordine per punti (prima i nuovi) o per distanza.
- Un clic su una riga mette nominativo e locatore nel campo di YA-CONTEST.

**Multibanda** — dopo ogni QSO compaiono le bande più alte del contest con quella stazione: già fatte o da fare, dove risulta attiva (chat ON4KST adesso, database EME/GHz, log dei contest precedenti nella cartella dei log) e i punti (km IARU). Clic su una banda per preparare il messaggio (di serie «QSY 432.200?», modificabile). **Invia in chat e crea gli sked** lo manda in privato nella chat ON4KST e aggiunge all'elenco Sked una voce per ogni banda da fare (la prima fra 3 minuti, poi ogni 3); **Solo sked** non scrive in chat. Le bande che la stazione dichiara nel nome in chat sono segnate «dichiarata in chat».

**MS / EME** — scrivi il locatore del corrispondente (o scegli una stazione nella chat).

- A sinistra i prossimi massimi degli sciami meteorici principali (Quadrantidi, Liridi, Eta Aquaridi, Arietidi e Zeta Perseidi diurne, Delta Aquaridi Sud, Perseidi, Draconidi, Orionidi, Leonidi, Geminidi, Ursidi), con data calcolata ogni anno dalla longitudine solare e ZHR dal calendario dell'IMO (International Meteor Organization). Clic su uno sciame per sceglierlo.
- Al centro, ora per ora, la posizione del radiante vista dal punto medio del collegamento e una stima della resa (in giallo le ore migliori): il radiante deve essere sopra l'orizzonte, meglio a media altezza e di lato rispetto al percorso. Il lato dice da che parte spostare l'antenna di qualche grado.
- A destra la Luna (azimut ed elevazione da te e dal corrispondente) e le finestre EME delle prossime 48 ore, cioè quando la Luna è sopra l'elevazione minima (di serie 5°) da entrambe le stazioni. In alto ci sono anche il Doppler della tua eco e quello con il corrispondente, e **Insegui la Luna**, che la fa seguire al rotore di YA-CONTEST (capitolo 10, «Rotori»).

### Panadapter nel modulo VHF

La linguetta **Panadapter** (sotto, accanto ad **Aircraft scatter**) mostra lo stesso panadapter di YA-CONTEST — spettro, cascata, zoom, scala fissa, colori, etichette di cluster, chat ON4KST (in viola) e skimmer — ma sul secondo schermo, insieme alla chat. **Stacca in una finestra** lo porta in una finestra a parte; chiudendola torna nella linguetta.

- **Un solo programma alla volta usa l'SDR.** **Apri il panadapter** chiede l'SDR a YA-CONTEST: lì il panadapter (e la ricezione CW dall'SDR) si chiude e l'SDR si apre nel modulo. Se riapri il panadapter in YA-CONTEST, il modulo chiude il suo e l'SDR torna al principale; chiudendo il modulo l'SDR torna libero. Per tenere sempre l'SDR nel principale togli la spunta a **Panadapter nel modulo VHF** in **Impostazioni › Radio, keyer e audio… › Panadapter**: il modulo riceve un no con il motivo.
- **Sorgente e impostazioni** (SDRplay, IC-7610, TCI o ExtIO, guadagni, transverter, presa IF della radio, spostamento e inversione dell'IC-7610, canali e soglia dello skimmer) restano quelle di YA-CONTEST: il modulo le riceve col collegamento. Dal modulo si scelgono solo velocità della cascata, media, colori, scala, spot e skimmer.
- **I clic li esegue YA-CONTEST**: clic = QSY, tasto destro = split (TX sulla frequenza cliccata; tasto destro sulla linea rossa = split spento), clic su un'etichetta = QSY e nominativo nel campo come nella band map. Valgono le stesse regole del principale: niente trasmissione nei segmenti dei beacon, nessun comando durante la trasmissione.
- **Skimmer CW e RTTY**: girano nel modulo sull'I/Q che il modulo riceve, con una casella ciascuno; i nominativi vanno nella band map di YA-CONTEST (SKM, beacon in ambra) e tornano sul panadapter come etichette.

**IC-7610 sopra i 50 MHz.** L'IC-7610 riceve fino a 60 MHz (HF e 6 m). Dai 4 m in su (70, 144, 432 MHz…) serve il transverter della radio (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**): la scala mostra allora la frequenza vera (IF + oscillatore) e i clic tornano sulla IF. Se il transverter manca, o il suo oscillatore non porta la banda dentro la copertura della radio, al posto della scala compare l'avviso «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» con il pulsante **Apri le impostazioni…** (apre la linguetta Transverter in YA-CONTEST); lo skimmer si ferma finché la scala non è vera. La stessa regola vale nel panadapter di YA-CONTEST.
