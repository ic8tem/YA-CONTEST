# Aggiornamenti automatici di YA-CONTEST

Come si aggiorna il programma su ogni sistema, cosa serve per pubblicare, e lo studio per macOS.

## Pacchetti e nomi

L'elenco dei pacchetti e la tabella della release stanno in `packaging/note-release.md`; `tools/note-release.py` controlla che tabella e file compilati coincidano, e senza un pacchetto obbligatorio la bozza non si prepara (Alpine e Arch possono mancare). Il programma cerca il file nuovo per nome (`Updater.PackageName` e `AssetSuffix`), quindi **i nomi non si cambiano**: chi ha una versione vecchia cerca quelli. Per questo restano nella release anche `osx-arm64.zip` e `osx-x64.zip`, usati fino alla 0.9.2.

La release si prepara in bozza, tutta insieme, dopo le prove, ed esce quando l'autore la firma e la pubblica (`PUBBLICARE.md`): ogni pacchetto carica le sue librerie (`--prova-pacchetto`) e, dove si può, apre le finestre su uno schermo finto (`tools/prova-pacchetto.sh`).

Non ci sono pacchetti per Linux a 32 bit (i686), FreeBSD e OpenBSD: Microsoft non pubblica .NET per questi sistemi.

## Windows

- **Windows 7, 8 e 8.1** (pacchetti `win7-`, .NET 6): stesse novità degli altri fino a dicembre 2027, da gennaio 2028 solo correzioni dei guasti gravi. Il programma lo dice dal 1° luglio 2027, una volta al mese al massimo e mai in gara (`YaContest.Core/Update/OldWindows.cs`).
- **Disinstallazione**: i log e tutta la cartella del profilo restano. Alla fine dice dove sono e chiede, di serie «no», se togliere i file con impostazioni, messaggi e password. In silenzio (`/SILENT`, `/VERYSILENT`) non chiede e non toglie niente.
- **Col setup** (`YA-CONTEST-<ver>-win-x64-setup.exe` o `-win7-x86-setup.exe`): il programma scarica il setup nuovo in sottofondo e controlla la firma e lo SHA-256 che GitHub dichiara per ogni file della release. Alla chiusura lo avvia in silenzio con `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CLOSEAPPLICATIONS`.
  - Inno Setup rifà l'installazione come la volta prima (`UsePreviousPrivileges`), per tutti gli utenti o solo per l'utente. Se era per tutti, Windows chiede il permesso di amministratore una volta.
  - Con `/RIAVVIA=1` (voce «Installa ora e riapri») il setup riapre YA-CONTEST come utente normale (`runasoriginaluser`).
  - Se il setup non arriva in fondo (permesso negato, errore), il codice va nel file `esito` e quella versione non si ripropone da sola. Con «Installa ora e riapri» si riapre la versione che c'è.
  - Un setup più vecchio si installa sopra uno più nuovo: in `installer/YA-CONTEST.iss` non c'è nessun confronto di versione e i file hanno `ignoreversion`.
- **Zip portatile**: alla chiusura la versione nuova prende il posto della vecchia, vedi «Cartella senza installazione».

I percorsi arrivano ai copioni `.cmd` come variabili d'ambiente (`YA_APP`, `YA_SETUP`…), mai scritti nel testo: cmd legge i file nella pagina codici del sistema e fino alla 0.9.9 con un accento nel percorso («Nicolò») l'aggiornamento non si installava.

## Cartella senza installazione (Windows, Linux, macOS)

Codice: `src/YaContest.App/UpdateInstall.cs`.

1. Il pacchetto controllato si estrae in `_aggiornamento/nuova`, dentro la cartella del programma. Disco pieno o permessi mancanti si vedono già qui, senza aver toccato niente.
2. In `elenco.txt` vanno solo i file nuovi o cambiati. `profilo/`, `portable.txt` e i file aggiunti dall'utente non ci sono mai.
3. Alla chiusura il copione sposta ogni file vecchio in `_aggiornamento/vecchia` e al suo posto mette il nuovo. Sono cambi di nome sullo stesso disco: di solito meno di un secondo, qualche secondo quando cambia anche .NET.
4. Se un file non si può sostituire riprova per una ventina di secondi, poi rimette tutti i vecchi.
5. Quando il programma nuovo è aperto da 15 secondi, toglie la copia vecchia.

