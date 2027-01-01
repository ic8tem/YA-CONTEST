# Aggiornamenti automatici di YA-CONTEST

Come si aggiorna il programma su ogni sistema, cosa serve per pubblicare, e lo studio per macOS.

## Pacchetti e nomi

L'elenco dei pacchetti e la tabella della release stanno in `packaging/note-release.md`; `tools/note-release.py` controlla che tabella e file compilati coincidano, e senza un pacchetto la release non esce. Il programma cerca il file nuovo per nome (`Updater.PackageName` e `AssetSuffix`), quindi **i nomi non si cambiano**: chi ha una versione vecchia cerca quelli. Per questo restano nella release anche `osx-arm64.zip` e `osx-x64.zip`, usati fino alla 0.9.2.

La release si pubblica tutta insieme, alla fine, dopo le prove: ogni pacchetto carica le sue librerie (`--prova-pacchetto`) e, dove si può, apre le finestre su uno schermo finto (`tools/prova-pacchetto.sh`).

Non ci sono pacchetti per Linux a 32 bit (i686), FreeBSD e OpenBSD: Microsoft non pubblica .NET per questi sistemi.

## Windows

- **Col setup** (`YA-CONTEST-<ver>-win-x64-setup.exe` o `-win7-x86-setup.exe`): il programma scarica il setup nuovo in sottofondo e controlla lo SHA-256 che GitHub dichiara per ogni file della release. Alla chiusura lo avvia in silenzio con `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CLOSEAPPLICATIONS`.
  - Inno Setup rifà l'installazione come la volta prima (`UsePreviousPrivileges`), per tutti gli utenti o solo per l'utente. Se era per tutti, Windows chiede il permesso di amministratore una volta.
  - Con `/RIAVVIA=1` (voce «Installa ora e riapri») il setup riapre YA-CONTEST come utente normale (`runasoriginaluser`).
- **Zip portatile**: alla chiusura un copione `cmd` aspetta che il programma sia chiuso e ricopia la cartella nuova con `robocopy /E`. È una copia senza cancellare, quindi `portable.txt`, il profilo e i file aggiunti restano.

## Linux

- **Pacchetto .deb**, creato da `packaging/linux/make-deb.sh`:
  - il programma va in `/opt/ya-contest`, con i comandi `ya-contest` e `ya-contest-vhf`, le voci del menu e l'icona;
  - all'installazione (postinst) aggiunge `/etc/apt/sources.list.d/ya-contest.list` con l'archivio firmato, come fanno Chrome e VS Code;
  - aggiunge anche la regola per unattended-upgrades (`/etc/apt/apt.conf.d/52ya-contest-unattended`, origine «YA-CONTEST»), quindi chi ha gli aggiornamenti automatici del sistema lo riceve da solo;
  - `apt purge` toglie tutto.
- **Archivio apt**, creato da `packaging/linux/apt-repo.sh`:
  - è un archivio «piatto» pubblicato come release GitHub col tag `apt`, con Packages, Release, InRelease e Release.gpg firmati e l'ultimo .deb;
  - indirizzo: `deb [signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./`;
  - la chiave pubblica è `packaging/linux/ya-contest-archive-keyring.gpg` (Ed25519, impronta `8D4E 0251 7292 0111 4A37  5A61 BED7 499D 57DD CCB4`);
  - **la chiave privata sta solo nel segreto `APT_GPG_PRIVATE_KEY` del repository** (Settings › Secrets and variables › Actions). Senza il segreto la compilazione pubblica comunque il .deb nella release, ma non aggiorna l'archivio. Se la chiave privata si perde, se ne crea una nuova e chi ha già installato deve rifare il passo della chiave.
- **rpm, Arch, Slackware** (`make-rpm.sh`, `make-arch.sh`, `make-txz.sh`): nel programma c'è il file `installato-con-pacchetto`; YA-CONTEST scarica il pacchetto e alla chiusura lo installa con `aggiorna-pacchetto` (qui sotto). Vale dalla versione successiva a quella che contiene il copione: chi ha una versione più vecchia fa il primo passaggio a mano.
- **Il .deb** si aggiorna con apt e anche dal programma, con lo stesso copione. Se apt l'ha già aggiornato il programma non chiede niente.
- **AppImage** (`make-appimage.sh`): alla chiusura il file nuovo prende il posto del vecchio (`Updater.ReplaceScript`).
- **tar.gz portatile**: come lo zip di Windows, con un copione `sh` che usa `cp -Rf`.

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

## macOS: app e .dmg

`packaging/macos/make-app.sh` prepara YA-CONTEST.app, lo zip e il .dmg su Linux. Il programma sta in `Contents/Resources/app`; in `Contents/MacOS` c'è solo l'avviatore, perché la firma lì vuole soltanto programmi. La firma è «ad hoc» (rcodesign): basta ai Mac Apple Silicon per avviare il programma, ma non è quella di Apple, quindi alla prima apertura macOS chiede conferma. L'app si aggiorna sostituendola per intero. Da provare su un Mac vero.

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
