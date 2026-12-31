# Studio di altri 31 programmi e pagine per i contest

Letti il 31/12/2026: le pagine dei progetti, non il codice. Nulla è stato eseguito, copiato o provato, e quello che i progetti dicono di sé non è stato verificato. La pagina di SH6 (s53m.com) si è aperta vuota: vale quello che ne dice il suo deposito su GitHub. Il primo studio è in `STUDIO-PROGETTI-GITHUB.md`.

## Già preso, in questa versione

| Idea | Da dove viene | Dove si trova |
|---|---|---|
| Istogramma delle distanze e QSO più lontani nei contest VHF | EDIAnalitika (MIT) | pagine delle statistiche |
| Scambio diverso da quello che la stessa stazione ha mandato negli altri QSO | log_check (MIT) | File › Verifica del regolamento |
| Nominativo lavorato una volta e quasi uguale a uno collegato più volte | log_check (MIT) | File › Verifica del regolamento |

Solo l'idea: il codice è scritto da capo.

## Cosa conviene fare dopo, in ordine

| # | Novità | Cosa ci guadagna l'operatore | Lavoro | Da dove viene |
|---|---|---|---|---|
| 1 | **Confronto fra 2–4 log** (fatto): moltiplicatori che gli altri hanno e tu no, QSO che hai solo tu, vantaggio ora per ora | capire dove si è perso il contest | medio, il motore di verifica c'è già | SH6, Contest-Log-Analyzer |
| 2 | **Controllo del log con l'archivio RBN** prima dell'invio: il nominativo mai sentito dagli skimmer e quasi uguale a uno sentito spesso | trovare nominativi sbagliati anche se lavorati una volta | medio; circa 70 MB per giorno di gara, da scaricare solo su richiesta | log_check |
| 3 | **Il rotore non si muove** (fatto): se dopo il comando la posizione non cambia, avviso e nuovo tentativo | accorgersi di un rotore bloccato o di un cavo staccato | piccolo | alfaspid-rotor-control (MIT) |
| 4 | **Dove mi sentono** (fatto): quanti skimmer sentono il tuo CQ, da quali zone e quanto forte | scegliere banda e antenna | piccolo o medio, l'avviso di spot c'è già | DXLogCustom |
| 5 | **Replay del contest** (fatto) sulla mappa delle statistiche | bello da pubblicare | piccolo | EDIAnalitika (MIT) |
| 6 | **Errori più frequenti in CW** (fatto): coppie di caratteri copiate male, ricavate dall'incrocio dei log | sapere cosa allenare | piccolo | dryrun-cw |
| 7 | **PTT finché si tiene premuto un tasto** | parlare in SSB senza pedale | piccolo, con un tempo massimo di sicurezza | DXLogCustom |
| 8 | **Avviso temporale** dalle previsioni | staccare le antenne in tempo | medio; serve un servizio meteo che lo permetta | QSOXchange (GPL) |

Il punto 2 ha numeri pubblicati dall'autore, su 9 log del CQ WW CW: le segnalazioni «probabili» erano giuste nell'84 % dei casi e trovavano il 12 % degli errori. Senza RBN, il solo confronto fra nominativi simili era giusto nel 16 %: per questo da noi compare solo accanto a un nominativo che non è in MASTER.SCP. L'autore ha anche scartato, provandoli, il controllo della banda sbagliata e quello dell'orologio con l'RBN.

## Contest da valutare

- **OK1WC Memorial (MWC)**: già fra i mancanti del primo studio; lo gestisce anche JNRLog.
- **Swiss XMAS Contest (USKA)** in FT4 col cantone: usa un messaggio FT4 modificato, che solo WSJT-SWISS mostra giusto.
- **FT4 Field Day** e **TA WW DX** (CW, RTTY, SSB): (fatto), dai regolamenti ufficiali.
- **Samuel Morse Memorial**, **Tuesday's Telegraphy Contest**: hanno una definizione per N1MM o Not1MM. Prima servono regolamento ufficiale e classifiche online degli ultimi tre anni.

Le definizioni di N1MM (`.udc`) si possono già importare da **File › Importa**.

## I progetti e le pagine

| Progetto | Cosa fa | Esito |
|---|---|---|
| joewww/dryrun-cw | allenatore CW nel browser, con ESM | proposta 6; già visto nel primo studio |
| iu2bnl/DxStation | log di stazione per Windows con FT8, cluster e contest | non è un logger da contest puro: niente di nuovo |
| rdSuite (OM0RX) | log, contest e skimmer CW neurale, soprattutto per Mac e FlexRadio | gratis, sorgente chiuso tranne rdNexus: funzioni simili alle nostre |
| N1MM, contest definiti dagli utenti | 408 file `.udc` | contest da valutare |
| AIO (WD8KNC) | logger multiutente per Windows | solo una scheda, niente di nuovo |
| hamqso.app, confronto fra logger | guida a N1MM+, DXLog, Win-Test, N3FJP, TLF, Wavelog | utile per spiegare le differenze: YA-CONTEST non c'è |
| Tucnak (OK1ZIA) | logger VHF, anche Android | mappa polare; scatter da aerei già presente |
| sp6ina/SPLogbook | log e controllo stazione in Rust | GPL-3; dove il regolamento non è verificato non dà punteggio, come noi con «da verificare» |
| USKAch/wsjtx-swiss-3 | WSJT-X col cantone svizzero | contest da valutare |
| ftl/hellocontest | logger CW per Linux | funzioni già presenti |
| mbridak/not1mm | logger per Linux e macOS | funzioni già presenti |
| ok1xoe/MacContestLogger | logger per macOS, in ceco | GPL-3; registrazione e riascolto dei QSO, ora anche da noi |
| 4Z1KD/IARC-Logger, 4Z1KD/HolyLogger | logger per l'Holyland Contest | niente di nuovo |
| 4l-rf-lab/georgia-ham-contest | una pagina HTML | nessuna descrizione |
| N7DR/drlog | logger CW per Linux | GPL-2; la pagina non lo descrive |
| IU4JNR/JNRLog | logger per FlexRadio e TCI | solo l'installatore, niente sorgente; fa anche il CQ Bande Basse Italia |
| DeXTeRGT/DXLogCustom | finestre e script per DXLog | proposte 4 e 7 |
| Thomas-PA1M/alfaspid-rotor-control | rotore SPID con Node-RED | MIT; proposta 3 |
| darvark/contest_logger | logger per Linux e Windows | funzioni già presenti |
| ezypezy22/qsoxchange | log, contest e attivazioni, anche Android | GPL; proposta 8 |
| cmatei/contests | i log di YO3GEK | log di un'altra persona: non usati |
| s56oa/EDIAnalitika | analisi di log EDI nel browser | MIT; preso l'istogramma, proposta 5 |
| WU6P/log_check | controllo del log prima dell'invio | MIT; presi due controlli, proposta 2 |
| W6OP/ContestLogAnalyzer | incrocio dei log di CW Open e HQP | MIT; stesso principio del nostro incrocio |
| kd4d/Contest-Log-Analyzer | confronto fra log dopo la gara | proposta 1 |
| F8EHJ/qTLF | logger in Qt, regole in JavaScript | ricerca nel log per campi (`band:40 is:dupe`): idea da tenere |
| s53zo/SH6 e la pagina SH6 | analisi e confronto di log nel browser | proposta 1 |
| toma63/contest-cabrillo | da foglio di calcolo a Cabrillo | niente di nuovo |
| patrickrb/rttyaf | RTTY su Android | niente per i contest da PC |