Se manca la corrente a metà, nel file `stato` resta `in-corso`. Al primo avvio il programma se ne accorge prima di caricare le sue librerie (`Updater.AtStart`), rimette la versione vecchia, si riapre e avvisa. Se il programma non si apre proprio, nella cartella c'è `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` su Linux e macOS), che fa lo stesso a mano. C'è solo finché la versione nuova non è partita bene.

Se nemmeno il ritorno riesce (stato `guasto`, file di due versioni), il programma lo dice a ogni avvio e non tocca `_aggiornamento`: lì c'è la sola copia intera della versione di prima. Finché non è rimessa a posto non scarica altri aggiornamenti (`Updater.Broken`).

## Setup di Windows interrotto

Codice: la sezione `[Code]` di `installer/YA-CONTEST.iss`.

1. Se YA-CONTEST c'è già, prima di sostituire un file il setup mette quello vecchio in `_aggiornamento\vecchia` (un secondo nome per lo stesso file: non occupa spazio) e ne scrive il nome in `elenco.txt`, o in `aggiunti.txt` se prima non c'era. Il file `setup` dice che la cartella è sua.
2. **Annullato o fallito**: rimette tutto il setup, prima di chiudersi.
3. **PC spento o setup chiuso a forza**: ci pensa `RIPRISTINA-YA-CONTEST.cmd`. Lo avvia Windows al prossimo accesso (chiave `RunOnce`), oppure il programma se si apre prima (`Updater.AtStart`), oppure l'utente. Se il programma è installato per tutti, chiede il permesso di amministratore. È lo stesso copione della cartella: `installer/ripristina.cmd` è uguale a `Updater.SwapScript(true, true)`, e una prova lo controlla.
4. Arrivato in fondo, toglie copie, copione e chiave.

Prova: `tools/prove-pubblicazione/prova-setup.sh`, col setup vero sotto un altro nome. Non provati: il permesso di amministratore (installazione per tutti) e lo spegnimento vero del PC.

## Linux

- **Pacchetto .deb**, creato da `packaging/linux/make-deb.sh`:
  - il programma va in `/opt/ya-contest`, con i comandi `ya-contest` e `ya-contest-vhf`, le voci del menu e l'icona;
  - all'installazione (postinst) aggiunge `/etc/apt/sources.list.d/ya-contest.list` con l'archivio firmato, come fanno Chrome e VS Code. Solo la prima volta: chi lo toglie non se lo ritrova al prossimo aggiornamento;
  - **niente aggiornamenti automatici del sistema** (unattended-upgrades): potrebbero cambiare il programma in piena gara. Fino alla 0.9.11 il pacchetto aggiungeva la regola `/etc/apt/apt.conf.d/52ya-contest-unattended`; ora la cancella, anche a chi ce l'ha già;
  - `apt purge` toglie tutto.
- **Archivio apt**, creato da `packaging/linux/apt-repo.sh`:
  - è un archivio «piatto» pubblicato come release GitHub col tag `apt`, con Packages, Release, InRelease e Release.gpg firmati e l'ultimo .deb;
  - indirizzo: `deb [signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./`;
  - la chiave pubblica è `packaging/linux/ya-contest-archive-keyring.gpg` (Ed25519, impronta `8D4E 0251 7292 0111 4A37  5A61 BED7 499D 57DD CCB4`);
  - **la chiave privata sta solo nel segreto `APT_GPG_PRIVATE_KEY` del repository** (Settings › Secrets and variables › Actions). L'archivio si aggiorna quando la versione viene pubblicata (`apt.yml`). Senza il segreto il .deb resta nella release, ma l'archivio non cambia. Se la chiave privata si perde, se ne crea una nuova e chi ha già installato deve rifare il passo della chiave.
