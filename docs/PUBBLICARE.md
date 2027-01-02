# Pubblicare una versione di YA-CONTEST

Questa guida è per chi pubblica, un passo alla volta. Come si aggiorna il programma degli utenti è spiegato in `AGGIORNAMENTI.md`.

In breve: GitHub compila, prova e prepara la versione **in bozza**, che vedi solo tu. Esce quando la firmi e premi **Publish release**. Prima di quel momento nessuno riceve niente.

## 1. Una volta sola: crea le tue due chiavi

Con la chiave firmi ogni versione. Il programma degli utenti accetterà solo gli aggiornamenti firmati da te, anche se qualcuno entrasse nel tuo GitHub.

Le chiavi sono due:

- quella **d'uso**, con cui firmi ogni versione;
- quella di **riserva**, che non usi mai e tieni lontano dal PC. Il programma accetta anche la sua firma: se perdi quella d'uso, gli aggiornamenti continuano ad arrivare a tutti.

Fallo **prima della 1.0.0**, che è la prima versione firmata. Se la crei più tardi va cambiata anche `FirstSigned` in `UpdateSignature.cs`, altrimenti gli utenti non possono tornare alle versioni uscite senza firma.

Serve il .NET SDK 8 o più nuovo (sul PC dove compili c'è già). Ti servono anche due chiavette USB: una per la copia della chiave d'uso, una per la riserva.

### La chiave d'uso

1. Apri PowerShell.
2. Vai nella cartella del progetto: `cd C:\YA-CONTEST`
3. Scrivi: `dotnet run --project tools/firma -- crea`
4. Scegli una password di almeno 12 caratteri e ripetila. Mentre scrivi non si vede niente: è normale.

Il programma crea due file:

| File | Cos'è | Dove va |
|---|---|---|
| `C:\Users\<tu>\YA-CONTEST-chiave\chiave-privata.pem` | la chiave **privata** | resta a te. Mai su GitHub, mai per posta, mai in una chat |
| `C:\YA-CONTEST\packaging\chiave-aggiornamenti.pub` | la chiave **pubblica** | va nel progetto, con un commit |

Fai subito la copia di scorta:

1. Copia `chiave-privata.pem` su una chiavetta, e mettila via.
2. Scrivi la password su carta, in un posto diverso dalla chiavetta.

### La chiave di riserva

1. Infila la **seconda** chiavetta e guarda in Esplora file che lettera ha. Qui sotto è `E:`; se la tua è un'altra, cambiala.
2. Scrivi: `dotnet run --project tools/firma -- crea-riserva --chiave E:\chiave-riserva.pem`
3. Scegli una password **diversa** dalla prima, di almeno 12 caratteri, e ripetila.
4. Controlla che si riapra: `dotnet run --project tools/firma -- controlla --chiave E:\chiave-riserva.pem`. Deve rispondere «è la chiave di riserva».
5. Togli la chiavetta e mettila **in un altro posto**: a casa di un parente, in una cassetta. Se sta accanto al PC, un furto o un incendio te le porta via tutte e due.
6. Scrivi la password su carta e tienila in un posto diverso dalla chiavetta.

| File | Cos'è | Dove va |
|---|---|---|
| `E:\chiave-riserva.pem` | la chiave **privata** di riserva | solo sulla chiavetta. Mai sul PC, mai su GitHub |
| `C:\YA-CONTEST\packaging\chiave-aggiornamenti-riserva.pub` | la chiave **pubblica** di riserva | va nel progetto, con un commit |

Una volta all'anno ripeti il punto 4: le chiavette si guastano. Se si è rotta, rifai la riserva finché hai ancora quella d'uso: cancella `packaging/chiave-aggiornamenti-riserva.pub` e ripeti questi passi. Vale dalla versione dopo.

### Il commit

Fai il commit dei due file `.pub`, insieme. Le chiavi valgono **dalla versione che le contiene**: quella versione va già firmata, e i programmi che la contengono rifiutano gli aggiornamenti senza firma. Chi ha una versione senza la chiave di riserva non accetta la sua firma: per questo servono tutte e due prima della 1.0.0.

## 2. Prepara la bozza

1. Alza il numero in `Directory.Build.props` (`<Version>`). Una versione già pubblicata non si può rifare.
2. Scrivi le novità in `packaging/note-release.md`.
3. Fai partire la compilazione in uno di questi modi:
   - un commit con `[rilascio]` nel messaggio, e push;
   - oppure dal sito: **Actions › build › Run workflow**, scegli il ramo e spunta «Prepara la bozza della versione».
4. Aspetta: circa mezz'ora. Deve finire anche il lavoro «bozza».

Se il lavoro è rosso la bozza non c'è, o non è completa: apri quello rosso e leggi l'errore. Se è un guasto passeggero premi **Re-run failed jobs**: una bozza già cominciata si aggiorna, non se ne crea un'altra.

Nel riepilogo del lavoro trovi:

- il collegamento alla bozza;
- i pacchetti che mancano. Alpine e Arch possono mancare, e la versione esce lo stesso con una nota. Windows, Linux x64, Raspberry e Mac no;
- gli strumenti della compilazione che hanno una versione più nuova. Puoi aggiornarli con calma, dopo.

## 3. Prova la bozza

1. Apri **Releases** sul sito. In alto c'è la versione con l'etichetta **Draft**.
2. Scarica il file del tuo sistema e installalo.
3. Provalo: il programma parte, il log si apre, la radio risponde.

**Il Mac.** Il lavoro «prova-mac» apre il programma su un Mac di GitHub e scrive nel riepilogo com'è andata. Non ferma la bozza. Guardalo prima di pubblicare:

- verde: il .dmg si apre, il programma parte e resta aperto;
- rosso: leggi il motivo nel riepilogo e decidi tu se pubblicare lo stesso o correggere;
- ancora in attesa («Queued»): GitHub non ha trovato un Mac libero. Puoi aspettare, riprovare con **Re-run jobs** o pubblicare senza questa prova.

Se qualcosa non va non pubblicare: correggi e prepara di nuovo la bozza. I file si sostituiscono tutti, e anche le note: se le hai cambiate a mano sul sito, riportale in `packaging/note-release.md`.

**Le prove su Windows.** Un difetto del programma ferma la bozza: il lavoro è rosso e il riepilogo dice quale prova. Quello che non dipende dal programma lascia solo un avviso, sotto «da guardare prima di pubblicare»: librerie che non sono arrivate, tempo scaduto, una prova fallita una volta e passata la seconda.

## 4. Firma

Se non hai ancora creato la chiave, salta al passo 5.

1. Dalla bozza scarica `SHA256SUMS.txt`.
2. In PowerShell, dalla cartella del progetto: `dotnet run --project tools/firma -- firma $HOME\Downloads\SHA256SUMS.txt`
3. Controlla che il numero della versione scritto a schermo sia quello giusto, poi dai la password.
4. Accanto al file compare `SHA256SUMS.txt.sig`.

Firma solo una bozza che hai fatto preparare tu. Se scarichi il file due volte il browser lo chiama `SHA256SUMS (1).txt`: cancella il vecchio e scaricalo di nuovo.

## 5. Pubblica

1. Nella bozza premi la matita (**Edit**).
2. Trascina `SHA256SUMS.txt.sig` nel riquadro dei file e aspetta che finisca di caricarsi.
3. Controlla in basso: **Set as the latest release** spuntato, **Set as a pre-release** no.
4. Premi **Publish release**.

Da questo momento la versione arriva da sola a chi ha il programma aperto, entro circa 6 ore.

Poi guarda **Actions › apt**: aggiorna l'archivio per Debian, Ubuntu e Raspberry. Se è rosso perché manca la firma:

1. carica `SHA256SUMS.txt.sig` nella release;
2. torna in **Actions › apt** e premi **Re-run jobs**.

Parte anche una compilazione «build» per il tag nuovo: vede che la versione è già uscita e finisce subito.

**Una versione pubblicata non si cambia più.** Se ha un difetto, si fa una versione nuova col numero più alto.

## Caso urgente

Una versione normale non si prepara se mancano traduzioni. Per una correzione che non può aspettare:

1. **Actions › build › Run workflow**;
2. scegli il ramo e spunta **Versione urgente**;
3. continua dal passo 3.

Le frasi nuove restano in italiano in tutte le lingue, e una nota nella pagina della versione lo dice. Tutte le altre prove bloccano anche un'urgenza.

## Se qualcosa va storto

**Ho dimenticato la firma e ho già pubblicato.** Carica `SHA256SUMS.txt.sig` nella release. Chi ha già la chiave nel programma intanto rifiuta l'aggiornamento e resta alla versione che ha. Poi rilancia **Actions › apt**.

**Il programma di firma dice che la chiave non è quella giusta.** Stai usando un'altra chiave privata: cerca quella sulla chiavetta. Si può indicare con `--chiave E:\chiave-privata.pem`.

**Il PC si è rotto.** Copia `chiave-privata.pem` dalla chiavetta in `C:\Users\<tu>\YA-CONTEST-chiave` del PC nuovo.

**Ho perso la chiave d'uso o la sua password.** Si passa a quella di riserva, e gli utenti non se ne accorgono:

1. Prendi la chiavetta della riserva e controllala: `dotnet run --project tools/firma -- controlla --chiave E:\chiave-riserva.pem`
2. In `packaging` cancella `chiave-aggiornamenti.pub` e dai il suo nome a `chiave-aggiornamenti-riserva.pub`. Da adesso la vecchia riserva è la chiave d'uso.
3. Crea una riserva nuova, su un'altra chiavetta, come nel passo 1.
4. Fai il commit dei due file e prepara una versione. Firmala con la vecchia riserva: `dotnet run --project tools/firma -- firma $HOME\Downloads\SHA256SUMS.txt --chiave E:\chiave-riserva.pem`. Chi ha il programma la accetta.

**Ho perso la chiave di riserva.** Non succede niente a chi ha il programma. Creane un'altra, come nel passo 1, dopo aver cancellato `packaging/chiave-aggiornamenti-riserva.pub`.

**Le ho perse tutte e due.** Non si recuperano.

1. Chi ha già il programma con le chiavi vecchie non accetterà più aggiornamenti automatici: dovrà scaricare a mano la prima versione con le chiavi nuove. Scrivilo nelle note e dove ti leggono.
2. Cancella i due file `.pub` in `packaging` e sposta via la vecchia `chiave-privata.pem`.
3. Rifai il passo 1.

**Qualcuno può avere la mia chiave d'uso.** È come averla persa, ma con fretta: cambia la password di GitHub, passa alla riserva e pubblica subito una versione. Chi l'ha installata non accetta più la chiave rubata; chi non l'ha ancora installata sì, quindi avvisa gli utenti.

## Da impostare su GitHub

- **Settings › Secrets and variables › Actions**: il segreto `APT_GPG_PRIVATE_KEY` c'è già e resta com'è. La chiave di questa guida invece **non** va messa fra i segreti: sta solo da te.
- **Settings › Actions › General › Workflow permissions**: scegli **Read repository contents and packages permissions**. I lavori che devono scrivere lo chiedono da soli.
- **Settings › Password and authentication** del tuo account: accesso in due passaggi attivo.
- **Settings › General › Releases**: se c'è la voce «Enable release immutability», lasciala spenta. L'archivio apt è una release che cambia a ogni versione, e da accesa non si potrebbe nemmeno caricare una firma dimenticata.

## Strumenti di altri

La compilazione usa versioni precise, controllate con la loro impronta: stanno in `tools/strumenti.sh` e, per le azioni di GitHub, nei file di `.github/workflows`. Per vedere se ce ne sono di più nuove, da Git Bash: `bash tools/controlla-strumenti.sh`. Lo script elenca e basta. Dopo un cambiamento fai una compilazione normale, senza bozza, e guarda che sia verde.

Chi cambia gli script della pubblicazione può provarli su Linux, senza toccare niente di vero, con `tools/prove-pubblicazione/prova.sh`.
