# Amplificatori ACOM in YA-CONTEST

YA-CONTEST controlla gli amplificatori ACOM dalla porta RS-232 (anche con un adattatore USB-seriale):

| Famiglia | Modelli | Porta | Stato del supporto |
|---|---|---|---|
| Stato solido | 500S, 600S (anche con nuovi LPF), 700S, 1200S, 1400S, 2020S | 9600 baud 8N1 | completo, provato solo con il simulatore |
| Valvole, rete del telecomando | 2000A | 1200 baud 8N1 | telemetria, OPERATE/STANDBY, accensione/spegnimento, guasti; provato solo con il simulatore |
| Altri a valvole | 1000, 1010, 1011, 1500… | — | non supportati: nessuno dei protocolli trovati li copre |

Il codice sta in `src/YaContest.Radio/Amplifier/Acom*.cs`, le prove in `tests/YaContest.Tests/AcomTests.cs`.

## Impostazioni

- **Porta**: COMx, /dev/ttyUSBx, /dev/cu.usbserial-x.
- **Famiglia**: stato solido oppure 2000A. Il modello esatto degli S lo dice l'amplificatore stesso (messaggio 0x11).
- **Velocità**: lasciare quella del protocollo (9600 per gli S, 1200 per il 2000A).
- **Accensione da computer**: linee DTR, RTS, entrambe o nessuna; durata dell'impulso (di serie 1000 ms per gli S,
  3000 ms per il 2000A); opzione "linee sempre alte" per i cavi che tengono acceso l'amplificatore finché la porta è
  aperta.
- **Segui la banda della radio** (solo S): quando la radio cambia banda YA-CONTEST manda il comando di banda
  all'amplificatore, mai durante la trasmissione. In alternativa (sperimentale) la frequenza può essere passata con il
  messaggio CAT 0xB0.
- **Misure del 2000A**: coppie di grandezze lette a rotazione (di serie `it,pl,xy` = diretta/riflessa, corrente
  anodica/alta tensione, temperature delle due valvole).

## Protocollo degli amplificatori a stato solido

Fonte principale: documento ufficiale ACOM *RS-232 Serial Communication Protocol Description for ACOM solid-state
amplifiers*, seconda edizione R01, gennaio 2026 (copia in `doc/` di danohman/acom-controller; il documento è
© ACOM Ltd. e non viene ridistribuito con YA-CONTEST: ne sono usati solo i fatti di protocollo).

- 9600 baud, 8N1, nessun controllo di flusso; 20 ms di pausa fra un messaggio e l'altro.
- Trama: `0x55 | indirizzo | lunghezza | dati… | somma`. La lunghezza conta tutti i byte (inizio e somma compresi).
  Somma = 256 − (somma dei byte precedenti & 0xFF), quindi la somma di tutta la trama vale 0 modulo 256.
  Esempi del documento: `55 01 04 A6`, `55 91 04 16` (telemetria spenta), `55 92 04 15` (telemetria accesa).
- Ogni messaggio dell'amplificatore va confermato con `55 86 05 <indirizzo> <somma>`; senza conferma viene ripetuto
  fino a 5 volte. YA-CONTEST conferma tutto, compresa la telemetria ciclica.
- Telemetria 0x2F (72 byte, numeri a 16 bit little-endian; offset = byte della trama):

  | Byte | Contenuto |
  |---|---|
  | 3 | stato: nibble alto 1 reset, 2 avvio, 3 debug, 4 servizio, 5 STANDBY, 6 OPERATE/RX, 7 OPERATE/TX, 8 accordo ATU (0x80…0x89 fasi ed esito), 9 menu, A spegnimento (0xA2 raffreddamento) |
  | 4–7 | segnali 1 e 2 (bit 4 dei segnali 2 = OPR/TX consentito) |
  | 12–15 | orologio di sistema in secondi (parola alta, parola bassa) |
  | 16–19 | temperatura PAM1, PAM2 [K] |
  | 20–21 | potenza d'ingresso [W×10] |
  | 22–23 / 24–25 | diretta / riflessa [W] |
  | 26–27 | ROS [×100] |
  | 28–31 | dissipazione PAM1, PAM2 [W×10] |
  | 36–37 | +5 V [mV]; 38–39 +26 V [V×10] |
  | 40–41 | alta tensione HV1 [V×10] |
  | 44–45 | corrente di drain ID1 [mA; mA/10 sul 2020S] |
  | 48–49 | frequenza [kHz]; sopra 54005 aggiungere 10000 (4 m del 500S) |
  | 50–65 | polarizzazioni [mV] |
  | 66 | codice dell'allarme sul display (0 = nessuno); 67–68 parametro |
  | 69 | ventola 0…4 (nibble alto), canale LPF (nibble basso) |
  | 70 | segnali di sistema |

- Messaggi a richiesta (`55 81 08 01 00 <indirizzo> 00 <somma>`): 0x11 modello (1 600S, 2 1200S, 3 700S,
  4 600S nuovi LPF, 5 2020S, 6 500S, 7 1400S), firmware, numero di serie, numero di guasti gravi registrati;
  0x27 antenna e banda (arriva anche da solo a ogni cambio di banda); 0x21 errori attivi (11 parole a bit,
  codice = parola×16 + bit).
- Comandi `55 81 08 <cmd> <par alto> <par basso> 00 <somma>`:
  - `02 00 05` STANDBY, `02 00 06` OPERATE, `02 00 0A` spegnimento, `02 00 40`/`02 00 80` vieta/consente OPR/TX;
  - `08 00 00` azzera i guasti lievi;
  - `09 <banda> 8F` banda esatta (1 160 m … 10 10 m, 11 6 m, 12 4 m solo 500S), `09 00 80`/`09 00 40`
    banda successiva/precedente, `09 <ant> 3F` antenna;
  - `0E 00 01` accordo completo dell'ATU.