- **rpm, Arch, Slackware** (`make-rpm.sh`, `make-arch.sh`, `make-txz.sh`): nel programma c'è il file `installato-con-pacchetto`; YA-CONTEST scarica il pacchetto e alla chiusura lo installa con `aggiorna-pacchetto` (qui sotto). Vale dalla versione successiva a quella che contiene il copione: chi ha una versione più vecchia fa il primo passaggio a mano.
- **Il .deb** si aggiorna con apt e anche dal programma, con lo stesso copione. Se apt l'ha già aggiornato il programma non chiede niente.
- **AppImage** (`make-appimage.sh`): alla chiusura il file nuovo prende il posto del vecchio (`Updater.ReplaceScript`). Il vecchio resta accanto, col nome che finisce per `.vecchio`, finché il nuovo non è aperto da 15 secondi o non lo chiude l'utente. Con «Installa ora e riapri», se il nuovo si chiude da solo il copione rimette il vecchio e lo riapre. Se invece l'installazione era alla chiusura e il nuovo poi non parte, basta togliere `.vecchio` dal nome.
- **tar.gz portatile**: come lo zip di Windows, con un copione `sh`.

### Installare un pacchetto dal programma

Il copione è `packaging/linux/aggiorna-pacchetto`; nel pacchetto sta in `/opt/ya-contest`, di proprietà di root.

1. Il programma scarica il pacchetto in `~/.cache/ya-contest/aggiornamento/<versione>` (o sotto `XDG_CACHE_HOME`), una cartella chiusa agli altri utenti, e controlla lo SHA-256 dichiarato da GitHub.
2. Alla chiusura, o con «Installa ora e riapri», avvia il copione come utente. Il copione aspetta che il programma sia chiuso e chiama `pkexec`: la password la chiede il sistema.
3. Come root il copione copia il pacchetto in una cartella sua, ricontrolla lì lo SHA-256 e poi lo installa: dopo il controllo nessun altro programma può cambiarlo.

| Sistema | Comando usato |
|---|---|
| Debian, Ubuntu, Mint, Raspberry Pi OS | `apt-get install` |
| Fedora | `dnf install` |
| openSUSE | `zypper install --allow-unsigned-rpm` (il pacchetto non è firmato: vale lo SHA-256) |
| Arch, Manjaro | `pacman -U` |
| Slackware | `upgradepkg` |

- L'esito va nel file `esito` e i messaggi del comando in `registro.txt`, nella stessa cartella `aggiornamento`.
- Se l'utente annulla, o l'installazione non riesce, resta la versione di prima. Il programma lo dice una volta e non ripropone da solo quella versione; il motivo e il comando a mano sono in Impostazioni › Rete › Aggiornamento automatico.
- Senza `pkexec` il pacchetto si scarica e si installa col comando indicato. Dove il gestore dei pacchetti non c'è o il sistema è di sola lettura (Silverblue) si apre la pagina della release.

Provato solo con comandi finti al posto di `pkexec` e dei gestori dei pacchetti: su sistemi veri è ancora da provare.

Provato su Ubuntu con un archivio locale firmato: `apt install ya-contest`, aggiornamento da 0.4.0 a 0.4.1 con `apt upgrade`, `apt purge` che toglie sorgente e regola. La sostituzione della cartella portatile è stata provata col programma vero sotto Xvfb: una release finta 0.4.9 è stata scaricata, verificata, installata con «Installa ora e riapri», e il programma si è riaperto aggiornato.

## Quando non si installa

- Con il contest del log aperto in corso, o con l'ultimo QSO di meno di un'ora fa, e quando il PC si sta spegnendo: l'aggiornamento resta scaricato e si riprova alla chiusura dopo. Al riavvio il file non si riscarica. «Installa ora» funziona sempre.
- Con un'altra copia aperta dalla stessa cartella.

## Firma degli aggiornamenti

