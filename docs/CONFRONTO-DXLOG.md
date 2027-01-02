# Confronto con DXLog.net

Confronto tra YA-CONTEST e **DXLog.net**, il logger per contest nato da 9A5K e oggi mantenuto da K1XM, SM7IUN e
altri. Fonte: il wiki ufficiale <https://dxlog.net/docs/index.php?title=Main_Page>, letto il 2026-12-20
(26 pagine: introduzione, installazione, guida rapida, finestra principale, configurazione del contest, tasti e comandi
di testo, tutti i menu, cluster DXLog.net.DXC, radio e periferiche, informazioni aggiuntive, WRTC, definizione dei
contest, script C#). Il testo è riassunto, non copiato. Lo stato di YA-CONTEST è quello del codice in `src/` alla stessa data.

Legenda — **In YA-CONTEST**: sì / parziale / no, con il posto nel codice. **Priorità** per chi fa contest:
alta (si usa in ogni gara), media (utile a molti), bassa (casi particolari).

## 1. Funzioni a confronto

### Inserimento e flusso del QSO

| Funzione di DXLog | In YA-CONTEST | Priorità | Nota per realizzarla |
|---|---|---|---|
| ESM senza stato: il messaggio dipende solo da Run/S&P, campo col fuoco e contenuto del campo | sì — `MainWindow.OnEnter` (ESM come N1MM) e modo CT/QARTest | — | Già presente; il comportamento di YA guarda anche il doppio (F6 = QSO B4), che DXLog fa con la macro `$QSOB4` |
| **Due serie di messaggi, una per Run e una per S&P** (F1 = CQ in Run, proprio nominativo in S&P) | no — `MacroGroup()` distingue solo CW/SSB/RTTY | alta | Chiavi `CW.RUN.F1` / `CW.SP.F1` in `Settings.Macros`, ripiegando sulle attuali se mancano; MacroDialog con due schede |
| Run/S&P automatico: passa in S&P quando si gira la VFO lontano dalla frequenza di CQ (solo dopo aver trasmesso almeno una volta in Run) | parziale — Ctrl+Su/Giù passa in S&P; Alt+U a mano | alta | In `AppServices` ricordare la frequenza di CQ all'invio di F1 in Run; oltre ±(banda passante) passa in S&P |
| Torna alla frequenza di CQ e in Run (Alt+F4), alternanza CQ ↔ ultima frequenza | no | alta | Salvare `CqFreq` per banda; tasto che fa QSY e `_run = true` |
| F1 forza il Run | no | media | Opzione: F1 → `_run = true` prima dell'invio |
| **Ripetizione automatica del CQ** (Ctrl+R, intervallo in secondi, si ferma a qualunque tasto o appena si scrive nel nominativo) | no | alta | Timer dopo la fine della trasmissione di F1 (evento fine TX del keyer / del WAV); stato visibile nella barra |
| Invio automatico del messaggio Insert dopo N caratteri del nominativo (Auto-CW: lettera + cifra e soglia raggiunta) | no | media | In `OnCallChanged`, solo CW e Run; il resto del nominativo si accoda al buffer del keyer (WinKeyer lo permette) |
| `$CORRECT`: rimanda il nominativo solo se è stato corretto dopo l'invio dell'Insert | no | alta | Ricordare il nominativo inviato con Insert; nel messaggio TU aggiungere `{CALL}` solo se diverso |
| Intelligent Quick QSL: TU corto per N-1 QSO e TU lungo col nominativo ogni N, oppure in base al rate | no | media | Contatore nel messaggio F3; due testi (corto/lungo) per modo |
| Sposta il fuoco sullo scambio dopo l'Insert in Run (stazioni grandi) | parziale — `OnEnter` già va al campo successivo | — | Già così di fatto |
| Recupero dell'ultimo nominativo cancellato (Alt+W / F11 a campo vuoto) | no | media | In `Wipe()` salvare il nominativo; a campo vuoto ripristinarlo |
| Traduzione dei numeri tagliati (T=0, N=9…) nei campi numerici | sì — `CutNumbers` | — | — |
| Scambio indovinato mentre si scrive (database di precompilazione) | sì — call history, CALL3, Master.dta | — | — |
| Ricerca inversa: scrivere lo scambio e premere Spazio per vedere i nominativi che lo hanno | no | bassa | Indice inverso sulla call history; risultato nel pannello Check |
| Locatore di 6 caratteri nel campo del nominativo → distanza e azimut | parziale — frequenza e modo sì; locatore no | bassa | Se il testo è un locatore valido: mostrare km/azimut nella riga informazioni |
| Banda in metri nel campo del nominativo (`20` + Invio = 20 m) | no — `20` viene preso come 14020 kHz | media | Se il numero è un nome di banda del contest, QSY a quella banda (frequenza ricordata per banda) |
| **Comandi di testo** nel campo del nominativo (ESM, NOESM, RPT, SETUP, WRITELOG, RESET, SPOTME, SWAP…) | parziale — solo frequenza e modi | media | Tabella comando → azione in `OnEnter`; pochi comandi utili all'inizio (ESM, CT, RPT, SPOTME, RESET, WRITELOG) |
| Modalità tastiera CW/RTTY (Alt+K): si scrive e parte subito | no (l'RTTY ha il testo cliccabile, ma non la trasmissione libera da tastiera) | alta | Finestra con `TextBox` che invia ogni carattere al keyer (WinKeyer: buffer; DTR/RTS: coda) e al modulatore RTTY |
| Modifica al volo di un messaggio (Maiusc+F1…F7) | no — solo dal menu Macro | media | Piccolo dialogo con il testo della macro, salvato in `Settings` |
| Messaggi aggiuntivi (Ctrl+Alt+F1…F12, pannello Alt+C) | parziale — F1–F12 tutti macro | bassa | Una seconda pagina di macro per Ctrl+Alt+F |
| Velocità CW: Alt+F9/F10 ±2 WPM, Alt+V per scriverla, velocità diversa per radio | parziale — PagSu/PagGiù ±2 WPM | media | Aggiungere Alt+V (campo numerico) |
| Spaziatura tra parole ridotta (6 punti), zeri iniziali nei progressivi, abbreviazioni dei numeri (nessuna / metà / pro) | parziale — numeri tagliati sì (`CwCutNumbers`) | bassa | Opzioni di `Morse.cs` |
| `$DELAY` e altri ritardi nei messaggi | parziale — `PttLeadMs`/`PttTailMs` | media | Macro `{DELAY:ms}` nel testo; vedi anche la richiesta dell'utente sul ritardo di CW/RTTY |

### Log e correzioni

| Funzione di DXLog | In YA-CONTEST | Priorità | Nota |
|---|---|---|---|
| **Nessuna cancellazione: si segna il QSO come non valido (X-QSO, Ctrl+X)**, esportato come `X-QSO:` nel Cabrillo | parziale — si cancella davvero (Canc nella griglia); l'importazione legge `X-QSO` come commento | alta | Campo `Qso.Excluded`; escluso da punteggio e doppi, esportato come `X-QSO:`; Ctrl+X lo commuta. Più onesto e reversibile |
| Ritocco del QSO nel log dalla riga d'inserimento (Su porta dentro il log) | parziale — doppio clic = finestra di modifica | media | Facoltativo: le frecce entrano nella griglia |
| Modalità dopo-gara: modifica di data, ora, banda, modo; inserimento di un log cartaceo | parziale — finestra di modifica | bassa | Campo ora modificabile nella riga d'inserimento quando il modo è attivo |
| Vai al QSO n. (Ctrl+G), ultimo QSO (Ctrl+Q / Ctrl+End) | no | bassa | — |
| Note al QSO (Alt+N) | parziale — c'è `Comment` | bassa | Tasto rapido |
| Registrazione forzata senza controlli (Ctrl+Alt++) | sì — Ctrl+Invio | — | Conflitto di tasti, vedi §3 |
| Pulizia del log, unione di log, controllo zone (QSO con zona diversa da quella attesa) | parziale — controllo all'inserimento (zone da cty.dat) | media | Rapporto "zone sospette" e "nominativi mai visti in MASTER.SCP" prima dell'invio del Cabrillo |
| Rapporto errori e avvisi: violazioni della regola del cambio banda, QSO non validi | sì — `InterlockEngine` verifica a posteriori il log | — | Mostrarlo anche in un menu "Controlla il log" |
| Aggiornamento del database di precompilazione dal proprio log | no | bassa | Esporta call history da log |
| Copia di sicurezza automatica | sì — `BackupFolder`, ogni 10 min | — | — |
| Avvio con l'ultimo log aperto (importante dopo un blackout e in rete) | sì — `LastLogFile` | — | — |

### Finestre e informazioni

| Funzione di DXLog | In YA-CONTEST | Priorità | Nota |
|---|---|---|---|
| Check partial, N+1, check call, check moltiplicatori (per banda) | sì — `CheckPanel` | — | — |
| Prendi il primo suggerimento del Check partial (Alt+Y) | no | media | Tasto che copia il primo risultato nel nominativo |
| Rate: ultimi 10 / 100 QSO, ora corrente, per banda o modo; obiettivi (file `.OBF`) | parziale — rate 10 e 100 in `ScorePanel` | media | Rate dell'ultima ora e dell'ora intera; grafico ora per ora contro un log precedente |
| Statistiche: grafici per ora, per operatore, per azimut, linea del tempo | no | bassa | Riepilogo per ora e banda prima di tutto (si esporta già il riepilogo) |
| Bandmap con spot, nuovi moltiplicatori, doppi, zoom | sì — `SpotPanel`, bandmap fissa nella disposizione larga | — | — |
| Spot manuali (Ctrl+Invio) e spot automatico del nominativo lasciato quando si gira la VFO in S&P | parziale — spot verso il cluster sì (`{SPOT}`) | alta | Spot locali nella bandmap anche senza cluster: indispensabile in categoria unassisted |
| Prendi lo spot sulla frequenza (Ctrl+Spazio), primo spot sopra/sotto che è moltiplicatore (Ctrl+Maiusc+Su/Giù) | parziale — Ctrl+Su/Giù spot non doppio | media | Variante "solo moltiplicatori" di `NextSpot` |
| Spot nascosti se la categoria è unassisted (la connessione resta per l'autospot) | no | alta | Il cluster mostra spot anche in SINGLE-OP non assistito: va bloccato per regolamento |
| Elenco annunci del cluster con priorità (molt nuovo, banda nuova) | parziale — elenco spot | media | Ordinare per valore |
| Finestra S&P / blocco note di stazioni da richiamare | no | bassa | — |
| Mappa del mondo con zona d'ombra (greyline) e spot di sé stessi | parziale — `MapPanel` con zone e linea grigia, senza spot di sé stessi | bassa | Terminatore calcolato dall'ora UTC (`SunLine`) |
| Orologio con stato Run/S&P, operatore, minuto 59 evidenziato (cambio banda imminente) | parziale — barra di stato | bassa | — |
| Note di banda (file `BandNotes.txt`: accordatura ampli per segmento) | no | bassa | Utile con amplificatori senza CAT: testo mostrato in base alla frequenza |
| Informazioni extra da file per nominativo (`.xdt`) | parziale — call history | bassa | — |
| Registratore del contest (due canali MP3, riascolto del QSO con Ctrl+Alt+Invio) | no | media | Registrazione WAV/Opus dell'ingresso audio già aperto per CW/RTTY; segno di tempo per ogni QSO |
| Spettro (Icom, K4, SDR) e salto al primo segnale/vuoto sopra o sotto | parziale — cascata per CW/RTTY (`HWaterfall`), Icom LAN | bassa | Le scansioni del flusso di scope Icom sono già nel trasporto LAN |
| Simulatore Morse Runner / Contest Super Simulator collegati al logger | parziale — simulazioni nei test (`tests/…/Sim`) | media | Allenamento: un simulatore interno che risponde agli F-key sarebbe un vantaggio per i nuovi |

### Radio, CW, periferiche

| Funzione di DXLog | In YA-CONTEST | Priorità | Nota |
|---|---|---|---|
| CAT, polling, CI-V Transceive, niente polling in TX | sì — Hamlib, Icom e Kenwood LAN | — | — |
| Cambio banda Alt+F1/F2 (entrambe le VFO, saltando le bande non ammesse dal contest) | no da tastiera — `QsyBand` esiste | alta | Due tasti che chiamano `QsyBand` sulla banda precedente/successiva della definizione |
| Cambio modo Ctrl+F1/F2 | parziale — `CycleMode` e scritta nel nominativo | media | Tasto rapido (attenzione al conflitto con l'aiuto Ctrl+F1) |
| RIT: Maiusc+Su/Giù (in S&P sposta la VFO), Maiusc+Canc azzera | parziale — Ctrl+PagSu/PagGiù | media | Aggiungere azzeramento RIT e la variante S&P |
| Split (tasto `-` con pannello della frequenza TX) | parziale — si legge lo split | media | Scrivere "UP 2" o una frequenza; Hamlib `set_split_freq` |
| TUNE (Ctrl+T) | sì — pulsante TUNE | bassa | Manca il tasto |
| Reset di tutte le porte (Ctrl+Alt+R, RESET): utile con RF in casa | parziale — `Services.Restart()` dopo le impostazioni | media | Tasto/comando che chiama `Restart()` |
| WinKeyer completo (iambic A/B, ultimatic, hang time, potenziometro) | parziale — `WinkeyerKeyer.cs` | bassa | Esporre i parametri |
| Tono laterale dal PC per keying su porta COM | parziale — keyer audio | bassa | — |
| Voice keyer interno o della radio; registrazione Maiusc+F | parziale — riproduce i WAV, ma non li registra dal programma | media | Registrare i WAV dal microfono con Maiusc+F1…F7 |
| Interfacce SO2R: microHAM, OTRSP, YCCC SO2R Mini, porta parallela | parziale (OTRSP: driver, impostazioni, pannello di prova; una radio sola) | media | `src/YaContest.Radio/So2r/OtrspDevice.cs`: TX prima del PTT, cuffie mono/stereo/invertito, BAND/AUX. Mancano seconda radio e seconda riga |
| Rotore: girare verso il corrispondente SP/LP, stop | sì — Alt+L / Alt+Maiusc+L | — | Manca lo stop |
| Selettore d'antenna RX/TX per banda, antenna RX 1…7 | no | bassa | — |
| Pedale: PTT, "RX wait" | no (PTT hardware fuori dal programma) | bassa | — |
| Trasverter (offset) | non verificato | bassa | Offset per banda nella configurazione radio |
| Diversity (K3/K4, IC-7610, FTDX101) | no | bassa | — |
| Amplificatori | sì, più di DXLog — `src/YaContest.Radio/Amplifier/` | — | — |

### Rete, multi-operatore, servizi

| Funzione di DXLog | In YA-CONTEST | Priorità | Nota |
|---|---|---|---|
| Log condiviso in rete (client/server o UDP) | sì — `PeerLink`, `PeerLog` (TCP, HMAC facoltativo) | — | — |
| **Server dei progressivi** con prenotazione (Spazio o invio di Insert/F2 prenota; annullata solo a riga vuota) | parziale — `serialreq`/`serial` nel protocollo, `SerialFloor` | alta per WPX M/S, M2, SO2R | Prenotazione legata alla riga d'inserimento; rilascio sulla cancellazione |
| Interlock software con priorità (vince il primo / l'ultimo / l'ultimo se il messaggio non è…), interlock ottimistico, interruzione da altre stazioni | parziale — `TransmitInterlock`, `RequestTransmitAsync` | media | Aggiungere il motivo visibile ("CQ", "QSO", "SCAMBIO") e l'opzione "ottimistico" se la rete non risponde |
| Regola del cambio banda (10 min) con avviso colorato | sì — `InterlockRules`, preset per contest | — | — |
| Tipo di stazione (Run/Mult, Run1/Run2) e login dell'operatore (Ctrl+O, OPON), operatore in ogni QSO | parziale — `MultiOpTx`, ruolo; operatore = nominativo della stazione | alta in multi | Login operatore da tastiera; campo operatore nel QSO e `OPERATORS` del Cabrillo; statistiche per operatore |
| Chat (Alt+G invia, Alt+I finestra) | parziale — `SendChat`, ricezione come toast | media | Finestra della chat con storico e destinatario |
| Passaggio di una stazione (Alt+D) con tre messaggi QSY e frequenza di passaggio per banda; Skeds; QSY wizard | no | media | Messaggio "pass" nel protocollo; finestra Skeds con doppio clic per QSY |
| Stato della rete: banda, modo, operatore, frequenza di passaggio, progressivo, testo in invio di ogni stazione | parziale — `StationStatus` nel protocollo | media | Finestra/pannello che mostra la tabella |
| Partner: un secondo operatore ascolta e scrive i nominativi, che arrivano in una pila al run (Alt+Spazio, Alt+1…9) | no | bassa | Molto apprezzato nelle multi grandi e al WRTC |
| Sincronizzazione dei messaggi standard tra postazioni; blocco della registrazione su una postazione | no | bassa | — |
| Sincronizzazione dell'orologio | no (DXLog stesso consiglia un programma esterno) | bassa | Mostrare lo scarto rispetto al principale (c'è già `ts` nella busta) |
| Cluster telnet, RBN, autospot (Ctrl+S, `$SPOTME`, al massimo ogni 10 min e solo se il regolamento lo permette) | parziale — cluster e spot | media | Autospot con il limite del regolamento (campo nella definizione JSON) |
| Programma cluster separato (più nodi, skimmer, liste nere, distribuzione in LAN) | no | bassa | — |
| Trasmissioni UDP (QSO, radio, spot, punteggio, azimut) in XML | sì — `N1mmBroadcaster` (formato N1MM) | — | — |
| Club Log Live Stream | sì — `ClubLogClient` | — | — |
| Punteggio online | sì — `ScoreUploader` | — | — |
| WSJT-X / MSHV | sì — `WsjtxUdp` | — | — |
| Lookup QRZ / HamQTH | sì QRZ | — | — |
| ON4KST chat per VHF | no | bassa | — |
| Previsioni di propagazione (HamCAP/VOACAP) | no | bassa | — |

### Contest, regole, esportazioni, personalizzazione

| Funzione di DXLog | In YA-CONTEST | Priorità | Nota |
|---|---|---|---|
| Oltre 500 contest con formato di definizione aperto e documentato (espressioni regolari, funzioni, liste di moltiplicatori) | sì — 291 file JSON in `data/contests/`, importazione UDC N1MM | — | Vedi il lavoro sull'elenco dei contest DXLog |
| Periodi del contest (cambio automatico, Ctrl+F10/F11) | da verificare nelle definizioni | bassa | — |
| Messaggi predefiniti per contest, ricordati dall'ultima volta | parziale — macro per modo, non per contest | media | Macro salvate per contest (`ContestHeaders` ha già la chiave per contest) |
| Avviso se il contest richiede il server dei progressivi | no | media | Flag nella definizione (WPX, QSO party con progressivo unico) |
| Esportazioni: Cabrillo, Cabrillo ASCII, ADIF (anche con X-QSO, ora al minuto per Club Log), EDI, CSV, testo, riepilogo, invio a SCP | sì quasi tutto — `src/YaContest.Core/Export/` | — | Manca "ora solo al minuto" in ADIF e l'invio del log al database SCP |
| Importazione EDI | no (Cabrillo e ADIF sì) | bassa | — |
| Script C# compilati al volo, assegnabili a tasti e richiamabili da macro | no | bassa | Fuori scopo per ora; i plugin richiedono un'API stabile |
| Ridefinizione dei tasti | no | media | File JSON tasto → azione; serve anche per tastiere non inglesi (vedi §3) |
| Due tastiere (una per riga d'inserimento in SO2R) | no | bassa | Su Windows serve Raw Input |
| Configurazioni alternative da riga di comando (`-cfg=`) | no | bassa | Opzione `--settings file.json` in `Program.cs` |
| Modalità WRTC/arbitro | no | bassa | — |

## 2. Contest

L'elenco dei contest di DXLog (pagina `dxlog.net/sw/contestlist.php` e file collegati) è seguito in un lavoro separato,
che scrive anche le definizioni mancanti: vedi il lavoro sull'elenco dei contest DXLog. Qui non c'è un elenco.

## 3. Tasti rapidi: DXLog e YA-CONTEST

Tasti di YA-CONTEST presi da `MainWindow.OnKey`, `MainWindow.Operator.GlobalKey` e dal testo di `HelpDialog` (`Dialogs.cs`).

### Uguali o quasi

| Azione | DXLog | YA-CONTEST |
|---|---|---|
| Registra / ESM | Invio | Invio |
| Campo successivo (salta l'RST) / tutti i campi | Spazio / Tab | Spazio / Tab (Maiusc+Tab indietro) |
| Messaggi | F1–F7, Ins, + | F1–F12, Ins, + (solo modo CT) |
| Ferma la trasmissione | Esc | Esc |
| Cancella la riga | Alt+W o F11 | Alt+W |
| Spot successivo/precedente nella bandmap | Ctrl+Su/Giù | Ctrl+Su/Giù |
| QSY scrivendo la frequenza nel nominativo | 14020.5 + Invio | 14025.3 o 025.3 + Invio |
| Cambio modo scrivendolo | CW, SSB, RTTY, FT8… + Invio | uguale |

### In conflitto (stesso tasto, azione diversa)

| Tasto | DXLog | YA-CONTEST | Proposta |
|---|---|---|---|
| **PagSu / PagGiù** | scorre il log di 10 QSO | velocità CW ±2 WPM (come N1MM) | Lasciare (gli utenti N1MM lo aspettano), ma aggiungere anche **Alt+F9/Alt+F10** per la velocità |
| **Ctrl+PagSu / PagGiù** | ±24 ore nel log | RIT | Aggiungere Maiusc+Su/Giù per la RIT e Maiusc+Canc per azzerarla |
| **Ctrl+Invio** | mette lo spot nella bandmap | registra forzando i controlli | Forzatura anche su **Ctrl+Alt++** (com'è in DXLog); Ctrl+Invio al massimo come opzione "stile DXLog" |
| **Ctrl+Z** | annulla le modifiche al QSO | modo QTC (solo WAE) | Spostare i QTC su **Alt+L / Ctrl+L** (DXLog: ricevi/invia) o lasciarli solo nel WAE, dove non danno noia |
| **Ctrl+F1** | modo precedente | aiuto dei tasti | Aiuto su **F1 con Maiusc+Ctrl+H** o su un menu; Ctrl+F1/F2 al cambio modo |
| **Alt+L** | griglie lavorate; finestra QTC ricevuti nel WAE | rotore verso il corrispondente | Rotore su **Ctrl+F12 / Alt+F12** (SP/LP) come DXLog; tenere Alt+L se nessuno lo usa per altro |
| **F8–F12** | F8 N+1, F9 check call, F10 check molt, F11 cancella riga, F12 check partial | macro F8–F12 | Lasciare (le macro servono), ma rendere F11 = cancella riga se la macro F11 è vuota |
| **Canc nella griglia del log** | — (in DXLog non si cancella, Ctrl+X segna X-QSO) | cancella il QSO | Ctrl+X = X-QSO; Canc chiede conferma |
| **Alt+U** | — (DXLog usa Ctrl+Tab per Run/S&P) | Run/S&P | Aggiungere anche **Ctrl+Tab** |

### Tasti comuni che mancano in YA-CONTEST

| Azione | DXLog | Nota |
|---|---|---|
| Banda giù / su | Alt+F1 / Alt+F2 | il più usato dopo gli F-key |
| Torna alla frequenza di CQ (e in Run) | Alt+F4 (Maiusc+Alt+F4) | — |
| Ripetizione del CQ | Ctrl+R | — |
| Trasmissione da tastiera CW/RTTY | Alt+K | — |
| ESM acceso/spento | Ctrl+M | YA: solo dal menu Impostazioni |
| Velocità CW da scrivere | Alt+V | — |
| TUNE | Ctrl+T | YA: solo pulsante |
| Spot verso il cluster / autospot | Alt+F3 / Ctrl+S | YA: macro `{SPOT}` |
| Prendi lo spot sulla frequenza; primo spot molt sopra/sotto | Ctrl+Spazio; Ctrl+Maiusc+Su/Giù | — |
| Modifica al volo del messaggio | Maiusc+F1…F7 | — |
| Nota al QSO | Alt+N | — |
| Prendi il primo suggerimento del Check partial | Alt+Y | — |
| Login operatore | Ctrl+O | multi-op |
| Chat / passa una stazione / sked | Alt+G / Alt+D / Alt+E | multi-op |
| Ripristina le interfacce | Ctrl+Alt+R | — |
| Split | `-` | — |
| Pareggia le due VFO; scambia le VFO | Ctrl+F4; Alt+tastierino * | SO2V |
| Cambia radio/VFO attiva | tastierino * (o Su/Giù fra le righe) | SO2R/SO2V |
| Cuffie: radio 1, radio 2, radio col fuoco, stereo | Ctrl+Alt+A / T / L / S | SO2R |

Nota sulle tastiere italiane: DXLog avverte che Ctrl+Alt equivale ad AltGr, per cui molte combinazioni Ctrl+Alt
collidono con i caratteri AltGr (su tastiera italiana AltGr+è = `[`, AltGr+ò = `@`…) e con tasti riservati dal sistema;
per questo offre la ridefinizione dei tasti. YA-CONTEST dovrebbe evitare le combinazioni Ctrl+Alt per le funzioni
principali, o renderle ridefinibili.

## 4. SO2R, SO2V e multi-operatore: cosa vale la pena prendere

**SO2V (una radio, due VFO)** — è la cosa più utile per chi ha una sola radio con doppio ricevitore (IC-7610, K4,
FTDX101, e già oggi IC-7300 con VFO A/B). Modello logico di DXLog: due "radio" con un trasmettitore in comune, una riga
d'inserimento e una bandmap per ciascuna VFO; si cambia fuoco con Su/Giù o tastierino `*`. Abitudini consigliate:
Run sulla VFO principale (orecchio sinistro, dove c'è la RIT) e S&P sulla secondaria; con radio a doppio ricevitore si
usa lo split per trasmettere sulla VFO col fuoco; il tasto "CQ rapido" (Maiusc+Ctrl+F1) porta il fuoco sulla
principale, mette in Run e chiama CQ; Ctrl+F4 pareggia le VFO; il cambio banda agisce su entrambe le VFO per non
trasmettere su una banda su cui ampli e antenna non sono pronti. In RTTY SO2V serve FSK con due porte: si può
rimandare. In YA-CONTEST basta all'inizio una seconda riga d'inserimento legata alla VFO B (Hamlib la gestisce già).

**SO2R** — DXLog distingue SO2R semplice (fuoco a mano, comandi per le cuffie) e SO2R avanzato con *scenari*: per
ogni F-key una sequenza di comandi (fuoco TX/RX, cuffie `$R1R2`, invio `$F1`, `$ALTERNATECQ` per il CQ alternato
sulle due radio) scelti con Ctrl+Alt+1…8. Il punto da non dimenticare: con due QSO in corso i progressivi vanno
presi da un **server dei progressivi** con prenotazione, altrimenti il numero inviato e quello registrato divergono
(WPX, QSO party). Per YA-CONTEST l'ordine sensato è: (1) due righe d'inserimento e due radio; (2) un dispositivo OTRSP
(protocollo aperto, una seriale) per TX e cuffie; (3) prenotazione del progressivo, che il protocollo multi-op già
prevede; (4) solo dopo, gli scenari.

**Multi-operatore** — YA-CONTEST ha già log condiviso, chat, interlock e regola del cambio banda, a volte con più
attenzione di DXLog (le verifiche a posteriori del log). Da DXLog conviene prendere:
- login dell'operatore (Ctrl+O) e operatore scritto in ogni QSO, con blocco dei messaggi se nessuno è collegato;
- passaggio dei moltiplicatori (Alt+D) con la *frequenza di passaggio* per banda e stazione, i tre messaggi di QSY
  (chiedi, dai la frequenza, TU e registra) e l'avviso sulla stazione che riceve, più la finestra Skeds;
- tabella dello stato della rete (banda, modo, operatore, progressivo, testo in invio di ogni postazione);
- nell'interlock, il motivo visibile del blocco ("CQ", "QSO", "SCAMBIO") e l'opzione di interlock ottimistico;
- l'avvio automatico con il log giusto: DXLog insiste che aprire un log sbagliato in rete costringe a fondere i log;
- in caso di WAN/satellite, client/server e mai UDP su Wi-Fi o Internet (consiglio di DXLog per le spedizioni).

## 5. Quindici miglioramenti, in ordine di priorità

1. **Messaggi separati per Run e S&P** (F1 = CQ in Run, il proprio nominativo in S&P; Insert e + diversi), con passaggio
   automatico a S&P quando si gira la VFO lontano dalla frequenza di CQ e **Alt+F4** per tornarci in Run.
2. **Ripetizione automatica del CQ** (Ctrl+R, intervallo impostabile, si ferma a qualunque tasto o appena si scrive).
3. **Cambio banda da tastiera** Alt+F1/Alt+F2 limitato alle bande del contest, e banda scritta nel nominativo (`20` = 20 m).
4. **X-QSO invece della cancellazione**: Ctrl+X segna il QSO non valido, escluso dal punteggio, esportato come `X-QSO:`.
5. **Spot nascosti in categoria non assistita** (con autospot ammesso se il regolamento lo prevede) e **spot locali**
   nella bandmap con Ctrl+Invio / al cambio di frequenza in S&P.
6. **Trasmissione da tastiera** CW e RTTY (Alt+K).
7. **`$CORRECT`**: nel TU il nominativo si ripete solo se è stato corretto dopo l'Insert.
8. **Risolvere i conflitti di tasti** con le abitudini DXLog/N1MM: Ctrl+Alt++ per la forzatura, Ctrl+F12/Alt+F12 per il
   rotore, Alt+F9/F10 per la velocità, Ctrl+Tab per Run/S&P, Maiusc+Su/Giù e Maiusc+Canc per la RIT; e più avanti un
   file di ridefinizione dei tasti.
9. **SO2V** con due righe d'inserimento (VFO A e B), una bandmap per VFO, Ctrl+F4 pareggia, tastierino `*` cambia VFO.
10. **Login dell'operatore** e operatore in ogni QSO (Cabrillo `OPERATORS`, statistiche per operatore) nel multi-op.
11. **Prenotazione del progressivo** dal server (Spazio o Insert prenota) per WPX multi e SO2R, con avviso se il contest
    lo richiede.
12. **Passaggio dei moltiplicatori e Skeds** (Alt+D, frequenza di passaggio per banda, tre messaggi di QSY) e tabella dello
    stato della rete.
13. **Comandi di testo** nel campo del nominativo (ESM/NOESM, RPT, SPOTME, RESET, WRITELOG, SETUP) e i tasti mancanti
    più comuni: Ctrl+M (ESM), Alt+V (velocità), Ctrl+T (TUNE), Alt+N (nota), Alt+Y (primo partial), Ctrl+Alt+R (reset porte).
14. **Modifica al volo dei messaggi** (Maiusc+F-key) e macro ricordate per contest; macro `{DELAY}` nei messaggi.
15. **Registratore del contest** (audio di tutta la gara con segno di tempo per QSO e riascolto), e in seguito Quick QSL
    intelligente e un simulatore d'allenamento collegato agli F-key.
