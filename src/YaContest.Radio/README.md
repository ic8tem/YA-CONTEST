# YaContest.Radio

Controllo di radio, manipolazione e rotori per YA-CONTEST (GPL-3.0-or-later).

## Una porta, tanti usi
Su ogni sistema una porta seriale si apre una volta sola. L'IC-7300 via USB ha **una sola COM** per tutto:
CI-V sui dati, PTT/CW/RTTY su DTR/RTS. Per questo YA-CONTEST apre ogni porta una volta
(`SerialPortManager` → `SharedPort`) e la condivide:

- CAT con Hamlib: `HamlibRig` con `SharedPort` avvia un `HamlibBridge` (ponte locale) e dà a Hamlib il percorso
  `127.0.0.1:<porta>`. Il ponte ascolta in **TCP e UDP sulla stessa porta**: Hamlib 4.5.x apre UDP per le radio
  Icom e legge un byte per datagramma (verificato con rigctl 4.5.5 e strace), quindi verso Hamlib si manda un
  datagramma per ogni byte. Le altre marche e i rotori usano TCP.
- In Hamlib il PTT è `RIG` o `NONE`, mai DTR/RTS: le linee restano a YA-CONTEST.
- PTT (`PttController`), CW (`SerialLineCwKeyer`) e FSK (`FskKeyer`) usano DTR/RTS della stessa `SharedPort`.
  `SharedPort.ClaimLine` segnala due usi sulla stessa linea (es. CW e FSK entrambi su DTR).

## Contenuto
| Cartella | Tipi |
|---|---|
| Ports | `IPortTransport` (seriale, TCP, memoria), `SharedPort`, `SerialPortManager` |
| Hamlib | `HamlibNative` (rig_* e rot_* via NativeLibrary), `HamlibBridge` |
| Rig | `IRig`, `RigBase`, `HamlibRig`, `RigctldRig`, `NoRig`, `RigModes` |
| Keying | `ICwKeyer`, `SerialLineCwKeyer`, `WinkeyerKeyer`, `RigCwKeyer`, `CwTiming`/`Morse`, `Baudot`, `FskKeyer`, `PttController` |
| Rotators | `IRotator`, `HamlibRotator`, `RotctldRotator`, GS-232A/B, SPID, EasyComm, Prosistel, DCU-1, `UdpRotator` (YA-ROT/PstRotator 12000, N1MM 12040), `RotatorManager` |

## Librerie Hamlib cercate
Windows `libhamlib-4.dll` (stessa architettura del programma, con le DLL che l'accompagnano), Linux `libhamlib.so.4`
(Ubuntu 24.04: pacchetto `libhamlib4t64`), macOS `libhamlib.4.dylib` (Homebrew). Cartelle: quella scelta, quella del
programma, `hamlib/` accanto al programma, `C:\Program Files\hamlib-*\bin`, `/opt/homebrew/lib`, `/usr/local/lib`.

## FSK via UART
Molti adattatori USB non scendono a 45 baud (FTDI sì, CH340/PL2303 spesso no) e su Linux/macOS termios non ha
1,5 bit di stop: `FskKeyer` ripiega su 2 bit di stop. Con l'IC-7300 si usa l'FSK su DTR della porta condivisa.

## Crediti
Protocolli dei rotori, caricamento di Hamlib ed elenco delle porte adattati da YA-ROT di IC8TEM (GPL-3).
Hamlib: LGPL-2.1, caricata dinamicamente.
