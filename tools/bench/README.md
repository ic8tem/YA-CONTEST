# Banco di prova dei decodificatori (RTTY e CW)

`tools/bench/YaBench` misura in modo **riproducibile** (semi fissi, niente scheda audio) la qualità dei
decodificatori in ricezione di YA-CONTEST, con lo stesso codice usato dall'applicazione:

- **RTTY**: la libreria nativa `yartty` attraverso `RttyEngine` (decoder **A** e **B** di IonoTTY/OK2ZAW,
  decoder **C** = rete DeepRTTY di e04), con gli stessi parametri dell'applicazione (12 kHz, mark 2125 Hz,
  shift 170 Hz, 45,45 Bd, flag `Afc | UnshiftOnSpace`);
- **CW**: `CwAudioDecoder` (CWKey di IZ0JNY), alimentato a blocchi di 20 ms a 12 kHz come la cattura vera,
  pitch 600 Hz.

Non fa parte dell'applicazione e non è nella soluzione: si compila a parte.

## Uso

Prima la libreria nativa (`native/ionotty/build.sh linux`), poi:

```sh
dotnet run -c Release --project tools/bench/YaBench -- all            # RTTY + CW (RTTY: ~15 min)
dotnet run -c Release --project tools/bench/YaBench -- cw             # solo CW (~10 s)
dotnet run -c Release --project tools/bench/YaBench -- rtty --quick   # metà degli scenari, un seme
```

Opzioni:

