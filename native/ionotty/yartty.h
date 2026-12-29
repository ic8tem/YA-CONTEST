/* yartty.h — the RTTY engine of YA-CONTEST: a small, stable C API over the
 * IonoTTY core by OK2ZAW (decoders A and B from IonoSpotter by OK1HRA,
 * decoder C = e04's DeepRTTY network as run in C by IonoSpotter) plus
 * miniaudio for sound-card capture and playback.
 *
 * One shared library: yartty.dll / libyartty.so / libyartty.dylib.
 * All functions are cdecl, C linkage, plain types (int, double, float,
 * char*), so they can be called by P/Invoke without custom marshalling.
 *
 * Copyright (C) 2026 YA-CONTEST contributors.
 * Based on IonoTTY (C) OK2ZAW, GPL-3.0-or-later.
 * SPDX-License-Identifier: GPL-3.0-or-later
 *
 * Threading: every function taking a handle is thread-safe with respect
 * to the others on the same handle (an internal mutex): e.g. the capture
 * callback (or your thread) calls yartty_process while the UI thread calls
 * yartty_read / yartty_status. Decoder C runs its neural network on a
 * worker thread owned by the handle (unless YARTTY_F_DEEP_INLINE).
 */
#ifndef YARTTY_H
#define YARTTY_H

#ifdef __cplusplus
extern "C" {
#endif

#if defined(_WIN32)
#  if defined(YARTTY_BUILD)
#    define YARTTY_API __declspec(dllexport)
#  else
#    define YARTTY_API __declspec(dllimport)
#  endif
#  define YARTTY_CALL __cdecl
#else
#  if defined(YARTTY_BUILD)
#    define YARTTY_API __attribute__((visibility("default")))
#  else
#    define YARTTY_API
#  endif
#  define YARTTY_CALL
#endif

/* Bumped when a signature or a struct layout below changes. */
#define YARTTY_ABI 2   /* 2: yartty_capture_read_raw */

/* ---- library ------------------------------------------------------------- */

/* "yartty 0.1.0 (IonoTTY 1.0.1 core, miniaudio 0.11.x)" — static string. */
YARTTY_API const char *YARTTY_CALL yartty_version(void);
/* YARTTY_ABI of the built library. */
YARTTY_API int YARTTY_CALL yartty_abi(void);
/* Decoder C: 1 = the network is built in and loaded, 0 = not available.
 * Loads it on first call (~5 MB of weights, checked by SHA-256). */
YARTTY_API int YARTTY_CALL yartty_deep_available(void);
/* Decoder C: "avx2", "sse", "generic" (the encoder chosen for this CPU), or
 * the error text when unavailable. Static string. Env SKIM_DRTTY_ISA=
 * generic|sse|avx2 forces one (testing). */
YARTTY_API const char *YARTTY_CALL yartty_deep_info(void);

/* ---- decoder ----------------------------------------------------------- */

/* decoders: bit mask */
#define YARTTY_DEC_A   1   /* ML slicer, soft frame sync: noise, QRM, slow QSB */
#define YARTTY_DEC_B   2   /* ATC + Bayes timing: flutter, multipath          */
#define YARTTY_DEC_C   4   /* DeepRTTY neural net: weakest signals; 45.45 Bd /
                            * 170 Hz only, text ~1 s (low CPU: ~4 s) late    */
#define YARTTY_DEC_ALL 7

/* flags: bit mask */
#define YARTTY_F_REVERSE     1   /* polarity reversed                         */
#define YARTTY_F_AFC         2   /* follow the pair's centre (±60 Hz capture)  */
#define YARTTY_F_UOS         4   /* unshift on space                          */
#define YARTTY_F_NOSQ        8   /* no squelch: print every framed character  */
#define YARTTY_F_DEEP_LOWCPU 16  /* decoder C: 8 s windows every 2 s (~2 % CPU
                                  * instead of ~15 %), text ~4 s late          */
#define YARTTY_F_RCFILT     128  /* decoder A: raised cosine tone filter (−6 dB
                                  * width = baud, as 2Tone) instead of the moving sum */
#define YARTTY_F_NOATC       64  /* decoders A and B without ATC/per-tone
                                  * levelling: slicer on the raw difference of
                                  * the two tone magnitudes (MMTTY "ATC" off) */
#define YARTTY_F_DEEP_INLINE 32  /* decoder C: run the network inside
                                  * yartty_process (blocking, deterministic;
                                  * for offline files / tests) instead of on
                                  * the handle's worker thread                */

/* decoder ids used by yartty_read / YarttyChar.decoder */
#define YARTTY_ID_A 0
#define YARTTY_ID_B 1
#define YARTTY_ID_C 2

typedef struct YarttyDec YarttyDec;

/* sample_rate: the audio you will feed (e.g. 11025, 12000, 48000).
 * mark_hz / space_hz: audio tones (AFSK convention: mark 2125, space 2295;
 * the shift is |space - mark|). baud: 45.45, 50, 75 …
 * Returns NULL on bad parameters. Decoder C is silently left out when not
 * available or when baud/shift are not 45.45/170 (see yartty_status). */
