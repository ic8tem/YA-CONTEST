# Studio di 17 progetti GitHub per i contest

Letti il 31/12/2026, solo codice e documenti: nulla è stato eseguito, copiato o provato. Le licenze decidono cosa si può usare: MIT e BSD sono compatibili con la GPL-3.0 di YA-CONTEST; da AGPL e da chi non ha licenza si prendono solo le idee.

## Cosa conviene fare, in ordine

| # | Novità | Cosa ci guadagna l'operatore | Lavoro | Da dove viene |
|---|---|---|---|---|
| 1 | **Registratore audio con riascolto del QSO** (fatto) | riascoltare un nominativo dubbio, dal log, durante o dopo il contest | medio | sq3rx/QSOCapture (MIT) |
| 2 | **Avviso «ti hanno spottato»** (fatto) | sapere quando arriva il pileup e se lo spot è sbagliato | piccolo | s55oo/POUNCer (AGPL, solo l'idea) |
| 3 | **Aperture di banda dagli spot** (fatto) in HF | decidere quando cambiare banda | medio | IU3BTY/HamContestMap (MIT), POUNCer |
| 4 | **Controlli EDI in più** (fatto): nominativo quasi uguale a uno noto dallo stesso locatore, locatore diverso dal solito, caratteri accentati, righe troppo lunghe | trovare errori prima dell'invio | piccolo o medio | s56oa/HamLogTools (MIT) |
| 5 | **Solo skimmer vicini** | meno spot di stazioni che da qui non si sentono | piccolo | jcarter-labs/spot_filt (MIT) |
| 6 | **«Chiedigli il QSY»**: dopo il QSO, le bande dove quel moltiplicatore manca | moltiplicatori in più | piccolo | HamContestMap (MIT) |
| 7 | **Pagina in sola lettura per telefono o monitor** in rete locale | punteggio e ritmo su un secondo schermo | medio | HamContestMap (MIT), chibondking/contestpulse (AGPL, solo l'idea) |
| 8 | **«Chi corre poco»**: stazioni che di solito fanno poco Run, da prendere subito | priorità in S&P | grande | POUNCer (AGPL, solo l'idea); dati di terzi da scaricare |

Dati utili per scriverle:

- **1**: memoria circolare di almeno 30 s; il pezzo va da 8–10 s prima a 15–20 s dopo la registrazione del QSO, con un tetto di spazio su disco.
- **3**: spotter del proprio continente, ultimi 10 minuti, nominativi distinti di altri continenti: almeno 5 = aperta, meno = locale, nessuno spot = chiusa.
- **4**: distanza di Levenshtein fino a 2; locatore sospetto se quello solito copre almeno il 60 % di 3 o più presenze.
- **5**: AR-Cluster 6 e DXSpider filtrano per spotter; CC Cluster no, lì il filtro si fa nel programma.

## Da controllare nel programma

Differenze trovate leggendo, non ancora provate:

- **NAQP**: `HI` ricevuto da HI8 (Repubblica Dominicana) e da KH6 (Hawaii) sono due moltiplicatori; da noi potrebbero contare uno solo.
- **YOTA**: per un operatore oltre 25 anni di un altro continente `conval` dà 3 punti, noi 2.
- **FT-710**: `n1mm-scope-bridge` distribuisce lo spettro su 850 punti, noi su 791 centrati a 425: circa il 7 % di differenza verso i bordi. Serve una prova con la radio. La risposta a `EX030126;` dice se la SCU-LAN10 è attiva.
- **LABRE DX**, **LZ DX**: doppi e moltiplicatori contati in modo diverso; già dubbi nei nostri appunti.

## Contest che ci mancano

In `ftl/conval`: ICWC MST, OK1WC (MWC), UN DX (regolamento su undxc.kz), UBA ON, BCC QSO Party, Tesla HF. Prima di aggiungerli servono il regolamento ufficiale e le classifiche online degli ultimi tre anni. `contest-rules` non ne ha di nuovi.

## I progetti

| Progetto | Cosa fa | Licenza | Esito |
|---|---|---|---|
| Eugen68/HamContest | libreria RTTY .NET | nessuna | niente codice utilizzabile |
| sq3rx/QSOCapture | registra l'audio e un pezzo per ogni QSO | MIT | proposta 1 |
| hb9tvk/nmdsuite | gestione del National Mountain Day per chi lo organizza | nessuna | idea per la verifica dei log |
| StephenGenusa/agn-agn | elenchi di nominativi attivi da 29 fonti | MITNC-1.0 | la licenza ha restrizioni in più (anche sull'uso di Claude): non si usa |
| chibondking/contestpulse | tabellone web in tempo reale | AGPL-3.0 | proposta 7, solo idea |
| mykhailo-petrenko/contest-log-matcher | controlla e calcola log Cabrillo, senza incrociarli | GPL-3.0 | niente di nuovo |
| ftl/cabrillo | lettura e scrittura Cabrillo in Go | MIT | già presente |
| Cygnus-Strategy/contest-rules | 16 contest in YAML con casi di prova | BSD-3 | utili i casi di prova |
| s56oa/HamLogTools | controllo e incrocio di log EDI | MIT | proposta 4 |
| ftl/conval | circa 60 contest in YAML | MIT | contest mancanti e confronto |
| VFODeck/ADIF-to-Cabrillo-EDI | convertitore | MIT | già presente |
| Reid-n0rc/n1mm-scope-bridge | spettro FT-710 verso N1MM | GPL-3.0 | verifica della scala |
| IU3BTY/HamContestMap | mappe dei moltiplicatori | MIT | proposte 3, 6 e 7 |
| jcarter-labs/spot_filt | filtri per i cluster | MIT | proposta 5 |
| s55oo/POUNCer | aiuto S&P per N1MM | AGPL-3.0 | proposte 2, 3 e 8, solo idee |
| joewww/dryrun-cw | allenatore di pileup CW | pubblico dominio | lavoro grande, non prioritario |
| ZP5DXS/dxclock | pannello web generale | nessuna | niente per i contest |
