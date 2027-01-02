# YA-CONTEST

Logger per contest HF e VHF, multipiattaforma (Windows 7–11, Linux, macOS), software libero (GPL-3.0-or-later).
Una sola finestra che si adatta allo schermo: compatta fino a 1200 px (1024×768), media fino a 1700 px (1366×768),
larga oltre (1920×1080, con bandmap fissa).

> Le regole dei contest segnate «da verificare» in [docs/CONTEST.md](docs/CONTEST.md)
> vanno confrontate con il regolamento ufficiale prima della gara.

## Cosa fa

- **Contest**: oltre 400 definizioni pronte (CQ WW, WPX, ARRL DX, IARU HF, ARI DX, IOTA, WAE con QTC, contest RTTY,
  VHF IARU e ARI, IAC…), elenco con i codici Cabrillo in [docs/CONTEST.md](docs/CONTEST.md).
  Le definizioni sono file JSON in `data/contests/`; si importano anche i file UDC di N1MM.
- **Punteggio in tempo reale**: doppi, moltiplicatori, stato di ogni banda per il nominativo scritto,
  distanze e azimut (metodo IARU e metodo ARI/QARTest), rate, ODX.
- **Inserimento**: Invio ESM come N1MM oppure stile CT/QARTest, check partial (Master.dta, MASTER.SCP),
  N+1 ordinato per errore tipico del modo, call history, locatori (CALL3, file VHF).
- **Skimmer e panadapter**: CW e RTTY di tutta la banda ricevuta nella band map, da SDRplay, IC-7610 (USB 3), TCI
  o DLL ExtIO; ogni skimmer ha il suo interruttore.
  Il panadapter si apre dal menu quando serve, anche dallo scopio di Icom, Kenwood e Yaesu o con un SDR sulla presa IF.
- **Lingue**: finestre e manuale in 38 lingue.
- **Radio**: CAT con Hamlib. YA-CONTEST apre la porta COM e Hamlib passa da un ponte interno, così CAT, PTT,
  CW e FSK possono usare la stessa porta (IC-7300). In alternativa rigctld.
- **CW**: WinKeyer, DTR/RTS, tono audio o CAT. **RTTY**: ricezione con il motore IonoTTY (tre decodificatori,
  DeepRTTY), trasmissione AFSK o FSK (DTR/RTS o UART); testo cliccabile. **SSB**: messaggi WAV con etichette,
  nominativo composto con la propria voce.
- **Rete**: cluster telnet / RBN, UDP compatibile N1MM, WSJT-X / JTDX / MSHV / NBMODES (porta 2237),
  invio del punteggio online (contestonlinescore e altri).
- **Rotori**: Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP PstRotator / YA-ROT / N1MM.
- **Esportazioni**: Cabrillo 3, ADIF, EDI (REG1TEST, un file per banda), CSV, riepilogo. Importazione Cabrillo e ADIF.
- **Sicurezza del log**: ogni QSO è scritto subito su disco (file `.yalog` in sola aggiunta), annulla, copia
  di sicurezza in una cartella (anche cloud).

## Scaricare e provare

Dalla pagina *Releases* (o dagli artefatti delle Actions): scegliere il pacchetto, decomprimere e avviare.
Non serve installare .NET. Istruzioni rapide in [docs/LEGGIMI-PRIMA.txt](docs/LEGGIMI-PRIMA.txt).

Nella pagina di ogni versione c'è la tabella con i collegamenti diretti. In breve (DeepCW manca in Windows 7/8, ARM a 32 bit e Alpine):

| Sistema | Installatore | Senza installare |
|---|---|---|
| Windows 10/11 (64 bit, 32 bit, ARM64) | `-win-x64-setup.exe`, `-win-x86-setup.exe`, `-win-arm64-setup.exe` | `.zip` con lo stesso nome |
| Windows 7 SP1, 8, 8.1 (64 e 32 bit) | `-win7-x64-setup.exe`, `-win7-x86-setup.exe` | `.zip` con lo stesso nome |
| macOS (Apple Silicon e Intel) | `-mac-apple-silicon.dmg`, `-mac-intel.dmg` | `-mac-…-app.zip` |
| Debian, Ubuntu, Mint, Raspberry Pi OS | `_amd64.deb`, `_arm64.deb`, `_armhf.deb` | `-linux-x64`, `-linux-arm64`, `-linux-armv7l` `.tar.gz` |
| Fedora, openSUSE | `.x86_64.rpm`, `.aarch64.rpm`, `.armv7hl.rpm` | come sopra |
| Arch, Manjaro; Slackware (x86_64 e ARM64) | `.pkg.tar.zst`; `.txz` | come sopra |
| Qualsiasi Linux con glibc (x86_64 e ARM64) | | `.AppImage` |
| Alpine e altri Linux con musl | | `-alpine-x64.tar.gz`, `-alpine-arm64.tar.gz` |

