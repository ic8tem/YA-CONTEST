# yartty — motore RTTY di YA-CONTEST (basato su IonoTTY di OK2ZAW)

`yartty` è **una sola libreria nativa** (`yartty.dll` / `libyartty.so` /
`libyartty.dylib`) che contiene:

- il core di **IonoTTY** di OK2ZAW: front end audio, decoder **A** (slicer ML con
  sincronismo di trama soft: rumore, QRM, QSB lento) e **B** (ATC + timing bayesiano:
  flutter, multipath), trasmissione (testo → Baudot/ITA2 con LTRS/FIGS, modulatore AFSK);
- il decoder **C**: la rete neurale **DeepRTTY** di e04 come la esegue in C IonoSpotter
  (solo 45,45 Bd / 170 Hz; testo in ritardo di ~1 s, ~4 s in modalità "low CPU");
- **miniaudio** per acquisizione e riproduzione dalla scheda audio (WASAPI/DirectSound/WinMM,
  PulseAudio/ALSA/JACK, Core Audio);
- una piccola API C stabile (`yartty.h`), usata da .NET via P/Invoke
  (`src/YaContest.Rtty`, classe `RttyEngine`).

## Struttura

| percorso | contenuto |
|---|---|
| `yartty.h`, `yartty.c` | API C (documentata nell'header) |
| `vendor/` | sorgenti copiati da IonoTTY, con le loro licenze (`vendor/MODIFICHE.md`, `vendor/SOURCE`) |
| `CMakeLists.txt` | compila la libreria condivisa `yartty` + `test_yartty` |
| `cmake/mingw-*.cmake` | toolchain per la cross-compilazione Windows da Linux |
| `compat/glibc_compat.h` | lega simboli glibc vecchi: la `.so` gira anche su distribuzioni vecchie (glibc ≥ 2.17) |
| `build.sh` | compila tutto in `out/<rid>/` |
| `test_yartty.c` | test C: loopback TX→RX, decodifica dei WAV di prova con punteggio CER |
| `dotnet-check/` | piccolo programma console che carica la libreria attraverso `YaContest.Rtty` |

## Compilazione

Requisiti: CMake ≥ 3.16, GCC o Clang (MSVC non è supportato: i pesi della rete
sono incorporati con `.incbin`).

### Linux (e cross-compilazione Windows)

```sh
cd native/ionotty
./build.sh            # linux-x64 + win-x64 + win-x86
./build.sh linux      # solo uno: linux | win64 | win32
./build.sh all --test # e poi il test di loopback
```

Risultato:

```
out/linux-x64/libyartty.so   (+ test_yartty)
out/win-x64/yartty.dll       (+ test_yartty.exe)
out/win-x86/yartty.dll       (+ test_yartty.exe)
```

Per Windows servono `x86_64-w64-mingw32-gcc` e `i686-w64-mingw32-gcc` (pacchetto
`mingw-w64`, modello di thread *win32*). Le DLL sono collegate staticamente
(libgcc compresa): dipendono solo da `KERNEL32.dll` e `msvcrt.dll`. Sono compilate con
`_WIN32_WINNT=0x0601` (Windows 7); tutte le funzioni importate esistono su Windows 7.

### macOS (non compilato qui: da fare in CI)

```sh
cd native/ionotty
./build.sh mac
# equivale a:
cmake -S . -B build/osx -DCMAKE_BUILD_TYPE=Release \
      -DCMAKE_OSX_ARCHITECTURES="arm64;x86_64" -DCMAKE_OSX_DEPLOYMENT_TARGET=11.0
cmake --build build/osx
```

Produce una `libyartty.dylib` universale (arm64 + x86_64; i kernel AVX2 solo nella
parte x86_64, come in IonoTTY) e la copia in `out/osx-arm64/` e `out/osx-x64/`.
Collega i framework CoreFoundation, CoreAudio, AudioToolbox, AudioUnit.
**Non verificato**: questa macchina è Linux; lo stesso schema CMake di IonoTTY è
compilato su macOS dalla sua GitHub Action (`macos-15-intel`, universale).
Per l'uso con un'app non firmata può servire `codesign --force -s - libyartty.dylib`.

### CPU senza AVX2

Il decoder C ha tre encoder (generico, SSE2, AVX2+FMA), tutti compilati nella stessa
libreria; quello giusto è scelto **all'avvio** (`__builtin_cpu_supports`), come in IonoTTY.
`yartty_deep_info()` dice quale è in uso; la variabile d'ambiente
`SKIM_DRTTY_ISA=generic|sse|avx2` lo forza (per prove). I tre danno **lo stesso testo**
(verificato: compilati con `-ffp-contract=off`). Velocità misurata su un file di 46 s
(decodifica A+B+C, C con finestre di 6 s ogni 0,25 s): AVX2 6,5 s, SSE 11,4 s, generico 14,8 s.

Windows: GCC non garantisce lo stack allineato a 32 byte per AVX (bug GCC 54412); le DLL
sono assemblate con `-Wa,-muse-unaligned-vector-move` (nessuna `vmovaps` rimasta).
La DLL x86 usa `-mstackrealign -msse2 -mfpmath=sse`: **richiede una CPU con SSE2**
(Pentium 4 / Athlon 64 o successive).

## Uso da .NET

`src/YaContest.Rtty/YaContest.Rtty.csproj` copia in uscita le librerie presenti in
`out/<rid>/` come `runtimes/<rid>/native/…`; il resolver in `NativeMethods.cs` carica
quella del processo corrente (win-x86/win-x64/linux-x64/osx-*). Con
`dotnet publish -r win-x86 -p:YarttyRid=win-x86` viene copiata solo quella, accanto all'exe.
`YARTTY_LIB_DIR` può indicare un'altra cartella.

```csharp
using YaContest.Rtty;
using var rx = new RttyEngine(sampleRate: 12000, markHz: 2125, spaceHz: 2295, baud: 45.45,
                              RttyDecoders.All, RttyFlags.Afc | RttyFlags.UnshiftOnSpace);
rx.StartCapture(deviceIndex: -1);                 // scheda audio predefinita
rx.CharReceived += c => Console.Write(c.Ch);      // c.Decoder, c.Confidence
// timer UI, 10 volte al secondo:
rx.Poll();
var st = rx.Status;                               // SNR, AFC, lock, stato di C

float[] afsk = RttyEngine.TxAfsk("CQ TEST IK2ABC\r\n", 48000);   // AFSK
RttyEngine.Play(afsk, 48000);
byte[] codes = RttyEngine.BaudotCodes("599 001", TxUsos.On);    // per FSK
```

## Verifiche fatte (Linux x86-64, 2026-12-19)

- `test_yartty loop`: Baudot di `"RY 599 ABC"` = `1F 0A 15 04 1B 10 18 18 04 03 19 0E`
  (USOS) e AFSK → decoder A/B a 11025 e 48000 Hz: testo identico (i primi caratteri
  servono ad agganciare).
- `test_yartty dir <cartella WAV-test di IonoTTY>`: CER medio (tutti i caratteri, spazi
  compressi, come `tools/score.py` di IonoTTY):

  | serie | A | B | C |
  |---|---|---|---|
  | set1 (22 file, +30…−6 dB, fading, QRM, 50/75 Bd, 850 Hz) | 11,5 % | 16,5 % | 0,7 % (19 file a 45,45/170) |
  | set2 (27 file difficili, −6…−10 dB) | 46,6 % | 45,9 % | 14,3 % |
  | wae-qtc (16 file WAE con QTC) | 6,8 % | 8,6 % | 0,3 % |

  Il decoder A dà esattamente lo stesso CER del `decode_wav` di IonoTTY; il 14,3 % di C
  su set2 è quello indicato da IonoTTY 1.0.1. Gran parte del CER di A/B sui file puliti
  sono caratteri spuri tra un over e l'altro.
- Decoder C in modalità reale (thread di lavoro, ingresso a 4× il tempo reale): stesso testo
  della modalità sincrona.
- `dotnet-check` (net8.0): carica `libyartty.so` tramite il wrapper, loopback, decodifica di
  un WAV con i tre decoder (stessi risultati del test C), spettro, elenco dispositivi.
- Le DLL Windows sono state **solo compilate e ispezionate** (import, export, istruzioni):
  non è stato possibile eseguirle qui (wine non funziona in questo contenitore).

## Licenze e crediti

`yartty` è distribuito sotto **GPL-3.0-or-later** (come IonoTTY e IonoSpotter).

- **IonoTTY** di **OK2ZAW** — <https://github.com/ok2zaw/IonoTTY>, GPL-3.0-or-later
  (`vendor/LICENSE`). Commit usato: `vendor/SOURCE`.
- **IonoSpotter** di **Dan OK1HRA** — <https://github.com/ok1hra/ionospotter>, GPL-3.0-or-later.
  Dal README di IonoTTY: *"The decoders come from the **IonoSpotter** project by Dan OK1HRA
  ([ok1hra/ionospotter](https://github.com/ok1hra/ionospotter), GPL-3.0). The classic decoder
  (`src/engine/decode_rtty.c`) keeps its algorithm and constants; changes are removal of the
  GLib and FFTW dependencies, adjustable speed, shift and capture width, and passing CR/LF to
  the logger."*
- **DeepRTTY** di **e04** — <https://github.com/e04/DeepRTTY>. Dal README di IonoTTY:
  *"C: DeepRTTY, a neural network by e04 as run in C by IonoSpotter."* e *"The DeepRTTY code in
  `third_party/drtty` is from IonoSpotter (GPL-3.0-or-later). The network weights
  (`deeprtty.bin`) are by e04 under the MIT licence, see `third_party/drtty/deeprtty.NOTICE`"*.
  Avviso dei pesi (copiato da `vendor/third_party/drtty/deeprtty.NOTICE`): *"The weights in
  deeprtty.bin are e04's: model.onnx from e04/DeepRTTY (https://github.com/e04/DeepRTTY),
  commit 8374bf8c41babdbbcedcc92196036fc2f51f3317 … MIT License, Copyright (c) 2026 e04"*
  — il testo completo della licenza MIT è in quel file e va distribuito con la libreria.
- `phase2x2.h` (`vendor/third_party/ionospotter/SOURCE`): *"Copyright (C) 2026 Dan Pech OK1HRA,
  GPL-3.0-or-later"*.
- **miniaudio** di **David Reid** — <https://github.com/mackron/miniaudio>, v0.11.26:
  *"Choice of public domain or MIT-0"* (testo delle licenze in fondo a
  `vendor/third_party/miniaudio.h`).

Distribuendo l'applicazione includere: `vendor/LICENSE` (GPL-3.0),
`vendor/third_party/drtty/deeprtty.NOTICE` (MIT dei pesi) e questo elenco di crediti.