- `SHA256SUMS.txt.sig` è la firma ECDSA P-256 con SHA-256 di `SHA256SUMS.txt`, in base64 (formato DER). Codice: `src/YaContest.Core/Update/UpdateSignature.cs`.
- La chiave pubblica d'uso è `packaging/chiave-aggiornamenti.pub` (PEM), dentro il programma. Finché il file non c'è la firma non si controlla; da quando c'è è obbligatoria per tutti i tipi di installazione.
- La chiave pubblica di riserva è `packaging/chiave-aggiornamenti-riserva.pub`, anche lei dentro il programma: vale la firma di una delle due. Se manca tutto funziona con la sola chiave d'uso; da sola, senza quella d'uso, non conta. Serve se l'autore perde la chiave d'uso (`PUBBLICARE.md`). Le due chiavi le leggono allo stesso modo `tools/verifica-firma.sh` (archivio apt, librerie per Mac) e `tools/firma`.
- Si controllano nell'ordine: la firma, la versione nel nome del file (uguale a quella della release), la riga col nome esatto, l'impronta. Se la firma non torna il pacchetto non si scarica nemmeno.
- `UpdateSignature.FirstSigned` è la prima versione firmata (1.0.0). **Se la chiave arriva dopo la 1.0.0 va cambiata**, altrimenti non si può tornare alle versioni uscite senza firma.
- L'archivio apt ha la sua firma GPG, qui sopra.

## Regole dei contest

Le definizioni (`data/contests`, `data/lists`) si aggiornano anche da sole, senza una versione nuova: release col tag `regole-N`, sempre «pre-release», con `YA-CONTEST-regole-N.zip`, `SHA256SUMS-regole-N.txt` e `SHA256SUMS-regole-N.txt.sig`. La chiave è la stessa degli aggiornamenti; l'elenco firmato è un altro, quindi una firma non vale per l'altra cosa. Codice: `Core/Update/RulesData.cs`, `RulesFeed.cs`, `RulesSource.cs`, `App/AppServices.Rules.cs`. Come si pubblicano è in `PUBBLICARE.md`.

- **Quando**: 45 secondi dopo l'avvio e ogni 6 ore, mai durante un contest; se il contest comincia durante lo scaricamento ci si ferma. Il programma legge i tag `regole-…` e poi una release sola.
- **Controlli**: prima la firma, poi lo zip e la sua impronta, il numero scritto dentro, `minProgram`, e ogni definizione campo per campo. Un campo che questa versione non conosce fa rifiutare tutto il pacchetto: ignorarlo darebbe punti sbagliati. Si ripetono a ogni avvio.
- **Dove**: cartella `regole` del profilo, con il pacchetto in uso e quello di prima. Si usa solo se il numero è più alto di `number` in `data/regole.json` del programma. Le definizioni dell'utente (cartella `contest`) vincono sempre.
- **Nel log**: col primo QSO si scrive una riga `{"Op":"rules"}` con numero, definizione ed elenchi usati. Un log cominciato si riapre con quelli, anche su un altro PC. Un log cominciato con una versione che non la scriveva usa le regole del programma. Le versioni fino alla 0.9.12 saltano la riga.
- **In rete**: le postazioni si scambiano un'impronta delle regole del log (`Defs` in `hello` e `welcome`); se sono diverse lo dicono tutte e due.
- **Prove**: `YA_RULES_API` sostituisce `https://api.github.com/repos/ic8tem/YA-CONTEST`.

## Tornare alla versione precedente

Aiuto › Aggiornamenti del programma › Torna alla versione precedente. Si torna alla versione che c'era prima su quel PC, o alla più alta sotto quella installata, mai sotto la 0.9.5. I controlli sono gli stessi; solo le versioni nate prima della firma (`FirstSigned`) si accettano senza, con l'impronta dichiarata da GitHub, perché l'ha chiesto l'utente e non si possono più firmare. La versione scartata va in `SkipAppVersion`, che conoscono anche le versioni vecchie. Con i pacchetti Linux il programma scarica il file e mostra il comando.

## Prova del passaggio: --prova-aggiornamento

`YA-CONTEST --prova-aggiornamento <cartella> [--indietro]` aggiorna davvero il programma in `<cartella>` con lo stesso codice dell'aggiornamento automatico e controlla che i file siano quelli del pacchetto. Niente finestre, niente impostazioni dell'utente. Si avvia da **un'altra** copia. `<cartella>` può essere anche un file `.AppImage` o una `.app`.

- `YA_UPDATE_API`: indirizzo dell'elenco delle release (stesso JSON di GitHub: `tag_name`, `html_url`, `assets` con `name`, `browser_download_url` e `digest`).
- `YA_UPDATE_KEY`: percorso di un PEM con la chiave pubblica di prova. Vale solo qui.