- Accensione: nessun comando; si alza DTR e/o RTS. Con l'impostazione di fabbrica "ON_BTN pulses" un impulso lungo
  accende e uno corto spegne (impostazione utente invertibile sull'amplificatore).
- Gravità degli allarmi (dal documento): AVVISO, GUASTO LIEVE (va in STANDBY, si azzera da computer), GUASTO GRAVE
  (spegnimento/registrazione), messaggi ATU. I testi italiani sono in `AcomErrors.cs`.
- Differenze fra modelli: 500S ha i 4 m; il 2020S manda la corrente in decine di mA; la seconda PAM (PAM2, HV2, ID2)
  è "non usata" sui modelli attuali; il 1400S è stato aggiunto nella revisione 1.9.

## Protocollo dell'ACOM 2000A

Fonte: *ACOM2000A Local Network Control — Serial Communication Protocol, Command Reference, and Memory Allocation
Specification* (PDF distribuito in jmeloranta/acom2000). Fatti confermati da jmeloranta/acom2000 e dh1tw/acom2000.

- 1200 baud, 8N1. Trama testuale `[destinatario][mittente][comando][dati…][NUL]` (CR se i messaggi automatici
  sono disattivati). Indirizzi: amplificatore `A` (0x41), PC `q` (0x71), 0xFF a tutti. Nessuna somma di controllo.
- Numeri a nibble ASCII: 0…F = `0`…`?` (esempio del documento: 31923 = 0x7CB3 = `7<;3`).
- Comandi usati: `O` OPERATE, `S` STANDBY, `0` spegnimento, `L` (a 0xFF) chi c'è in rete, `W7` segmento/banda
  corrente (risposta `W1 xx a u b`, banda 1…9 = 160…10 m senza 60 m), `Muv` sessione di misura, `MM` fine misura.
- Misure: `i` diretta = xx²/16 W, `t` riflessa = xx²/100 W, `f` pilotaggio = xx²/512 W, `p` corrente anodica = xx×10
  mA, `l` alta tensione = xx×16 V, `x`/`y` temperature = (xx−136)×2 °C, `z` ROS = (2,5·xx+yy)/(2,5·xx−yy),
  `h` frequenza = (xxyy)×2 kHz, ecc. (tabella completa in `Acom2000AProtocol.cs`).
- Messaggi automatici: `O`/`S` cambio di stato, `1`…`4` accensione/alta tensione/raffreddamento/spento,
  `Exx yy` guasto (i testi dei codici sono nel manuale d'uso, non nel protocollo), `V0…4` avvisi, `I` temperatura
  (barre ×10 °C), `U` spie del telecomando, byte singoli 0x80…0x90 e 0xA0…0xA8 barre di diretta/riflessa.
- Se il telecomando è in modo MEASURE (messaggio `MM`) il PC non deve misurare: YA-CONTEST aspetta.
- Accensione: DTR+RTS alti per circa 3 s. Il cambio di banda lo fa l'amplificatore da solo seguendo il pilotaggio.
- Riscaldamento (manuale d'uso ufficiale *ACOM 2000A User's Manual*, luglio 2020, par. 4.1, scaricato da acom-bg.com):
  2,5 minuti dopo l'accensione, più brevi se si riaccende entro un minuto. YA-CONTEST mostra il conto alla rovescia
  (dal messaggio `1` o dall'impulso DTR/RTS) e blocca OPER finché l'alta tensione non è confermata: messaggio `2`
  dopo `1`, messaggio `O`, o misura `l` ≥ 1000 V. Dopo il comando `0` i messaggi sono `2` (HV OFF), `3`
  (raffreddamento) e `4` (spento).
- Codici `Exx`: il manuale d'uso (tabella 8-1) elenca i messaggi del display in ordine alfabetico **senza** i numeri,
  quindi la corrispondenza codice → testo non è pubblica; YA-CONTEST rimanda al display e traduce la tabella nel
  manuale utente.
- Nessuna risposta per 5 s: avviso «Amplificatore non risponde: è acceso?» con il pulsante Accendi (impulso DTR/RTS:
  il protocollo non ha un comando di accensione).

## Fonti e licenze

| Repository | Licenza | Cosa è stato preso |
|---|---|---|
| [danohman/acom-controller](https://github.com/danohman/acom-controller) (Rust, v1.0.9-beta, commit ad1e38e) | GPL-3.0-or-later | codice portato in C#: decodificatore di flusso, costruttori dei comandi, decodifica del 0x2F, catalogo degli allarmi, ciclo di conferme/ripetizione delle richieste/impulso di accensione; copia del documento ufficiale ACOM |
| [jmeloranta/acom2000](https://github.com/jmeloranta/acom2000) (C, GTK) | nessuna licenza | solo fatti: PDF del protocollo 2000A, formule delle misure, interpretazione dei messaggi |
| [dh1tw/acom2000](https://github.com/dh1tw/acom2000) (Go) | nessuna licenza | solo fatti: accensione DTR+RTS 3 s, spegnimento con `0`, indirizzi |
| [GordonAnderson/ACOM.py](https://github.com/GordonAnderson/ACOM.py) (Python, 600S/700S/1200S) | nessuna licenza | solo conferme: DTR/RTS usati per accendere/spegnere |
| [sblanchard/ACOM1400SMonitor](https://github.com/sblanchard/ACOM1400SMonitor) (C#, Avalonia) | nessuna licenza | niente (consultato soltanto) |

Nessun programma dei repository è stato compilato o eseguito.