YARTTY_API YarttyDec *YARTTY_CALL yartty_create(int sample_rate, double mark_hz, double space_hz,
                                                double baud, int decoders, int flags);
/* Same, by the pair's centre and shift: mark = centre - shift/2,
 * space = centre + shift/2 (use YARTTY_F_REVERSE for the opposite). */
YARTTY_API YarttyDec *YARTTY_CALL yartty_create_center(int sample_rate, double center_hz,
                                                       double shift_hz, double baud,
                                                       int decoders, int flags);
/* Stops capture if running, joins the worker, frees everything. NULL ok. */
YARTTY_API void YARTTY_CALL yartty_destroy(YarttyDec *h);
/* Retune / change parameters: the decoders restart (queued text is kept).
 * Returns 0 on success, -1 on bad parameters. */
/* Ignore one tone, as 2Tone's click on a tone with QRM: decoders A and B decide
 * on the other tone alone (no AFC while muted; decoder C is not affected).
 * tone_hz: audio frequency near the tone to mute (the nearer of mark and space);
 * 0 = both tones again. yartty_configure clears it. Returns 1 = mark muted,
 * 2 = space muted, 0 = none, -1 = bad handle. */
YARTTY_API int YARTTY_CALL yartty_mute_tone(YarttyDec *h, double tone_hz);
YARTTY_API int YARTTY_CALL yartty_configure(YarttyDec *h, double mark_hz, double space_hz,
                                            double baud, int decoders, int flags);

/* Feed n mono float samples (-1..1) at the handle's sample rate. */
YARTTY_API void YARTTY_CALL yartty_process(YarttyDec *h, const float *samples, int n);
/* Same for 16-bit PCM, interleaved; channels 1 or 2 (channel 0 = left). */
YARTTY_API void YARTTY_CALL yartty_process_s16(YarttyDec *h, const short *samples, int frames,
                                               int channels);
/* Drain pending input: decoder C pushes ~(window) of silence and runs the
 * last windows synchronously, so all text of a finished file comes out. */
YARTTY_API void YARTTY_CALL yartty_flush(YarttyDec *h);
/* While transmitting: 1 = decoders paused (input ignored), 0 = resume. */
YARTTY_API void YARTTY_CALL yartty_set_tx(YarttyDec *h, int tx);
/* Forget queued text of all decoders. */
YARTTY_API void YARTTY_CALL yartty_clear(YarttyDec *h);

/* Text of one decoder (YARTTY_ID_*), drained: writes at most bufsize-1
 * bytes plus NUL; returns the number of characters (0 = none). '\r' and
 * '\n' come through as received. */
YARTTY_API int YARTTY_CALL yartty_read(YarttyDec *h, int decoder, char *buf, int bufsize);

/* One decoded character with soft information. 36 bytes, no padding. */
typedef struct {
  int   decoder;     /* YARTTY_ID_A / _B / _C                          */
  int   ch;          /* ASCII: printable, '\r' or '\n'                  */
  float confidence;  /* 0..1: A/B the weakest of its bit decisions,
                      * C the network's probability                     */
  int   code;        /* bits 0..4: the ITA2 code; bit 8: figures shift */
  float llr[5];      /* A/B: the 5 data bits, first sent first, > 0 =
                      * mark (1), ≈ ln P(1)/P(0); C: 0 (not given)     */
} YarttyChar;
/* Characters of one decoder (YARTTY_ID_*), or of all (-1: A's queue first,
 * then B's, then C's), drained. Returns how many were written to out (≤ max). */
YARTTY_API int YARTTY_CALL yartty_read_chars(YarttyDec *h, int decoder, YarttyChar *out, int max);

typedef struct {      /* 56 bytes; doubles first: same layout on every ABI */
  double centre_hz;   /* tuned centre offset from nominal (AFC), Hz       */
  double snr_db;      /* weaker tone over the noise floor                  */
  double quality;     /* valid-frame rate 0..1                             */
  int    acquired;    /* decoder A (or B) holds the pair                   */
  int    squelch_open;/* text is flowing                                  */
  int    reversed;    /* elected polarity                                  */
  int    figures;     /* shift state                                       */
  float  peak;        /* input peak since the last status call, 0..1       */
  int    deep_state;  /* decoder C: 0 off, 1 running, 2 not 45.45 Bd/170 Hz,
                       * 3 network unavailable                              */
  int    deep_lag_ms; /* decoder C: mean delay of its text so far, ms      */
  int    sample_rate; /* the handle's rate                                 */
} YarttyStatus;
/* Status from decoder A (or B if A is off). Returns 0, -1 on NULL. */
YARTTY_API int YARTTY_CALL yartty_status(YarttyDec *h, YarttyStatus *st);

/* Spectrum for a waterfall: 1024 bins, bin i at i * sample_rate / 2048 Hz,
 * roughly 0..256 (MMTTY's scale). Returns 1024 when a new frame was ready
 * since the last call (copied to bins, which must hold max ≥ 1024 floats),
 * 0 otherwise. */
YARTTY_API int YARTTY_CALL yartty_spectrum(YarttyDec *h, float *bins, int max);