| opzione | significato |
|---|---|
| `--seeds N` | semi per scenario (RTTY N, CW 2N; predefinito 3) |
| `--only TESTO` | solo gli scenari il cui nome contiene TESTO |
| `--threads N` | lavori in parallelo (il decoder C fa un'inferenza alla volta per processo) |
| `--csv PREFISSO` | scrive anche `PREFISSO.rtty.csv` / `PREFISSO.cw.csv` (un rigo per file e decoder) |
| `-v` | stampa riferimento e copia del primo seme (diagnosi) |
| `--rtty-flags afc,uos,nosq,lowcpu\|none` | flag del motore RTTY (predefinito `afc,uos`, come l'applicazione) |
| `--rtty-scp` | decoder C con una lista di nominativi (MASTER.SCP sintetico, vedi sotto) |
| `--cw-width-factor X`, `--cw-unlocked-width HZ` | larghezza del filtro CW (`CwReceiver.WidthFactor`, `UnlockedWidth`) |
| `--cw-min-snr X`, `--cw-threshold X` | soglia di apertura (`CwDecoder.MinSnrRatio`) e soglia punto/pausa (`ThresholdFactor`) |
| `--cw-unlock-pause MS` | `CwDecoder.UnlockAfterPauseMs` (0 = mai) |
| `--cw-search HZ`, `--cw-notrack` | ricerca del pitch / aggancio automatico spento |

Il risultato è una tabella Markdown su stdout (i messaggi di servizio vanno su stderr).

## Segnali

**Testo da contest**, con nominativi e numeri casuali (un decodificatore non li può indovinare): `CQ TEST
<call> <call> CQ`, scambi `<call> 599 123 123 <call>` e `599 14 14`, `TU <call> TEST`, blocchi QTC del WAE
(`QTC 16/3 QRV?` e righe `1451 4X0NOP 687`). In RTTY ogni passaggio è preceduto e seguito da un a capo,
come nelle macro dei programmi da contest; tra un passaggio e l'altro 0,8–2,5 s senza portante, così ogni
passaggio va riagganciato. In CW chi chiama CQ e chi risponde si alternano (`5NN 123`, `TU 5NN 14`).

**RTTY** (12 passaggi, ~80 s a file): modulatore FSK a fase continua scritto qui (codici ITA2 presi da
`RttyEngine.BaudotCodes`, 1,5 bit di stop, 150 ms di mark prima del testo), segnale analitico, poi canale:

- rumore bianco gaussiano; **SNR = potenza del segnale / potenza del rumore in 3 kHz** (convenzione di
  IonoTTY e di gen_testset.py);
- fading di **Watterson** (CCIR 520) con spettro Doppler gaussiano (spread = 2σ), uno o due cammini:
  *moderate* 0,5 Hz / 1 ms, *poor* 1 Hz / 2 ms, *flutter* 10 Hz / 0,5 ms; QSB di Rayleigh lento (0,2 Hz);
- QSB sinusoidale profondo (20 dB, periodo 8 s);
- frequenza: fuori sintonia di +40 Hz, deriva lineare di 60 Hz lungo il file;
- QRM: un'altra stazione RTTY a +250 Hz 10 dB più forte, o a +120 Hz allo stesso livello; un CW a +60 Hz;
- 50 Bd e shift 200 Hz (dove il decoder C non gira).

Si misura il **CER** (distanza di edit / lunghezza del riferimento, testi normalizzati: maiuscole, spazi e a
capo compressi; come `score.py` di IonoTTY) per **A**, **B**, **C**, per la scelta dell'applicazione prima di
questo lavoro (**App(C)**: sempre C) e per **Auto** (`RttyEngine.Shown(C)`: C se la rete gira, altrimenti
A), più i **nominativi** del riferimento ritrovati identici. A parte: caratteri falsi al minuto su 60 s di
solo rumore.

`--rtty-scp` scrive un MASTER.SCP sintetico di 40 000 nominativi casuali più quelli del testo, **tranne uno
su cinque** (le stazioni nuove, che mancano dalla lista: la lista non le deve rovinare), e lo passa al decoder C
con `RttyEngine.SetCallsignList`.

**CW** (9 passaggi): manipolazione con fronti a coseno di 4 ms, segnale analitico e stesso canale;
**SNR = potenza del tono / rumore in 500 Hz** (convenzione degli skimmer CW). Scenari: 15–40 WPM a +6 dB,
25 WPM da +20 a −3 dB, QSB sinusoidale 10 dB / 5 s, fading di Rayleigh 0,3 Hz, deriva di velocità (22→30 e
32→26 WPM lungo il file), jitter gaussiano del 15 e 25 % su ogni elemento e pausa (manipolazione a mano),
segnale 70 Hz sopra il pitch, due stazioni che si alternano (35/22 WPM e 18/38 WPM, a pitch diversi).
Si misurano CER, nominativi, **tempo di aggancio** (dal primo segno al primo istante con velocità
«agganciata» entro ±15 % di quella vera; mediana) e quante volte non si aggancia mai; a parte i caratteri falsi
al minuto su 60 s di solo rumore.

## Risultati (dicembre 2026)

Misure del 20 dicembre 2026 su Linux x64 (decoder C: AVX2). RTTY 3 semi, CW 10 semi per scenario.
Prima = codice al commit precedente; dopo = questo lavoro. Le reti neurali non sono state toccate.

### RTTY — CER %

`dotnet run -c Release --project tools/bench/YaBench -- rtty`

| scenario | A | B | C | applicazione prima (C) | applicazione dopo (Auto) |
|---|---:|---:|---:|---:|---:|
| awgn +10 dB | 3,7 | 9,9 | 0,0 | 0,0 | 0,0 |
| awgn +3 dB | 9,1 | 11,7 | 0,0 | 0,0 | 0,0 |
| awgn 0 dB | 13,1 | 13,5 | 0,0 | 0,0 | 0,0 |
| awgn −3 dB | 14,0 | 10,6 | 0,0 | 0,0 | 0,0 |
| awgn −6 dB | 13,5 | 12,4 | 0,0 | 0,0 | 0,0 |
| awgn −9 dB | 21,0 | 20,7 | 2,0 | 2,0 | 2,0 |
| awgn −12 dB | 72,4 | 66,8 | 18,8 | 18,8 | 18,8 |
| CCIR moderate +6 dB | 12,3 | 17,3 | 0,2 | 0,2 | 0,2 |
| CCIR poor +6 dB | 19,5 | 16,4 | 0,2 | 0,2 | 0,2 |
| flutter 10 Hz +10 dB | 24,9 | 10,5 | 1,5 | 1,5 | 1,5 |
| QSB Rayleigh 0,2 Hz +6 dB | 12,3 | 13,4 | 0,5 | 0,5 | 0,5 |
| QSB 20 dB / 8 s +3 dB | 43,4 | 43,6 | 20,3 | 20,3 | 20,3 |
| fuori sintonia +40 Hz +3 dB | 11,0 | 12,4 | 0,0 | 0,0 | 0,0 |
| deriva 60 Hz +3 dB | 8,2 | 13,2 | 0,0 | 0,0 | 0,0 |
| QRM RTTY +250 Hz, 10 dB più forte | 5,9 | 13,3 | 0,0 | 0,0 | 0,0 |
| QRM RTTY +120 Hz, stesso livello | 4,9 | 9,7 | 0,0 | 0,0 | 0,0 |
| QRM CW +60 Hz | 3,7 | 15,0 | 12,2 | 12,2 | 12,2 |
| 50 Bd 170 Hz +6 dB | 7,7 | 11,1 | — (non gira) | 100,0 | 7,7 |
| 45,45 Bd 200 Hz +6 dB | 5,7 | 11,6 | — (non gira) | 100,0 | 5,7 |
| **media** | **16,1** | **17,5** | | **13,5** | **3,6** |

Solo rumore: 0 caratteri falsi al minuto per A, B e C.

Osservazioni:

- **C (DeepRTTY) è di gran lunga il migliore** a 45,45 Bd / 170 Hz: perfetto fino a −6 dB, 2 % a −9 dB; A e B
  perdono 4–14 % anche con segnale forte, soprattutto all'inizio di ogni passaggio (aggancio, caratteri spuri
  prima del primo a capo). L'unico caso in cui A batte C è il **QRM di un CW a 60 Hz** (3,7 % contro 12,2 %).
- Se il decoder C non gira (shift diverso da 170 Hz o velocità diversa da 45,45 Bd) la scelta predefinita
  dell'applicazione («C») non mostrava **niente**: `RttyEngine.Shown(C)` ripiega su A.
- **AFC** (`--rtty-flags uos`, senza AFC): per C non cambia niente; per A e B un segnale 40 Hz fuori sintonia
  diventa illeggibile (100 %). L'AFC resta acceso.
- **Lista di nominativi** al decoder C (`--rtty-scp`): miglioramento piccolo ma senza danni (a −12 dB 23 nominativi
  su 54 invece di 20; a −9 dB 53 invece di 52; flutter 51 invece di 50; le stazioni assenti dalla lista non
  peggiorano). Conviene passare il MASTER.SCP che l'applicazione già carica.
- Con 3 semi le differenze sotto 0,5 punti tra due configurazioni non sono significative.

### CW — CER %, nominativi, aggancio

`dotnet run -c Release --project tools/bench/YaBench -- cw --seeds 5`
(prima: `--cw-width-factor 2.5 --cw-unlocked-width 70 --cw-min-snr 4 --cw-unlock-pause 0`)

| scenario | CER prima | CER dopo | nominativi prima | nominativi dopo | aggancio s prima → dopo |
|---|---:|---:|---:|---:|---:|
| 15 WPM +6 dB | 0,9 | 0,9 | 160/160 | 160/160 | 3,9 → 3,9 |
| 20 WPM +6 dB | 0,7 | 0,9 | 160/160 | 160/160 | 3,3 → 3,3 |
| 25 WPM +6 dB | 0,7 | 0,8 | 160/160 | 160/160 | 2,6 → 2,6 |
| 30 WPM +6 dB | 1,7 | 2,1 | 159/160 | 160/160 | 2,4 → 2,4 |
| 35 WPM +6 dB | 3,3 | 2,9 | 156/160 | 160/160 | 2,3 → 2,3 |
| 40 WPM +6 dB | 4,4 | 4,0 | 156/160 | 158/160 | 2,0 → 2,0 |
| 25 WPM +20 dB | 0,7 | 0,7 | 160/160 | 160/160 | 2,3 → 2,3 |
| 25 WPM 0 dB | 99,9 | **71,4** | 0/160 | **21/160** | mai → 16,0 |
| 25 WPM −3 dB | 100,0 | 100,0 | 0/160 | 0/160 | mai |
| 30 WPM −3 dB | 99,9 | 99,9 | 0/160 | 0/160 | mai |
| 28 WPM QSB 10 dB / 5 s +10 | 18,1 | **13,5** | 93/160 | **111/160** | 3,4 → 3,0 |
| 28 WPM Rayleigh 0,3 Hz +6 | 50,9 | **44,4** | 33/160 | **44/160** | 3,9 → 3,5 |
| 22→30 WPM deriva +6 | 0,7 | 0,7 | 160/160 | 160/160 | 3,0 → 3,0 |
| 32→26 WPM deriva +6 | 2,0 | 2,2 | 158/160 | 159/160 | 2,5 → 2,5 |
| 20 WPM jitter 15 % +10 | 2,6 | 2,1 | 144/160 | 146/160 | 2,8 → 2,8 |
| 25 WPM jitter 25 % +10 | 16,9 | 17,0 | 66/160 | 62/160 | 2,4 → 2,4 |
| 30 WPM pitch +70 Hz +6 | 1,7 | 2,3 | 160/160 | 159/160 | 2,8 → 2,8 |
| 35/22 WPM due stazioni +6 | 8,0 | 9,7 | 137/160 | 138/160 | 2,3 → 2,3 |
| 18/38 WPM due stazioni +6 | 25,0 | **21,2** | 105/160 | 104/160 | 3,7 → 3,7 |
| **media** | **23,1** | **20,9** | **2167** | **2222** | 2,7 → 2,7 |

Solo rumore: 0,3 → 0,4 caratteri falsi al minuto (massimo 2 in 60 s, prima e dopo).

Il decodificatore CW classico resta il punto debole: sotto 0 dB in 500 Hz e con QSB profondo non legge
(CWKey misura lo stesso con il suo `bench-hard`: 100 % a 0 dB, 83 % con QSB di 20 dB, contro 0,6 % e 0 % di
DeepCW).

## Che cosa è cambiato dopo queste misure

- `yartty.c`: l'inferenza del decoder C è serializzata con un lock globale. I buffer di lavoro della rete
  (`GPrivate` del glib di compatibilità) sono **uno per processo**, non per thread: due handle con il decoder C
  che lavoravano insieme si rovinavano le finestre a vicenda (in questo banco, con più thread: CER del C dal
  0 % al 90 %). Con un solo handle, com'è l'applicazione oggi, non cambia niente.
- `RttyEngine.Shown(C)` / `DeepRunning`: il decoder da mostrare quando l'utente ha scelto C ma la rete non gira.
- CW: `CwReceiver.WidthFactor` 2,5 → 1,8 (filtro più stretto, media mobile di 0,56 punti invece di 0,4);
  `CwDecoder.MinSnrRatio` 4 → 3,5 (solo dopo i primi 2 s di audio: all'inizio l'istogramma è corto e resta 4);
  nuovo `CwDecoder.UnlockAfterPauseMs` = 1300: dopo una pausa lunga (fine passaggio, spesso cambia stazione e
  velocità) il filtro torna largo finché la velocità non si riaggancia. Senza questo, il filtro stretto peggiorava
  il caso 18/38 WPM (31 % invece di 25 %).

Provati e scartati: soglia che segue il QSB con un picco locale (peggio in tutti i casi: il rumore nelle pause
apre la soglia), `UnlockedWidth` 55 Hz (un carattere spurio all'inizio dei test esistenti), `WidthFactor` 1,2–1,5
(più sensibile a 0 dB ma peggio con le stazioni a velocità diverse), `ThresholdFactor` 0,4/0,5 (nessun guadagno
netto).

## Idee di 2Tone misurate (20 dicembre 2026)

`--rtty-ab` (solo A e B, C non cambia), 3 semi, CER %. Filtro dei toni **raised cosine** (Nyquist, −6 dB =
baud, come 2Tone) al posto della somma mobile su un bit (`--rtty-flags afc,uos,rc`):

| scenario | A somma mobile | A raised cosine | B somma mobile | B raised cosine |
|---|---:|---:|---:|---:|
| awgn +3 dB | 9,1 | 5,6 | 11,7 | 9,0 |
| awgn −9 dB | 21,0 | 26,2 | 20,7 | 26,0 |
| CCIR poor +6 dB | 19,5 | 26,1 | 16,4 | 25,8 |
| flutter 10 Hz +10 dB | 24,9 | 31,8 | 10,5 | 17,7 |
| fuori sintonia +40 Hz | 11,0 | 6,1 | 12,4 | 12,2 |
| deriva 60 Hz | 8,2 | 5,3 | 13,2 | 11,5 |
| QRM RTTY +250 Hz, 10 dB più forte | 5,9 | 0,6 | 13,3 | 13,2 |
| QRM RTTY +120 Hz, stesso livello | 4,9 | 2,4 | 9,7 | 9,9 |
| QRM CW +60 Hz | 3,7 | 6,9 | 15,0 | 21,1 |
| 50 Bd 170 Hz | 7,7 | 5,3 | 11,1 | 12,5 |
| 45,45 Bd 200 Hz | 5,7 | 4,3 | 11,6 | 12,6 |
| **media (19 scenari)** | **16,1** | **15,4** | **17,5** | **18,8** |

Adottato **solo sul decoder A** (`RttyFlags.RcFilter`, di serie nell'applicazione); B resta con la somma
mobile, che regge meglio flutter e fading. Il profilo **Spread** di 2Tone (filtro largo 2×baud con roll-off
0,5, bit letto in due metà sommate in modo non coerente, o le due cose separate) è stato provato e **non**
adottato: peggiora A e B anche su CCIR e flutter (es. flutter B 10,5 → 14,5–16,0 %), dove il decoder B
(ATC + timing bayesiano) fa già meglio.

**Repeat Match** (`src/YaContest.Rtty/RepeatMatch.cs`, prova in `tests/.../RepeatMatchTests.cs`): parole
ripetute sommate bit per bit con gli LLR del decoder A, LLR limitati a ±5 (A arriva a ±30 anche quando
sbaglia, all'aggancio), copia = stessa lunghezza e più di metà dei caratteri uguali, con due sole copie
nessuna parola nuova. A −6 e −9 dB su 12 semi: 12 proposte giuste (tutte correzioni di un errore di A),
1 sbagliata.

## Decodifica guidata dei nominativi (22 dicembre 2026)

`CallsignResolver` (`src/YaContest.Core/Data/CallsignResolver.cs`): il nominativo decodificato si confronta con quelli
attesi (MASTER.SCP, call history, log, band map) con un costo per gli errori tipici del modo (CW: punto↔linea, punto o
linea in più/in meno, E/T spuria ai bordi, carattere spezzato/fuso, «*»; RTTY: cambio lettere/cifre perso, bit
sbagliati del codice ITA2; parole incollate «DL1ABCTEST»). Niente addestramento. Regole: un nominativo letto che è in un
elenco non si cambia salvo un margine di 3 (log naturale); una stazione nuova (forma valida, in nessun elenco) resta con
«?» salvo un margine di 3 (1,5 se il candidato è nel log o in band map); un testo non valido si corregge se il
candidato ha probabilità ≥ 0,5.

```sh
dotnet run -c Release --project tools/bench/YaBench -- calls            # CW (~1 min) + RTTY (~25 min, il decoder C è seriale)
dotnet run -c Release --project tools/bench/YaBench -- calls --cw --seeds 6
YABENCH_CACHE=/tmp/yb dotnet run -c Release --project tools/bench/YaBench -- calls --rtty --seeds 4   # salva/riusa il testo RTTY
dotnet run -c Release --project tools/bench/YaBench -- calls --offline  # senza audio: stazioni nuove ed errori singoli
dotnet run -c Release --project tools/bench/YaBench -- calls --set MarginNew=1.5   # taratura dei parametri
```

Audio sintetico con **nominativi veri** del MASTER.SCP (`data/db`, 50 028); per ogni seme **un nominativo trasmesso su
cinque è tolto dalla lista** data al resolver (stazioni nuove, che non devono essere rovinate). Ogni nominativo trasmesso
si allinea alla copia (distanza di edit) e il «gettone» decodificato (parole toccate, unite senza spazi) va al resolver.
«+ band map» = metà dei nominativi trasmessi più 300 a caso in band map. Prova rapida: `CallsignResolverTests`.

| | CW (CWKey), 6 semi, 1200 nominativi | RTTY C (DeepRTTY), 4 semi, 640 | RTTY A, 4 semi, 640 |
|---|---:|---:|---:|
| giusti, testo grezzo | 52,3 % | 65,9 % | 29,1 % |
| giusti, resolver (MASTER.SCP) | **54,5 %** | **68,0 %** | **33,3 %** |
| giusti, resolver + band map | **57,6 %** | **73,0 %** | **36,6 %** |
| giusti grezzi rovinati dal resolver | **0** | **0** | **0** |
| stazioni nuove giuste: grezzo → resolver | 50,8 → 50,8 % (250) | 69,9 → 69,9 % (136) | 29,4 → 30,1 % (136) |
| cambiati in un nominativo sbagliato (grezzo già sbagliato) | 24 | 18 | 38 |
| di questi senza «?» | 8 | 5 | 4 |

Per scenario (giusti %: grezzo → resolver → + band map):

| scenario | CW | | scenario | RTTY C | RTTY A |
|---|---|---|---|---|---|
| 25 WPM +10 / +6 dB | 100 → 100 → 100 | | awgn −6 dB | 100 → 100 → 100 | 87,5 → 91,3 → 95,0 |
| 25 WPM +3 dB | 91,7 → 94,2 → 96,7 | | awgn −9 dB | 91,3 → 93,8 → 95,0 | 38,8 → 45,0 → 52,5 |
| 25 WPM +1 dB | 41,7 → 48,3 → 50,8 | | awgn −11 dB | 52,5 → 53,8 → 61,3 | 1,3 → 8,8 → 12,5 |
| 25 WPM 0 dB | 2,5 → 3,3 → 3,3 | | awgn −12 dB | 23,8 → 33,8 → 47,5 | 0 → 1,3 → 2,5 |
| 25 WPM −1 dB | 0 → 0 → 0 | | awgn −13 dB | 11,3 → 12,5 → 26,3 | 0 → 0 → 1,3 |
| QSB 10 dB/5 s +10 | 74,2 → 80,0 → 85,0 | | flutter 10 Hz +10 dB | 96,3 → 96,3 → 96,3 | 16,3 → 22,5 → 26,3 |
| Rayleigh 0,3 Hz +6 | 24,2 → 25,8 → 30,0 | | CCIR poor +6 dB | 98,8 → 98,8 → 100 | 47,5 → 55,0 → 57,5 |
| flutter 10 Hz +10 | 4,2 → 5,8 → 16,7 | | QSB 20 dB/8 s +3 dB | 53,8 → 55,0 → 57,5 | 41,3 → 42,5 → 45,0 |
| jitter 15 % +6 | 85,0 → 87,5 → 93,3 | | | | |

Come nell'applicazione (testo intero dentro `CwCallPicker`: nominativi dopo CQ/TEST/DE/QRZ o ripetuti), nominativi
diversi trovati giusti / proposti sbagliati: CW 235/0 → 236/1 (l'unico sbagliato è nel flutter), RTTY C 158/1 → 159/1,
RTTY A 42/0 → 44/0. Il guadagno vero è sui singoli nominativi (proposta sotto il campo, spot dello skimmer, «?»): il
picker già scartava quasi tutto ciò che non si ripete.

Senza audio (`--offline`, 1500 nominativi): stazioni nuove cambiate CW 0 su 1480, RTTY 5 su 1474 (0,3 %);
un errore tipico riparato con il solo MASTER.SCP: CW 4 % (un punto o una linea sbagliati danno quasi sempre un altro
nominativo valido, che resta con «?» e l'alternativa), RTTY 43 % (cambio lettere/cifre perso).

Osservazioni:

- Il limite è il decodificatore: il CW classico sotto +1 dB o con flutter dà testo troppo rovinato (troppi errori per
  nominativo); il resolver aiuta dove gli errori sono 1–2 per nominativo (+3/+1 dB, QSB, jitter; RTTY −9…−12 dB).
- La band map (e il log) conta molto: a −12 dB in RTTY C da 23,8 % a 47,5 %.
- La confidenza per carattere di DeepRTTY (colonna «C+conf» nella tabella completa) aggiunge poco (68,0 → 68,1 %,
  band map 73,0 → 74,4 %): nell'applicazione non è ancora passata.
- Provati e scartati: candidati cercati sui punti e linee senza pause (più vicini, ma la probabilità si disperde: 54,7 →
  53,2 %); margine 1–1,5 per le stazioni nuove con il solo MASTER.SCP (CW: 4 nuove su 250 rovinate per +0,1 punti).
- DeepCW: `--deep` lo prova, ma a blocchi più veloci del tempo reale il testo si ferma dopo circa un minuto (da
  capire nel banco, non nell'applicazione): numeri non riportati.
