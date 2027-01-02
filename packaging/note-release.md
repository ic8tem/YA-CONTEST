YA-CONTEST, logger per contest HF e VHF. Novità nel manuale e nel programma, Aiuto › Aggiornamenti.

## Novità di questa versione

### VHF e superiori

- **Bande di questa postazione**: all'avvio scegli le bande che usi da quel PC, e se c'è una banda VHF il modulo YA-CONTEST-VHF si apre da solo. Anche il modulo ha la sua procedura guidata.
- **Scrittura libera**: tutto il QSO nel campo del nominativo, in qualsiasi ordine, per esempio `IC8FAX JN70CN 59R 014`. Tab e Spazio passano da un campo all'altro.
- **Antenna**: rotore diverso per ogni banda, settori vietati, rotori oltre il giro completo, giro d'ascolto fra un CQ e l'altro. L'antenna non si muove mai da sola se non l'hai chiesto tu, e dopo uno STOP resta ferma.
- **QSO da finire**: una stazione a metà resta in elenco finché non hai i dati che mancano. I locatori mai sentiti o incompleti si vedono.
- **Sked e aerei**: avvisi con «Vai», proposta dell'orario col riflesso migliore, chat ON4KST con chi è presente.
- **Stazione**: tabella per banda con transverter, potenza e antenna; amplificatore in STBY prima di un cambio di banda; IC-9700 sempre sul ricevitore MAIN.
- **Mappa tropo**: previsione propria sui dati GFS in una finestra a parte, con la ricerca automatica dei condotti verso i paesi vicini. Gli aerei non rallentano più la finestra, e il terreno usa al massimo 300 MB di memoria.
- **Riascolto** facoltativo degli ultimi 30 secondi.
- **File EDI**: uno per banda e per tappa, nomi e categorie secondo il regolamento, QSO «Non contare» come ERROR, controllo prima dell'invio e importazione.
- **IAC con più operatori**: un log solo, con doppi, punti e file EDI separati per ognuno, anche con più PC in rete. Le stazioni da rifare si copiano dall'operatore di prima.
- **Messaggi**: a ogni contest nuovo il programma ti fa verificare le macro.

### Trasmissione, radio e amplificatori

- **Guardiano della trasmissione**: se il programma cade, viene chiuso a forza o resta bloccato mentre trasmetti, la radio torna in ricezione. Con il programma bloccato del tutto la porta seriale resta sua: va chiuso a mano.
- **Errore imprevisto**: si ferma la trasmissione, compare un avviso e il programma continua.
- **Cavo staccato**: radio, keyer, PTT e rotore si ricollegano da soli. Se il PTT non è pronto il messaggio non parte e il QSO resta nei campi.
- **Amplificatore**: prima di trasmettere si aspetta la conferma della banda; se non arriva va in STBY e si usa la sola radio. Se non conferma nemmeno lo STBY la trasmissione si blocca con un messaggio. **Con un Italab provalo prima di una gara.**
- **SPE Expert**: pannello con OPER, STBY, TUNE, antenna, ingresso, potenza, strumenti e accensione dal PC.
- **STOP del rotore**: «fermo» si legge solo quando l'antenna è ferma davvero; se il comando non arriva si ritenta.

### Log, rete e impostazioni

- **Collegamenti a internet**: in Impostazioni una pagina sola con tutto quello che il programma e il modulo VHF aprono: che cosa mandano, a chi, quando, e gli interruttori.
- **Disinstallazione su Windows**: dice dove sono i log, che restano sempre, e chiede se togliere impostazioni e password.
- **Impostazioni**: un file rovinato non azzera più tutto, torna l'ultima copia buona. Il log dell'ultima volta non trovato si chiede, e in gara la chiusura chiede conferma.
- **Importazione**: un riepilogo solo per tutti i file, copia del log prima, un solo Annulla. Un file EDI corretto a mano non si riscrive senza chiedere.
- **Cartella delle copie**: il pulsante «Sfoglia…» in Impostazioni › Rete › Backup.
- **Rete fra postazioni**: la parola segreta la crea la principale, e ogni PC nuovo si accetta una volta con un codice di 6 cifre. La finestra non si ferma più mentre arriva il log. **Aggiorna tutti i PC insieme, mai a gara in corso.**
- **WSJT-X su un altro computer**: ora va accesa la casella «Da un altro PC» in Impostazioni › Rete.
- **Cluster e Club Log**: un cluster muto si ricollega da solo; un QSO rifiutato da Club Log non blocca più gli altri.
- **Setup di Windows interrotto**: torna da sola la versione di prima.

### HF e programma