**Windows 7, 8 e 8.1** ricevono le stesse novità degli altri sistemi fino a dicembre 2027; da gennaio 2028 solo le correzioni dei guasti gravi.

In Windows Hamlib è inclusa; su Linux si prende dal sistema (`libhamlib4` o `hamlib`), su macOS da Homebrew. L'app per macOS non ha la firma di Apple.
`YA-CONTEST --prova-pacchetto` controlla che le librerie del pacchetto si carichino.

## Compilare

Serve .NET SDK 8 (e 6 per il pacchetto Windows 7).

```bash
dotnet build
dotnet test tests/YaContest.Tests
dotnet run --project src/YaContest.App
```

Libreria RTTY nativa (CMake, MinGW per Windows): `native/ionotty/build.sh all`. Altri sistemi (ARM, Alpine, Windows ARM64), con Docker: `tools/nativi-altri.sh`. Pacchetti: `tools/publish.sh all`,
poi `packaging/linux/make-*.sh` e `packaging/macos/make-app.sh`.

## Crediti

- RTTY: [IonoTTY](https://github.com/ok2zaw/IonoTTY) di OK2ZAW (GPL-3); DeepRTTY di e04 (MIT); audio miniaudio.
- CW: idee e decodificatore da [CWKey](https://github.com/IZ0JNY/CWKey) di IZ0JNY (GPL-3); DeepCW di e04 ([deepcw-engine](https://github.com/e04/deepcw-engine), MIT, modello in `models/`, porting in C# di IZ0JNY) con [ONNX Runtime](https://onnxruntime.ai) (MIT, Microsoft), non nella versione per Windows 7.
- CAT e rotori: [Hamlib](https://hamlib.github.io/) (LGPL); protocolli dei rotori da YA-ROT di IC8TEM.
- Icom in rete (protocollo UDP di RS-BA1): porting in C# da [wfview](https://gitlab.com/eliggett/wfview) (GPL-3), a sua volta basato su kappanhang (HA2NON, ES1AKOS, W6EL).
- Stazione remota con IP-TRX-CTRL: protocollo, cifratura (AES-256-GCM, ECDH P-256), abbinamento, Opus e scopio Icom da IP-TRX-CTRL di IC8TEM (AGPL-3.0), riusati dall'autore in YA-CONTEST sotto GPL-3.0; Opus in C# con [Concentus](https://github.com/lostromb/concentus) (BSD-3-Clause, Logan Stromberg, da libopus di Xiph.Org e altri).
- Scopio Kenwood e Yaesu: manuali dei comandi Kenwood; formati (solo i dati) da [wfview](https://gitlab.com/eliggett/wfview) e [n1mm-scope-bridge](https://github.com/Reid-n0rc/n1mm-scope-bridge) (GPL-3), [Yaesu_ACC_Spectrum](https://github.com/mm5agm/Yaesu_ACC_Spectrum) di MM5AGM (GPL-3), open890 e ts890-n1mm-spectrum di G4IVV (MIT).
- Paesi: cty.dat di AD1C (country-files.com). Confini delle zone CQ e ITU: HB9HIL/hamradio-zones-geojson (MIT).
- Nominativi e locatori VHF: `data/db/vhf.csv` e `data/db/MasterVHF.dta` provengono dal database dei contest europei VHF della IARU Regione 1.
- Interfaccia: Avalonia (MIT); caratteri Inter e Roboto Mono (SIL Open Font License).
- Ispirazione: QARTest (IK3QAR), N1MM Logger+, CT (K1EA).

## Licenza

GPL-3.0-or-later: vedi [LICENSE](LICENSE). Le licenze delle parti di altri sono in [packaging/licenze](packaging/licenze), e nella cartella `licenze` del programma.
