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

## Le regole dei contest

Le regole (i file di `data/contests` e `data/lists`) si possono aggiornare **senza fare una versione del programma**. GitHub ne fa un pacchetto con un numero suo, tu lo firmi e lo pubblichi, e i programmi già installati lo scaricano da soli. Serve la chiave del passo 1: senza, nessun programma usa regole scaricate.

### Pubblicare un pacchetto

1. Correggi i file in `data/contests` o `data/lists`.
2. In `data/regole.json` alza `number` di uno e metti la data di oggi. È il numero del pacchetto, non c'entra con la versione del programma.
3. Solo se le regole usano un campo che le versioni più vecchie non conoscono, scrivi in `minProgram` la prima versione che lo conosce. Le altre non scaricano il pacchetto e tengono le loro regole.
4. Fai il commit e il push.
5. Sul sito: **Actions › regole › Run workflow**, e scegli il ramo. In pochi minuti controlla tutte le definizioni e prepara la bozza «Regole dei contest, pacchetto N». Il riepilogo dice quali contest sono cambiati dal pacchetto di prima: guarda che siano quelli che volevi.
6. Dalla bozza scarica `SHA256SUMS-regole-N.txt` e firmalo: `dotnet run --project tools/firma -- firma $HOME\Downloads\SHA256SUMS-regole-N.txt`. Deve dire «Firmo le REGOLE DEI CONTEST, pacchetto N».
7. Nella bozza premi la matita, carica `SHA256SUMS-regole-N.txt.sig`, lascia spuntato **Set as a pre-release** e premi **Publish release**.
8. Guarda **Actions › regole**: ricontrolla la firma. Se è rosso perché manca, caricala e premi **Re-run jobs**.

Il pacchetto arriva entro circa 6 ore a chi ha il programma aperto, mai durante un contest. Un log già cominciato tiene le regole con cui è nato.

**Un pacchetto pubblicato non si cambia più.** Se è sbagliato, correggi e pubblica quello col numero dopo. Se è un guaio, intanto cancella la release: chi non l'ha ancora presa non la prende più. Chi l'ha già presa può tornare indietro da Impostazioni › Rete, «Torna alle regole del programma».

Quando prepari una versione del programma lascia in `data/regole.json` il numero dell'ultimo pacchetto, se le regole sono le stesse. Se le hai cambiate ancora, alzalo: il programma usa le regole col numero più alto fra le sue e quelle scaricate.

Il tag è `regole-N`, senza la «v»: i programmi installati non lo scambiano per una versione, e l'archivio apt non si muove. Ogni tanto cancella dal sito i pacchetti vecchi e tieni gli ultimi tre: le versioni fino alla 0.9.12 cercano gli aggiornamenti solo fra le ultime 15 release.

### I regolamenti cambiati

Il giorno 3 di ogni mese GitHub legge la pagina del regolamento di ogni contest e la confronta con quella del mese prima. Lo fa un posto solo: i PC degli utenti non lo fanno più. Rispetta i siti che non vogliono essere letti dai programmi, e non legge `www.ari.it`.

Il risultato è nel riepilogo di **Actions › regolamenti** e in **Releases**, nella bozza «Regolamenti da riguardare». Quella bozza la vedi solo tu e **non va pubblicata**: tiene anche la memoria per il mese dopo. La prima volta registra soltanto la situazione di partenza.

Se c'è qualcosa da riguardare trovi anche una segnalazione in **Issues**, «Regolamenti dei contest da riguardare», e GitHub ti avvisa per posta se segui il progetto (**Watch**). È sempre una sola: si aggiorna, prende un commento quando cambia un altro regolamento, e si chiude da sola quando l'elenco è vuoto. È pubblica, e dentro ci sono solo i nomi dei contest e gli indirizzi dei regolamenti. Se la chiudi a mano si riapre al prossimo cambiamento.

GitHub non interpreta i regolamenti: dice quali pagine sono diverse. Per ognuna:

- se è cambiata una regola, correggi il contest in `data/contests`: al controllo dopo esce dall'elenco da solo;
- se non c'è niente da correggere (una data, un logo), **Actions › regolamenti › Run workflow** e scrivi il suo identificativo in «Già riguardati», oppure `tutti`.

Se per 60 giorni non c'è nessun commit, GitHub può spegnere i lavori a calendario: si riaccendono dalla pagina del lavoro, con **Enable workflow**.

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