- **Verifica guidata**: in una nuova installazione il programma ti accompagna un passo alla volta fra nominativo, radio, trasmissione, audio e copie. Si riapre da Aiuto.
- **Aggiornamento automatico su tutti i sistemi**, anche .deb, .rpm, Arch e Slackware: scarica, controlla e installa quando chiudi. Le scelte sono in Impostazioni › Rete. Mai durante un contest. Se l'installazione di una cartella si interrompe torna da sola la versione di prima, e da Aiuto › Aggiornamenti puoi tornare tu alla versione precedente.
- **Run e S&P in HF**: F1 mette in RUN, girando il VFO si passa in S&P e Ctrl+Q torna al CQ. In S&P Invio manda il tuo nominativo finché non vai nello scambio. In RUN si lavorano anche i doppi, e Alt+A mette in attesa chi ti chiama mentre lavori un altro, anche in CW e SSB.
- **Il QSO va nel log solo se il messaggio che lo chiude è partito**; un QSO completo non si perde più con un clic.
- **Macro**: F6 è «?» e F7 è «QSO B4», al contrario di prima: chi usava quelli di serie li trova scambiati, chi li aveva cambiati li ritrova come li aveva lasciati; ogni tasto può avere un messaggio diverso in S&P.
- **Radio**: se il CAT cade la frequenza diventa rossa e al primo QSO il programma chiede la banda; se il PTT non si rilascia lo dice e ritenta; c'è un tempo massimo di trasmissione. Nuova scelta «DATA significa».
- **Spot**: andandoci la radio prende il modo dello spot; split e RIT si spengono; «UP 2» si vede e un secondo clic accende lo split. Di ogni stazione resta un posto solo. La band map non ha più un limite di numero: scegli tu quanti minuti restano gli spot.
- **Log**: Canc chiede conferma e dice che cosa perdi; copie di sicurezza con data e ora, le ultime 5, con un avviso se si fermano; lo stesso log aperto due volte si apre in sola lettura. Ogni log porta scritto con quale versione è stato fatto: se è più nuova del programma, avviso e copia di scorta.
- **Invio**: «Prepara il Cabrillo per l'invio» controlla il log, confronta le categorie e dichiara il punteggio della tua; all'avvio il programma ricorda i log ancora da mandare.
- **Orologio**: pausa in corso con l'ora da cui vale, una terza pausa non è più detta valida dove ne contano due (ARRL RTTY), regola dei 10 minuti e cambi di banda all'ora. L'ora del PC si controlla ogni ora, e durante la gara il PC non va in sospensione.
- **Moltiplicatori**: in Ctrl+M le lettere dei modi fatti su ogni banda; stati, province e sezioni controllati contest per contest; puoi dare tu il paese giusto a un nominativo.
- **WAE**: una serie di QTC completa si salva da sola, una incompleta chiede cosa farne; le righe non salvate si ritrovano alla riapertura. Un QSO già mandato non si rimanda se lo correggi.
- **Multi-operatore**: le regole di trasmissione vengono dalla definizione di ogni contest, e quando vietano di trasmettere sopra il log lampeggia «TX VIETATO». Nuova finestra «Postazioni in rete» (Alt+J) con messaggi (Alt+G) e nominativi da passare. Se la postazione principale si ferma un'altra prende il suo posto con «Diventa principale». Un log di un'altra gara non si unisce più da solo, CLEARLOG si dà solo dalla principale e prima fa una copia, e un avviso dice se gli orologi dei PC non vanno d'accordo. Anche i QTC sono condivisi. Aggiorna tutte le postazioni alla stessa versione.
- **Un operatore con due PC**: il messaggio di un QSO ferma il CQ dell'altra radio.

Non è stato ancora provato con radio vere, con due PC veri in rete né su Linux e Mac: fai una prova prima di un contest. Lo stesso vale per IC-9700, rotori, transverter, amplificatori e guardiano della trasmissione.

**Chi usa .rpm, Arch o Slackware**: l'aggiornamento automatico vale dalla versione successiva a questa.

