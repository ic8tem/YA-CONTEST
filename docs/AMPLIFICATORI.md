# Amplificatori lineari: protocolli di controllo dal PC

Raccolta delle famiglie di amplificatori usate nei contest, con la fonte del protocollo e lo stato in YA-CONTEST.
Italab e ACOM hanno documenti propri: [ITALAB.md](ITALAB.md) e [ACOM.md](ACOM.md).

Legenda della colonna "In YA-CONTEST":
**sì** = classe in `src/YaContest.Radio/Amplifier/`, provata con simulatori costruiti sugli esempi dei documenti
ufficiali ma **mai su un amplificatore vero**; **no** = solo documentato, con il motivo.

## Tabella

| Famiglia | Fonte del protocollo | Collegamento | Si legge | Si comanda | In YA-CONTEST |
|---|---|---|---|---|---|
| **SPE Expert 1.3K-FA, 2K-FA** (e 1.5K-FA, 1.5K-Taurus, 1.0K-Taurus: stesso protocollo, identificativi `15K`, `15T`, `10T`; quelli Taurus vengono da [AmpSuite di M9XDT](https://github.com/Craig-M-M9XDT/M9XDT-SPE-Firmware-Editor), solo il dato) | SPE, *Application Programmer's Guide* Rev. 1.1 (15.10.2015), [copia pubblica](https://www.radioamatore.info/attachments/article/2134/Application-Programmers-Guide-1.3K-2K-1.1.pdf). SPE ne permette l'uso libero per scrivere programmi propri | USB (seriale virtuale) o RS-232 (2K-FA da matricola xxxx102), 8N1, fino a 115200 baud (si adatta alle velocità minori). USB e RS-232 non insieme. Pacchetti binari `55 55 55 CNT dati SOMMA` | modello, operate/standby, RX/TX, ingresso, banda (160…6 m, 4 m sull'1.3K), antenna TX/RX e stato ATU, livello L/M/H, potenza d'uscita, ROS prima dell'ATU e d'antenna, tensione e corrente PA, 3 temperature, avvisi e allarmi | tasti del pannello: operate, BAND±, POWER (L/M/H), antenna, ingresso, TUNE, L±/C±, spegnimento, retroilluminazione; accensione dal PC via USB (vedi sotto) | **sì** — `SpeExpertAmplifier.cs`, pannello in `SpePanel.cs` |
| SPE Expert 1K-FA (vecchio) | SPE, *Communication Protocol Specifications* Rev. 1.0, [copia su rigpix](https://rigpix.com/poweramps/spe_expert1kfa_progguide_v1.pdf) | RS-232 9600 8N1; DTR alto 200 ms = accensione | stato binario di 35 byte (flag, banda, frequenza, ROS, temperatura, potenze, V, I) | tasti + comandi CAT | no — modello fuori produzione, protocollo diverso; possibile in seguito |
| **Elecraft KPA500** | Elecraft, [*KPA500 Programmer's Reference* Rev. A2](https://ftp.elecraft.com/KPA/Manuals%20Downloads/KPA500%20Programmers%20Ref.pdf) e [*Owner's Manual* Rev. E1](https://ftp.elecraft.com/KPA/Manuals%20Downloads/E740150%20KPA500%20Owner's%20Manual%20Rev%20E1.pdf) (codici dei guasti) | porta RS232 "PC" (cavo KUSB), 38400 8N1 di serie (4800…38400). ASCII `^XX…;` | operate/standby, banda, potenza e ROS, temperatura, tensione e corrente, guasto, firmware, matricola | operate/standby, banda, azzeramento guasto, spegnimento (`^ON0;`), accensione dal bootloader (`P`) | **sì** — `ElecraftKpa500Amplifier.cs` |
| **Elecraft KPA1500** | Elecraft, [*KPA1500 Programming Reference*, firmware 03.02](https://ftp.elecraft.com/KPA1500/Manuals%20Downloads/archive/KPA1500ProgrammingReferenceV3.pdf) | USB "Host PC" 4800…230400 8N1, oppure **TCP porta 1500** (un client alla volta) e UDP 1500. ASCII `^XX…;` | operate/standby, banda, potenza diretta/riflessa/ingresso, ROS, temperatura, tensione e corrente, guasto (esadecimale), accordo in corso | operate/standby, banda, frequenza in kHz (`^FR`, memorie ATU), accordo, antenna, azzeramento guasto, accensione/spegnimento | **sì** — `ElecraftKpa1500Amplifier.cs` |
| **FlexRadio / 4O3A Power Genius XL** | FlexRadio, wiki [*PowerGenius Ethernet API*](https://github.com/flexradio/smartsdr-api-docs/wiki/PowerGenius-Ethernet-API) (incompleto); nomi dei campi e `operate=` da [node-red-contrib-power-genius](https://github.com/sm6srw/node-red-contrib-power-genius) 1.0.0 (MIT, osservati su firmware 3.9.9): presi solo i fatti, nessun codice | **TCP porta 9008** (scoperta UDP 9008). Righe `C<seq>\|comando` → `R<seq>\|hex\|testo`, stato spontaneo `S…` | stato (STANDBY/IDLE/TRANSMIT_A/B), banda A/B, potenza (dBm → W), perdita di ritorno (→ ROS), temperatura, Vdd, Id, rete, ventola, MeFFA e protezioni | operate/standby (`operate=1/0`), ventola, comandi qualsiasi. La banda arriva dalla radio | **sì** — `PowerGeniusAmplifier.cs` |
| Yaesu VL-1000 Quadra | nessun protocollo PC: legge la banda dalla radio (BAND DATA a 4 bit + cavo REMOTE con conteggio di frequenza), vedi [AB4OJ](https://www.qsl.net/a/ab4oj/quadra/interface_mp.html) | DIN 8 / DB15 verso la radio | — | — | no — non comandabile dal PC |
| Amplificatori che leggono il CAT "FTDX9000" | [CXAI-Studio/Ham_Yaesu_PA_Bridge](https://github.com/CXAI-Studio/Ham_Yaesu_PA_Bridge) (MIT): ponte fra due seriali che traduce il dialetto CAT FTDX9000 (frequenza a 8 cifre, risposta `IF` di 27 byte, di solito 4800 8N2) verso FTDX101MP/D, FT-710, FTDX10, FTX-1 (9 cifre, `IF` di 28/30 byte) | due porte RS-232 | — (l'amplificatore *interroga la radio*, non viceversa) | — | no — non è un protocollo di controllo dell'amplificatore ma un traduttore CAT radio→amplificatore; in YA-CONTEST servirebbe una funzione separata "uscita CAT per l'amplificatore" |
| Ameritron ALS-1306 / ALS-606 / AL-80 / AL-1500 | nessun protocollo PC pubblico; l'interfaccia ARI-500 legge il CAT della radio (9600 baud) per cambiare banda | cavo banda dalla radio | — | — | no — nessun protocollo documentato |
| OM Power OM2000A+, OM2500HF, OM4000 | manuale OM2000A+ (deposito FCC X8NOM2000A) cita un programma di controllo remoto via TCP/IP, ma il comando non è pubblicato | seriale/TCP proprietari | — | — | no — protocollo non pubblico |
| RF-KIT RF2K-S | manuale: controllo remoto via VNC (Raspberry Pi interno); la frequenza può arrivare con pacchetti UDP "radio info" OTRSP/N1MM | rete | — | — | no — nessuna API di controllo documentata |
| JUMA PA1000 | manuale v1.38: porta RS232/CI-V e programma Windows del costruttore | RS-232 | — | — | no — protocollo non pubblicato |
| Alpha 9500 / 4040, Palstar LA-1K, Tokyo Hy-Power, Emtron | nessun documento di protocollo trovato | — | — | — | no |
| Italab | vedi [ITALAB.md](ITALAB.md) | | | | (altro modulo) |
| ACOM | vedi [ACOM.md](ACOM.md) | | | | (altro modulo) |

## Forma comune delle classi

Le quattro classi (`SpeExpertAmplifier`, `ElecraftKpa500Amplifier`, `ElecraftKpa1500Amplifier`,
`PowerGeniusAmplifier`) hanno la stessa forma, così l'interfaccia le tratta allo stesso modo:

- costruttore `(SharedPort port, <Marca>Settings? settings = null, bool releasePortOnDispose = true)`;
  scorciatoie `OverSerial(nomePorta, SerialSettings?)` (non per il PGXL) e `OverTcp(host, porta)`;
- `Task OpenAsync(CancellationToken)` (finisce al primo stato letto o al primo errore, poi ritenta da solo),
  `void Close()`, `Dispose()`;
- `Current` = record di stato con gli stessi campi comuni: `Model`, `Operate`, `Transmitting`, `Band` (nome del log:
  "160", "20", "6"…), `ForwardW`, `ReflectedW`, `Swr`, `TemperatureC`, `VoltageV`, `CurrentA`, `FaultCode`,
  `Fault` (italiano, vuoto se nessuno), `Warning`, più i campi propri della marca;
- eventi `StatusChanged(stato)`, `Fault(testo)` (solo quando compare un guasto nuovo),
  `ConnectionChanged(DeviceStatus, motivo)`; tutti dal thread di lavoro;
- `Operate()`, `Standby()`, `SetBand("20" | "20m")`, `SetBandKhz(14025)`, `ResetFault()`;
  `CanSetBand` e `CanResetFault` dicono se sono possibili (altrimenti il Task fallisce con `NotSupportedException`);
- lettura periodica e ricollegamento automatico con la classe `DeviceWorker` del progetto: dopo
  `MaxMissedReplies` risposte mancate il collegamento passa a *errore*, la porta viene richiusa e riaperta dopo
  `ReconnectDelayMs`.

### Impostazioni

| Classe | Porta di serie | Impostazioni (record) |
|---|---|---|
| `SpeExpertAmplifier` | seriale 115200 8N1 (`DefaultSerial`) | `PollMs` 200, `ReplyTimeoutMs` 500, `MaxMissedReplies` 3, `ReconnectDelayMs` 3000, `TemperatureFahrenheit` |
| `ElecraftKpa500Amplifier` | seriale 38400 8N1 (menu RS232 P) | `PollMs` 250, `ReplyTimeoutMs` 500, `MaxMissedReplies` 3, `ReconnectDelayMs` 3000 |
| `ElecraftKpa1500Amplifier` | seriale 38400 8N1 (verificare SERIAL SPEED HOST) o TCP 1500 | come KPA500 + `PollExtended` (potenza d'ingresso e accordo) |
| `PowerGeniusAmplifier` | TCP 9008 | `PollMs` 500, `ReplyTimeoutMs` 1000, `MaxMissedReplies` 3, `ReconnectDelayMs` 5000, `LineTerminator` "\n", `BannerTimeoutMs` 1500 |

## Pannello e accensione dell'SPE Expert

- OPER, TUNE, antenna, ingresso, potenza e spegnimento partono solo in ricezione, TUNE solo in STBY; STBY e luce sempre.
- Ogni tasto si preme una volta e si aspetta di vederne l'effetto nello stato. Se non si vede il comando fallisce e **non si
  ripete**: i tasti commutano, e uno di troppo farebbe il contrario.
- 1.0K-Taurus (`10T`): solo OPER/STBY e luce, oltre agli strumenti. M9XDT tiene spenti gli altri comandi perché non confermati.
- **Accensione** (`PowerOnAsync`): non è nel documento SPE. I fatti vengono da
  [ExpertRF di M9XDT, `docs/REMOTE_POWER.md`](https://github.com/Craig-M-M9XDT/ExpertRF) (solo i fatti, nessun codice): provata da
  lui su un 2K-FA via USB, riferita da altri per 1.3K-FA e 1.5K-FA. DTR su e giù, RTS su per 1 secondo, poi RTS giù con DTR su e porta
  richiusa. I 100 ms dei tratti brevi sono una scelta nostra. Non per rete, non con la RS-232, non per 1K-FA e 1.0K-Taurus.
  **Mai provata da noi su un amplificatore vero.**

## Cose da verificare su un apparecchio vero

- **SPE**: l'identificativo "15K" dell'1.5K-FA è dedotto (il documento cita solo 20K e 13K); la banda e il livello si
  cambiano premendo BAND± / POWER finché lo stato non li mostra: con il CAT della radio collegato l'amplificatore
  potrebbe tornare subito alla banda della radio. Non c'è un comando di azzeramento degli allarmi.
- **KPA500 / KPA1500**: `Transmitting` è dedotto dalla potenza d'uscita (nessun comando dice "in trasmissione");
  la velocità di serie del KPA1500 non è scritta nel documento.
- **PGXL**: il terminatore dei comandi (documento: CR; provato da altri: LF); i valori di `meffa` diversi da
  OFF/ACTIVE e lo stato `FAULT` sono dedotti; l'autenticazione da Internet (`AUTH`) non è gestita.
