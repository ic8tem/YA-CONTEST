# Regolamento completo nelle definizioni dei contest

Ogni definizione in `data/contests/*.json` descrive già punteggio e scambio (`points`, `mults`, `rcvd`, `sent`, `dupe`…).
La sezione facoltativa **`rules`** aggiunge il resto del regolamento, che il programma usa per gli avvisi durante il
contest e per **File › Verifica del regolamento**. I QSO restano sempre registrabili: decide il log checker
dell'organizzatore.

```json
"rules": {
  "source": "Regolamento 2026, https://…, verificato il 2026-12-20",
  "forbidden": [ { "when": { "my": "IT", "his": "IT" }, "reason": "QSO tra stazioni italiane non ammessi" } ],
  "timing": { "durationHours": 48, "maxOperatingHours": 36, "minOffTimeMinutes": 60 },
  "categories": [
    { "id": "SOAB-HP", "label": "Singolo operatore tutte le bande alta potenza",
      "operator": "SINGLE-OP", "transmitter": "ONE", "power": "HIGH", "band": "ALL", "mode": "CW",
      "maxOperatingHours": 36, "minOffTimeMinutes": 60 },
    { "id": "MS", "label": "Multi-operatore un trasmettitore", "operator": "MULTI-OP", "transmitter": "ONE",
      "tenMinuteRule": true, "maxBandChangesPerHour": 8, "notes": "…" }
  ],
  "segments": [
    { "band": "40", "mode": "CW", "minKHz": 7000, "maxKHz": 7040, "forbidden": false, "reason": "CW solo 7000–7040" },
    { "band": "20", "minKHz": 14099, "maxKHz": 14101, "forbidden": true, "reason": "Segmento dei radiofari NCDXF" }
  ],
  "submission": { "method": "web", "address": "https://…", "deadlineDays": 5, "format": "cabrillo", "notes": "" },
  "checks": { "serialIncreasing": true, "zoneMatchesCall": false }
}
```