**Windows, cartella con un accento nel percorso** (per esempio l'utente «Nicolò»): fino alla 0.9.5 l'aggiornamento automatico non si installava. Scarica questa versione a mano; le successive arrivano da sole.

## Scarica la versione per il tuo sistema

| Sistema | Installatore | Zip / archivio (senza installare) |
|---|---|---|
| Windows 10/11 64 bit | @YA-CONTEST-VER-win-x64-setup.exe@ | @YA-CONTEST-VER-win-x64.zip@ |
| Windows 10/11 32 bit | @YA-CONTEST-VER-win-x86-setup.exe@ | @YA-CONTEST-VER-win-x86.zip@ |
| Windows su ARM (Snapdragon) | @YA-CONTEST-VER-win-arm64-setup.exe@ | @YA-CONTEST-VER-win-arm64.zip@ |
| Windows 7 SP1, 8, 8.1 - 64 bit | @YA-CONTEST-VER-win7-x64-setup.exe@ | @YA-CONTEST-VER-win7-x64.zip@ |
| Windows 7 SP1, 8, 8.1 - 32 bit | @YA-CONTEST-VER-win7-x86-setup.exe@ | @YA-CONTEST-VER-win7-x86.zip@ |
| macOS Apple Silicon (M1 e successivi) | @YA-CONTEST-VER-mac-apple-silicon.dmg@ | @YA-CONTEST-VER-mac-apple-silicon-app.zip@ |
| macOS Intel | @YA-CONTEST-VER-mac-intel.dmg@ | @YA-CONTEST-VER-mac-intel-app.zip@ |
| Debian, Ubuntu, Mint (x86_64) | @ya-contest_VER_amd64.deb@ | @YA-CONTEST-VER-linux-x64.tar.gz@ |
| Fedora, openSUSE (x86_64) | @ya-contest-VER.x86_64.rpm@ | @YA-CONTEST-VER-linux-x64.tar.gz@ |
| Arch, Manjaro, EndeavourOS (x86_64) | @ya-contest-VER-1-x86_64.pkg.tar.zst@ | @YA-CONTEST-VER-linux-x64.tar.gz@ |
| Slackware (x86_64) | @ya-contest-VER-x86_64-1_ic8tem.txz@ | @YA-CONTEST-VER-linux-x64.tar.gz@ |
| Qualsiasi Linux x86_64 (AppImage) | @YA-CONTEST-VER-x86_64.AppImage@ | @YA-CONTEST-VER-linux-x64.tar.gz@ |
| Raspberry Pi OS 64 bit (e altri Linux ARM64) | @ya-contest_VER_arm64.deb@ | @YA-CONTEST-VER-linux-arm64.tar.gz@ |
| Raspberry Pi OS 32 bit (armv7l) | @ya-contest_VER_armhf.deb@ | @YA-CONTEST-VER-linux-armv7l.tar.gz@ |
| Linux ARM64 rpm (Fedora ARM...) | @ya-contest-VER.aarch64.rpm@ | @YA-CONTEST-VER-linux-arm64.tar.gz@ |
| Linux ARMv7 rpm (armv7hl) | @ya-contest-VER.armv7hl.rpm@ | @YA-CONTEST-VER-linux-armv7l.tar.gz@ |
| Arch Linux ARM (aarch64) | @ya-contest-VER-1-aarch64.pkg.tar.zst@ | @YA-CONTEST-VER-linux-arm64.tar.gz@ |
| Slackware ARM64 | @ya-contest-VER-aarch64-1_ic8tem.txz@ | @YA-CONTEST-VER-linux-arm64.tar.gz@ |
| Qualsiasi Linux ARM64 (AppImage) | @YA-CONTEST-VER-aarch64.AppImage@ | @YA-CONTEST-VER-linux-arm64.tar.gz@ |
| Alpine / musl x64 | - | @YA-CONTEST-VER-alpine-x64.tar.gz@ |
| Alpine / musl ARM64 | - | @YA-CONTEST-VER-alpine-arm64.tar.gz@ |

## Note per l'installazione

- **Windows 7, 8 e 8.1**: le stesse novità degli altri sistemi fino a dicembre 2027; da gennaio 2028 solo le correzioni dei guasti gravi. Dal 1° luglio 2027 lo ricorda anche il programma, al massimo una volta al mese e mai in gara.
- Non serve installare .NET: è dentro ogni pacchetto.
- **Senza DeepCW** (il CW si decodifica col metodo classico): Windows 7/8, ARM a 32 bit, Alpine.
- **Hamlib** (CAT e rotori): inclusa in Windows; su Linux è il pacchetto `libhamlib4` o `hamlib`, su macOS `brew install hamlib`. Con l'IC-9700 la voce «MAIN e SUB» chiede la 4.6 o più nuova: con la 4.5 di Ubuntu 24.04 il programma segue il ricevitore scelto sulla radio.
- **Debian, Ubuntu, Mint, Raspberry Pi OS**: `sudo apt install ./ya-contest_VER_amd64.deb` (o `arm64`, `armhf`); gli aggiornamenti arrivano poi da soli, dal programma o con apt.
- **Fedora**: `sudo dnf install ./ya-contest-VER.x86_64.rpm`. **openSUSE**: `sudo zypper install ./ya-contest-VER.x86_64.rpm`.
- **Arch**: `sudo pacman -U ya-contest-VER-1-x86_64.pkg.tar.zst`. **Slackware**: da root `installpkg` (la prima volta) o `upgradepkg`.
- **AppImage**: rendila eseguibile (`chmod +x`) e avviala; con `--vhf` apre il modulo VHF.
- **Alpine**: `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`, poi `./YA-CONTEST`.
- **macOS**: apri il .dmg e trascina YA-CONTEST in Applicazioni. L'app non ha la firma di Apple: al primo avvio macOS la blocca, si sblocca da Impostazioni di Sistema › Privacy e sicurezza › Apri comunque.
- Si aggiornano da soli tutti i sistemi, alla chiusura del programma; con .deb, .rpm, Arch e Slackware il sistema chiede la password.
- Impronte SHA-256 di tutti i file: @SHA256SUMS.txt@
- I file `osx-arm64.zip` e `osx-x64.zip` servono agli aggiornamenti di chi usa la cartella per Mac delle versioni fino alla 0.9.2.
