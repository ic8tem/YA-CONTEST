# Sorgenti di terze parti (vendor)

Copiati da IonoTTY di OK2ZAW (vedi `SOURCE` per URL e commit), con le loro
intestazioni di licenza invariate:

- `core/` — `core/` di IonoTTY (GPL-3.0-or-later)
- `third_party/drtty/` — DeepRTTY come lo esegue IonoSpotter (GPL-3.0-or-later;
  pesi `deeprtty.bin` di e04, MIT: `deeprtty.NOTICE`; `LICENSE.ionospotter`)
- `third_party/ionospotter/` — `phase2x2.h` di IonoSpotter (GPL-3.0-or-later), usato da `core/diversity.c`
- `third_party/miniaudio.h` — miniaudio di David Reid (pubblico dominio / MIT-0, testo in fondo al file)
- `LICENSE` — la GPL-3.0 di IonoTTY

Modifiche (GPL-3, sezione 5a: file modificati segnalati):

- `third_party/drtty/glue.c` (2026-12-19, YA-CONTEST): su Windows a 32 bit
  (`_WIN32 && __i386__`) i simboli dei pesi incorporati con `.incbin` hanno il
  prefisso `_`, come su macOS. Senza questo la DLL win-x86 non si collega.
  Nessun'altra modifica.
