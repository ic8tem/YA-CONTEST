/* yadenoise.h — neural noise reduction for SSB/AM/FM listening in YA-CONTEST.
 *
 * RNNoise (Xiph.Org / Mozilla / J.-M. Valin, BSD-3-Clause, v0.1.1 with its
 * 2018 model) + miniaudio for the monitor path:
 *
 *   radio RX audio (sound card, or samples pushed from the LAN/TCI stream)
 *     → 48 kHz mono → RNNoise (10 ms frames) → wet/dry mix → PC output device
 *
 * One shared library: yadenoise.dll / libyadenoise.so / libyadenoise.dylib.
 * All functions cdecl, C linkage, plain types: P/Invoke without marshalling.
 *
 * Copyright (C) 2026 YA-CONTEST contributors.
 * SPDX-License-Identifier: GPL-3.0-or-later
 *
 * Threading: the processing state is guarded by an internal mutex; the
 * capture callback (or yadn_push from any one thread) produces, the playback
 * callback consumes through a lock-free ring.
 */
#ifndef YADENOISE_H
#define YADENOISE_H
#ifdef __cplusplus
extern "C" {
#endif
#if defined(_WIN32)
#  if defined(YADN_BUILD)
#    define YADN_API __declspec(dllexport)
#  else
#    define YADN_API __declspec(dllimport)
#  endif
#  define YADN_CALL __cdecl
#else
#  if defined(YADN_BUILD)
#    define YADN_API __attribute__((visibility("default")))
#  else
#    define YADN_API
#  endif
#  define YADN_CALL
#endif

#define YADN_ABI 1
#define YADN_RATE 48000   /* RNNoise works at 48 kHz, 480-sample frames */
#define YADN_FRAME 480

YADN_API const char *YADN_CALL yadn_version(void);
YADN_API int YADN_CALL yadn_abi(void);
/* Text of the last error (thread-global, static buffer). */
YADN_API const char *YADN_CALL yadn_last_error(void);

typedef struct YadnState YadnState;

YADN_API YadnState *YADN_CALL yadn_create(void);
/* Stops the monitor if running and frees everything. NULL ok. */
YADN_API void YADN_CALL yadn_destroy(YadnState *h);

/* 1 = denoise (SSB/AM/FM), 0 = pass the original audio through (CW, RTTY…).
 * The change is cross-faded over one frame (no click). */
YADN_API void YADN_CALL yadn_set_active(YadnState *h, int on);
/* Amount of cleaned audio, 0..1 (1 = only RNNoise output, 0.5 = half and half). */
YADN_API void YADN_CALL yadn_set_mix(YadnState *h, float wet);
/* Output volume, linear (1 = unchanged); 0 = mute (e.g. while transmitting). */
YADN_API void YADN_CALL yadn_set_gain(YadnState *h, float gain);

/* Offline/inline processing at 48 kHz, any n: output is delayed by exactly
 * 2*YADN_FRAME-1 samples (~20 ms: one frame to fill, one inside RNNoise),
 * wet and dry aligned.
 * Do not mix with a running monitor on the same handle. */
YADN_API void YADN_CALL yadn_process(YadnState *h, const float *in, float *out, int n);

typedef struct {         /* 64 bytes, doubles first */
  double avg_us;         /* mean RNNoise time per 10 ms frame (recent), µs    */
  double peak_us;        /* worst frame in the last ~2 s, µs                   */
  double cpu_pct;        /* avg_us / 10 ms × 100 = % of one core               */
  double latency_ms;     /* frame + ring + device periods (estimate)           */
  long long frames;      /* frames processed since create                      */
  int underruns;         /* playback found the ring empty                      */
  int overruns;          /* ring full: samples dropped (clock drift)           */
  float vad;             /* RNNoise speech probability (recent), 0..1          */
  int running;           /* monitor on                                         */
} YadnStats;
YADN_API int YADN_CALL yadn_stats(YadnState *h, YadnStats *st);

/* ---- sound card ------------------------------------------------------- */
YADN_API int YADN_CALL yadn_audio_refresh(void);
YADN_API int YADN_CALL yadn_capture_device_count(void);
YADN_API int YADN_CALL yadn_capture_device_name(int index, char *buf, int bufsize);
YADN_API int YADN_CALL yadn_playback_device_count(void);
YADN_API int YADN_CALL yadn_playback_device_name(int index, char *buf, int bufsize);
YADN_API const char *YADN_CALL yadn_audio_backend(void);

/* Starts the monitor.
 * capture_name: UTF-8 device name as listed, "" = default device, NULL = no
 *   capture: audio comes from yadn_push (radio audio over LAN/TCI).
 * channel: 0 = mix of left and right, 1 = left, 2 = right.
 * playback_name: UTF-8 name, "" or NULL = default output (the PC headphones).
 * buffer_ms: target fill of the ring between capture and playback (20..500).
 * Returns 0, -1 on error (yadn_last_error). */
YADN_API int YADN_CALL yadn_monitor_start(YadnState *h, const char *capture_name, int channel,
                                          const char *playback_name, int buffer_ms);
YADN_API void YADN_CALL yadn_monitor_stop(YadnState *h);
/* Push mode: n mono samples at rate (resampled to 48 kHz here). */
YADN_API void YADN_CALL yadn_push(YadnState *h, const float *x, int n, int rate);

#ifdef __cplusplus
}
#endif
#endif