| Campo | Significato | Cosa fa il programma |
|---|---|---|
| `source` | regolamento usato per questa sezione: URL, versione/anno, data della verifica | mostrato nella verifica |
| `forbidden[]` | QSO non ammessi; `when` è una condizione come quelle di `points` (`my`, `his`, `rel`, `band`, `mode`, `utc`; tipi da `stationTypes`), `reason` il testo per l'operatore | avviso ⚠ sotto il nominativo; conteggio nella verifica |
| `timing` | `durationHours` durata, `maxOperatingHours` ore di attività massime, `minOffTimeMinutes` pausa minima perché conti come off-time, `startTimeUtc` ora d'inizio «HH:mm» (se manca si legge da `when`), `maxOffPeriods` pause al massimo (ARRL RTTY Roundup: 2, valgono le più lunghe), `maxOperatingPeriods` periodi di attività al massimo (VHF 6 ore: 2), `calendarMinutes` ogni minuto è attività o pausa anche all'inizio e alla fine (Stew Perry), `provisional` limiti da confermare, `overHours` che cosa dice il regolamento dei QSO oltre le ore ammesse (`first` contano solo le prime ore, `block` conta un blocco scelto dall'operatore e il programma non lo calcola; se non è scritto si omette, e il programma non afferma niente), `notes` spiegazione in italiano con la fonte | finestra **Visualizza › Ore di attività e pause** (Ctrl+O) e verifica |
| `assistanceFree` | cluster, chat e skimmer ammessi a tutti (CQBBI) | nessun avviso sulla categoria NON-ASSISTED |
| `selfSpotForbidden[]` | modi in cui il regolamento vieta l'autospot sul cluster: `"*"` tutti, oppure `"CW"`, `"SSB"`, `"DIGI"` | Ctrl+Alt+F3 chiede conferma prima di mandarlo |
| `cautions[]` | come `forbidden[]`, per QSO che restano validi (CQBBI: nominativo con «/P») | avviso ⚠ sotto il nominativo; conteggio nella verifica |
| `timing.bandSessions[]` | banda con sessioni a tempo: `band`, `maxMinutes` dal primo QSO, `pauseMinutes` di pausa (CQBBI, 160 m: 10 e 10); un QSO su un'altra banda chiude la sessione | conto alla rovescia accanto all'orologio, avvisi, conteggio nella verifica |
| `categories[]` | categorie ammesse: `id`, `label`, campi Cabrillo (`operator`, `transmitter`, `power`, `assisted`, `band`, `mode`, `overlay`), `powerMaxW`, limiti di tempo propri (`maxOperatingHours`, `minOffTimeMinutes`, `maxOffPeriods`, `maxOperatingPeriods`, `overHours`), `for` tipo di stazione (`stationTypes`, «!F» = tutti gli altri) a cui è riservata la categoria (REF: i francesi; UBA: i belgi), `tenMinuteRule` (con `tenMinuteIncludesMode` se vale anche per il modo, IARU HF), `maxBandChangesPerHour`, `notes` | la categoria dell'intestazione Cabrillo si confronta con questa lista; i limiti della categoria valgono nella verifica |
| `categories[].station`, `time`, `bestClockHours` | CATEGORY-STATION (più valori con «\|»: `PORTABLE\|MOBILE`), CATEGORY-TIME; `bestClockHours`: contano solo le ore d'orologio UTC con più punti (FT4 Field Day: 12) | scelta della categoria; punteggio calcolato sulle ore migliori, solo con `score: sumPoints` |
| `distance.method: km4`, `dupeGridSuffixes` (fuori da `rules`) | km arrotondati tra i centri dei quadrati a 4 caratteri, raggio 6378,16 km; suffissi (`/M`, `/MM`) che da un altro quadrato si possono ricollegare sulla stessa banda | punti e doppi |
| `segments[]` | `forbidden: true` = tratto vietato; `forbidden: false` = per quel modo il contest si fa solo qui (fuori = avviso); `when` facoltativo = a chi vale (es. solo Regione 1: `{"my": "R1"}` con il tipo `R1` in `stationTypes`, per esempio `{"continents": ["EU", "AF"]}`) | avviso ⚠ sotto il nominativo; conteggio nella verifica |
| `submission` | `method` (web, email, robot, other), `address`, `deadlineDays` dalla fine, `format` (cabrillo, edi, adif), `notes` | nella verifica |
| `checks` | `serialIncreasing`: i progressivi ricevuti da una stazione devono crescere; `mixedExchange` (ARRL 10 m): se una stazione manda l'altro tipo di scambio (DX con una sigla, W/VE/XE con un numero) il QSO si accetta come scritto; `sectionMatchesCall` (ARRL 160 m): sezione ARRL/RAC che non torna con l'area del nominativo, accettata come scritta | conteggio nella verifica (e «QSO da rivedere» per la sezione); avviso che non blocca sotto i campi |
| categorie overlay | `overlay` (CLASSIC…) con `maxOperatingHours` e `minOffTimeMinutes`: se l'operatore dichiara l'overlay nella categoria, il programma calcola anche il punteggio delle sole prime ore di attività | riga sotto il punteggio, riepilogo, verifica |
| `stationTypes.<tipo>.callRegex` | espressione sul nominativo (CQBBI: stazioni IQ e IY) | tipo di stazione per punti e avvisi |
| `stationTypes.<tipo>.noCountry` | con `callSuffixes` (es. `["/MM"]`): stazione senza paese (CQ WW: /MM solo zona); zona solo dallo scambio, punti dal continente della zona CQ (zone 20, 28, 40 e zona mancante = altro continente) | punteggio, nessun avviso |

Regole per chi compila:

- Solo dal **regolamento ufficiale** più recente (sito dell'organizzatore). Se un punto non è scritto, non metterlo.
- Le condizioni di `forbidden` usano i tipi di stazione già definiti in `stationTypes`; se ne serve uno nuovo, aggiungilo lì.
- Le bande con il nome usato dal programma: "160", "80", "40", "20", "15", "10", "6", "2" (i 2 m), "70cm"…
- I limiti di tempo di `timing` valgono per tutte le categorie che non hanno i propri: se il limite è solo del singolo operatore, scrivi nelle categorie multi `"maxOperatingHours"` pari alla durata (WAE).
- Il calcolo delle ore è «a minuti» come i log checker: una pausa vale se ci sono almeno `minOffTimeMinutes` minuti interi senza QSO (fra due QSO 1 minuto in più: 12:00 → 13:01 per 60 minuti).
- Se il regolamento non ha limiti di tempo, niente `timing`; se non ha la regola dei 10 minuti, niente `tenMinuteRule`.
- I testi (`label`, `reason`, `notes`) in italiano.

## Campi nuovi e pacchetti delle regole

Le definizioni escono anche da sole, senza una versione del programma (`PUBBLICARE.md`, «Le regole dei contest»). Un programma che in una definizione trova un campo che non conosce rifiuta tutto il pacchetto e tiene le sue regole. Perciò, quando una definizione usa un campo aggiunto da poco a `ContestDefinition`, in `data/regole.json` va alzato `minProgram` alla prima versione che lo conosce. Un **valore** nuovo in un campo vecchio (per esempio un `kind` mai usato prima) il programma non lo riconosce da solo: anche lì va alzato `minProgram`.
