# Amplificatore Italab (Silent Remote Control ITB)

Il controllo dell'amplificatore è derivato da **PC Controller 1K** di IC8TEM (v1.5.1, C#/Avalonia), riusato con il
permesso dell'autore. Codice: `src/YaContest.Radio/Amplifier/`, prove: `tests/YaContest.Tests/ItalabTests.cs`.

## Porta seriale

- 115200 baud, 8N1, nessun controllo di flusso, testo Latin-1.
- All'apertura **DTR e RTS alti** (come jssc nello sketch Processing originale).
- Su Windows la porta si apre prima "come jssc" con le API Win32 (`Win32SerialTransport`, necessario per alcuni
  adattatori CH340 che rifiutano System.IO.Ports), poi con System.IO.Ports; se il driver non accetta DTR/RTS si resta
  con le linee basse.
- L'apertura resetta l'Arduino: le richieste di stato partono dopo 2 s.

## Comandi PC → amplificatore

| Comando | Significato |
|---|---|
| `OP_ON\n` / `OP_OFF\n` | OPERATE / STANDBY |
| `reset\n`, dopo 1 s `reset_off\n` | reset delle protezioni |
| `B0\n`..`B6\n` | filtro: 0=160, 1=80, 2=40, 3=30/20, 4=17/15, 5=12/10, 6=6 m (solo in MANUALE) |
| `A0\n` | commuta AUTO ↔ MANUALE (interruttore, la cifra non indica lo stato) |
| `nominativo`, `banda`, `auto` | richieste di stato dopo l'apertura, **senza** `\n`, a 2 s e poi ogni 1,5 s |

## Messaggi amplificatore → PC (righe terminate da `\n`, nessun polling)

| Messaggio | Significato |
|---|---|
| `P<n><0/1>` | spie: 2 RESET, 3 ON AIR, 4 allarme SWR, 5 allarme PWR, 6 allarme CURR, 7 allarme TEMP |
| `S1<v>` / `S2<v>` | potenza diretta / riflessa grezza 0..255; W = fondo scala × (v/255)² |
| `A<0/1>` | 1 AUTO, 0 MANUALE |
| `B<0..6>` | filtro attivo |
| `N<testo>` | nominativo memorizzato nel firmware |
| `T1<0/1>` | OPERATE / STANDBY |
| `U<n>` | temperatura °C |

Fondo scala predefinito: diretta 1200 W, riflessa 103 W (taratura IC8TEM del 14/11/2026; lo sketch originale usava
300 W). ROS = (1+g)/(1−g), g = √(rifl/dir), solo sopra 5 W. Non ci sono letture di tensione o corrente: solo l'allarme
di corrente.

## Banda dalla radio

Frequenza → banda radioamatoriale (limiti larghi) → posizione con una tabella modificabile (predefinita: 60 m sul
filtro dei 40). Si commuta solo quando la radio cambia banda, dopo 400 ms di banda stabile e mai in trasmissione (ON AIR
o TX della radio). In AUTO si manda prima `A0` (al massimo ogni 3 s), dopo 1 s `B<n>`, ripetuto ogni 1,5 s fino alla
conferma `B<n>`, al massimo 3 volte.

## Errori della porta

Dopo un errore di scrittura o lettura la porta si chiude e si riapre (mai durante ON AIR): primo tentativo dopo 1,5 s,
poi ogni 5 s (senza limite, o `MaxReconnectAttempts`; l'originale si fermava a 12). I comandi nel frattempo si scartano.

## Registro d'uso

`ItalabUsageLog` scrive nella cartella scelta `eventi_AAAA-MM.csv`, `sessioni.csv`, `totali.txt` e
`sessione_in_corso.txt` (stesso formato di PC Controller 1K): collegamenti, comandi, bande, allarmi, trasmissioni con
durata, potenza massima e ROS, ore di utilizzo.
