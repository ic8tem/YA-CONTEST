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
| `timing` | `durationHours` durata, `maxOperatingHours` ore di attività massime, `minOffTimeMinutes` pausa minima perché conti come off-time | ore usate e pause nella verifica |
| `categories[]` | categorie ammesse: `id`, `label`, campi Cabrillo (`operator`, `transmitter`, `power`, `assisted`, `band`, `mode`, `overlay`), `powerMaxW`, limiti di tempo propri, `tenMinuteRule`, `maxBandChangesPerHour`, `notes` | la categoria dell'intestazione Cabrillo si confronta con questa lista; i limiti della categoria valgono nella verifica |
| `segments[]` | `forbidden: true` = tratto vietato; `forbidden: false` = per quel modo il contest si fa solo qui (fuori = avviso); `when` facoltativo = a chi vale (es. solo Regione 1: `{"my": "R1"}` con il tipo `R1` in `stationTypes`, per esempio `{"continents": ["EU", "AF"]}`) | avviso ⚠ sotto il nominativo; conteggio nella verifica |
| `submission` | `method` (web, email, robot, other), `address`, `deadlineDays` dalla fine, `format` (cabrillo, edi, adif), `notes` | nella verifica |
| `checks` | `serialIncreasing`: i progressivi ricevuti da una stazione devono crescere | conteggio nella verifica |

Regole per chi compila:

- Solo dal **regolamento ufficiale** più recente (sito dell'organizzatore). Se un punto non è scritto, non metterlo.
- Le condizioni di `forbidden` usano i tipi di stazione già definiti in `stationTypes`; se ne serve uno nuovo, aggiungilo lì.
- Le bande con il nome usato dal programma: "160", "80", "40", "20", "15", "10", "6", "2" (i 2 m), "70cm"…
- Se il regolamento non ha limiti di tempo, niente `timing`; se non ha la regola dei 10 minuti, niente `tenMinuteRule`.
- I testi (`label`, `reason`, `notes`) in italiano.