| Codice | Significato |
|---|---|
| 0 | aggiornato e controllato |
| 1 | altro errore |
| 2 | uso sbagliato (cartella che non c'è, o quella da cui gira la prova) |
| 3 | nessuna versione più nuova (o precedente, con `--indietro`) |
| 4 | nella release manca il file per questo sistema |
| 5 | rete |
| 6 | firma, versione o impronta non valide: non è stato toccato niente |
| 7 | installazione non riuscita, è rimasta la versione di prima |
| 8 | file di due versioni mischiati, o diversi dal pacchetto |
| 9 | non finita in 15 minuti |

## macOS: app e .dmg

`packaging/macos/make-app.sh` prepara YA-CONTEST.app, lo zip e il .dmg su Linux. Il programma sta in `Contents/Resources/app`; in `Contents/MacOS` c'è solo l'avviatore, perché la firma lì vuole soltanto programmi. La firma è «ad hoc» (rcodesign): basta ai Mac Apple Silicon per avviare il programma, ma non è quella di Apple, quindi alla prima apertura macOS chiede conferma. L'app si aggiorna sostituendola per intero, e la vecchia resta accanto come `YA-CONTEST.app.vecchio` finché la nuova non è partita, come per l'AppImage. Da provare su un Mac vero.

## macOS: compilazione

I pacchetti per Mac si fanno su Linux. Un computer Mac di GitHub serve solo per le due librerie native (`native/ionotty` e `native/rnnoise`), e solo quando cambiano: se sono uguali a quelle dell'ultima versione pubblicata, `tools/mac-nativi.sh` le riprende dal suo pacchetto osx-arm64 (sono universali, valgono per Apple Silicon e Intel). Per ricompilarle comunque: Actions › build › Run workflow, con la voce «Ricompila le librerie per macOS».

## macOS: studio

YA-CONTEST per macOS non è firmato da Apple (fino alla 0.9.2 era uno zip con una cartella, poi anche un'app). Ci sono tre strade.

1. **Come la cartella portatile (già nel programma).** Il programma scarica lo zip, controlla lo SHA-256 e alla chiusura ricopia la cartella con un copione `sh`.
   - Un file scaricato dal programma con HttpClient non riceve l'attributo `com.apple.quarantine`, che lo mettono i browser. Quindi Gatekeeper non blocca la versione nuova: se lo zip ha funzionato la prima volta, l'aggiornamento funziona allo stesso modo.
   - Non serve nessun account Apple. È la strada consigliata adesso.
   - Va ancora provata su un Mac vero.
2. **Homebrew (`brew upgrade`) con un tap proprio.** Non conviene finché il programma non è firmato:
   - Homebrew 5 ha deprecato i cask senza firma e ha annunciato di disattivare a settembre 2026 quelli che non passano Gatekeeper ([Homebrew 5.0.0](https://brew.sh/2025/11/12/homebrew-5.0.0), [Homebrew 6.0.0](https://brew.sh/2026/06/11/homebrew-6.0.0/));
   - l'opzione `--no-quarantine` non c'è più ([segnalazione su GitHub](https://github.com/ivoronin/TomatoBar/issues/102));
   - chi installa dovrebbe togliere la quarantena a mano.
3. **Pacchetto `.app` firmato e notarizzato con Sparkle** (lo standard dei programmi per Mac).
   - Serve l'Apple Developer Program (99 USD all'anno) per la firma Developer ID e la notarizzazione.
   - Poi si usa:
     - la versione .NET con interfaccia Avalonia, [NetSparkleUpdater.UI.Avalonia](https://www.nuget.org/packages/NetSparkleUpdater.UI.Avalonia), MIT, che su macOS gestisce zip, tar.gz, pkg e dmg;
     - oppure il Sparkle nativo tramite [macOS.SparkleUpdater.Avalonia](https://github.com/Deadpikle/macOS.SparkleUpdater.Avalonia), che però richiede un Mac con Xcode per la compilazione.
   - È la strada da prendere con la versione ufficiale, se si vuole che gli utenti Mac non vedano nessun avviso di Gatekeeper alla prima installazione.