/* Decoder C reads call-like words again with a callsign list (MASTER.SCP
 * format: one call a line, '#' comments). path NULL/"" = no list. Returns
 * the number of calls loaded, -1 if the file cannot be read. */
YARTTY_API int YARTTY_CALL yartty_set_callsign_list(YarttyDec *h, const char *path);

/* ---- transmit --------------------------------------------------------------- */

/* usos for the TX functions (TinyFSK rules, as IonoTTY) */
#define YARTTY_USOS_OFF   0
#define YARTTY_USOS_ON    1
#define YARTTY_USOS_MMTTY 2   /* repeat FIGS after a space (MMTTY-compatible) */

/* AFSK audio for text (1.5 stop bits, 100 ms mark lead, 20 ms tail, peak
 * 0.8). Characters that ITA2 cannot carry are dropped. Writes at most max
 * samples to out; returns the total number of samples the message needs
 * (call with out = NULL / max = 0 to size the buffer). -1 on bad params. */
YARTTY_API int YARTTY_CALL yartty_tx_afsk(const char *text, int sample_rate, double mark_hz,
                                          double space_hz, double baud, float *out, int max);
/* Same with every parameter. */
YARTTY_API int YARTTY_CALL yartty_tx_afsk_ex(const char *text, int sample_rate, double mark_hz,
                                             double space_hz, double baud, double stop_bits,
                                             double lead_s, double tail_s, float amplitude,
                                             int usos, float *out, int max);
/* Baudot (ITA2) codes for FSK keying, with LTRS/FIGS inserted (a leading
 * LTRS or FIGS always starts the transmission). codes[i] = 5-bit code, LSB
 * first bit on the wire (start bit 0, data bits code>>0..4, stop 1..1.5).
 * ascii[i] (may be NULL) = the text character the code carries, 0 for a
 * shift. Writes at most max; returns the total count. */
YARTTY_API int YARTTY_CALL yartty_baudot(const char *text, int usos, unsigned char *codes,
                                         int *ascii, int max);
/* 1 if c can be sent in ITA2. */
YARTTY_API int YARTTY_CALL yartty_tx_sendable(int c);

/* ---- sound card (miniaudio) ------------------------------------------- */

/* Capture devices: how many (-1 on error), and the i-th's name (UTF-8,
 * NUL-terminated) and whether it is the system default. The list is read
 * once; yartty_audio_refresh() reads it again. */
YARTTY_API int YARTTY_CALL yartty_audio_refresh(void);
YARTTY_API int YARTTY_CALL yartty_capture_device_count(void);
YARTTY_API int YARTTY_CALL yartty_capture_device_name(int index, char *buf, int bufsize,
                                                      int *is_default);
YARTTY_API int YARTTY_CALL yartty_playback_device_count(void);
YARTTY_API int YARTTY_CALL yartty_playback_device_name(int index, char *buf, int bufsize,
                                                       int *is_default);
/* Name of the audio backend in use ("WASAPI", "PulseAudio", "Core Audio"…). */
YARTTY_API const char *YARTTY_CALL yartty_audio_backend(void);

/* Capture into a decoder: open device `index` (-1 = default) at the
 * handle's sample rate, 2 channels; channel: 0 = (L+R)/2, 1 = left,
 * 2 = right. The audio thread feeds yartty_process; just poll yartty_read.
 * Returns 0, or -1 (yartty_last_error says why). */
YARTTY_API int YARTTY_CALL yartty_capture_start(YarttyDec *h, int index, int channel);
YARTTY_API void YARTTY_CALL yartty_capture_stop(YarttyDec *h);
YARTTY_API int YARTTY_CALL yartty_capture_running(YarttyDec *h);

/* Raw tap (ABI 2): every mono sample given to the handle (by the capture
 * callback or by yartty_process*) is also kept in a ring of 2 seconds at
 * the handle's rate (YarttyStatus.sample_rate), for other decoders (e.g. CW)
 * on the same sound card; create with decoders = 0 for a capture-only
 * handle. Copies up to max of the oldest unread samples to out and returns
 * how many (0 if none). When the reader falls behind by more than 2 s the
 * oldest samples are lost. out = NULL / max = 0: discards what is queued. */
YARTTY_API int YARTTY_CALL yartty_capture_read_raw(YarttyDec *h, float *out, int max);

/* Playback (one global output stream, e.g. AFSK): plays a copy of the n
 * mono samples at sample_rate on device `index` (-1 = default), returning
 * at once; channel: 0 = both, 1 = left only, 2 = right only. A new call
 * replaces what is playing. Returns 0 or -1. */
YARTTY_API int YARTTY_CALL yartty_play(int index, int sample_rate, const float *samples, int n,
                                       int channel);
/* 1 while samples are still going out. */
YARTTY_API int YARTTY_CALL yartty_play_busy(void);
/* Stop at once and close the output device. */
YARTTY_API void YARTTY_CALL yartty_play_stop(void);

/* Last error text of this library (static, per process), "" if none. */
YARTTY_API const char *YARTTY_CALL yartty_last_error(void);

#ifdef __cplusplus
}
#endif
#endif
