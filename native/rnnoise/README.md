# yadenoise — riduzione del rumore in SSB con RNNoise

Libreria nativa di YA-CONTEST per ascoltare la fonia ripulita sulle cuffie del PC:
audio RX della radio (scheda audio o audio di rete) → 48 kHz → RNNoise (trame da 10 ms) →
miscela con l'originale → uscita audio del PC. API in `yadenoise.h`, wrapper C# in
`src/YaContest.Radio/Audio/Denoiser.cs`.

- RNNoise 0.1.1 (Xiph.Org / Mozilla / J.-M. Valin), **BSD-3-Clause**, in `vendor/` senza modifiche
  (`vendor/SOURCE`, `vendor/COPYING`; i pacchetti portano `RNNOISE-BSD.txt`). Pesi della rete
  (2018) in `vendor/src/rnn_data.c`, stessa licenza: **niente da scaricare** in compilazione.
- miniaudio: quello di `native/ionotty/vendor/third_party/miniaudio.h` (pubblico dominio / MIT-0).
- Compilazione: `./build.sh [linux|win64|win32|mac|all] [--test]` (stessi toolchain MinGW e
  macOS universale di `native/ionotty`), anche nella CI (`.github/workflows/build.yml`).
- Dimensioni: libyadenoise.so 269 KB, yadenoise.dll 291 KB (x64) / 316 KB (x86), solo DLL di
  sistema (KERNEL32, msvcrt; winmm/ole32 caricate da miniaudio). Linux: glibc ≥ 2.17.

## Misure (dicembre 2026, Xeon 2,3 GHz, Linux x64)

| | |
|---|---|
| CPU | 0,12 ms per trama da 10 ms = **1,2 % di un core** (modello 2025: 0,92 ms = 9,2 %) |
| Memoria | +0,6 MB libreria, +0,4 MB stato e pesi toccati: **< 1,1 MB** |
| Ritardo | 20 ms dell'algoritmo (trama da riempire + trama di RNNoise) + periodi delle schede (10 + 10 ms) + riserva (30 ms) ≈ **60–70 ms** |

Qualità (voce sintetica espeak-ng filtrata 300–2700 Hz come in SSB, soffio nella stessa banda;
STOI = indice oggettivo di comprensibilità 0..1; rumore nelle pause e livello della voce
misurati sulle trame con e senza voce):

| S/N | Miscela | Rumore nelle pause | Voce | STOI ingresso → uscita |
|---|---|---|---|---|
| 20 dB | 70 % | −9 dB | −0,6 dB | 0,93 → 0,89 |
| 20 dB | 100 % | −16 dB | −0,7 dB | 0,93 → 0,82 |
| 10 dB | 70 % | −10 dB | −1,8 dB | 0,81 → 0,80 |
| 10 dB | 100 % | −26 dB | −2,3 dB | 0,81 → 0,69 |
| 5 dB | 70 % | −10 dB | −4,4 dB | 0,71 → 0,72 |
| 5 dB | 100 % | −23 dB | −5,9 dB | 0,71 → 0,61 |
| 0 dB | 70 % | −10 dB | −8,2 dB | 0,62 → 0,63 |
| 0 dB | 100 % | −23 dB | −13,6 dB | 0,62 → 0,53 |

Quindi: toglie il soffio tra le parole (ascolto meno faticoso) ma non aumenta la comprensibilità;
al 100 % con segnali deboli toglie anche voce. Miscela di serie 70 %.

**Modello 2025 scartato** (RNNoise v0.2, pesi 0a8755f8…, archivio da 58 MB su media.xiph.org, BSD):
su voce pulita filtrata con il taglio basso a 250–300 Hz (qualsiasi filtro SSB) la scambia per
rumore: −18…−20 dB, STOI 0,05–0,16 (con taglio a 80 Hz: 0,96). Il modello 2018 non ha il problema
(STOI 0,998 su voce pulita 300–2700 Hz). Il trucco di rigenerare la fondamentale mancante
(raddrizzatore + passa basso) porta il modello 2025 solo a STOI 0,6.

**CW e RTTY**: la rete toglie note fisse in modo imprevedibile (da 0 a −50 dB secondo livello e
rumore; RTTY −23…−46 dB), quindi lavora solo in SSB/AM/FM e negli altri modi l'audio passa com'è.
