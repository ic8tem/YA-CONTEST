/* yadenoise.c — RNNoise monitor for SSB/AM/FM listening (see yadenoise.h).
 * Copyright (C) 2026 YA-CONTEST contributors.
 * SPDX-License-Identifier: GPL-3.0-or-later
 * RNNoise: BSD-3-Clause (vendor/COPYING). miniaudio: public domain / MIT-0. */
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <stdarg.h>

#define MA_NO_DECODING
#define MA_NO_ENCODING
#define MA_NO_GENERATION
#define MA_NO_RESOURCE_MANAGER
#define MA_NO_NODE_GRAPH
#define MA_NO_ENGINE
#define MA_API static   /* unused miniaudio functions are dropped (no fstat@GLIBC_2.33) */
#define MINIAUDIO_IMPLEMENTATION
#include "../ionotty/vendor/third_party/miniaudio.h"

#include "rnnoise.h"
#include "yadenoise.h"

#if defined(_WIN32)
#  include <windows.h>
static double now_us(void) {
  static LARGE_INTEGER f;
  LARGE_INTEGER c;
  if (!f.QuadPart) QueryPerformanceFrequency(&f);
  QueryPerformanceCounter(&c);
  return (double)c.QuadPart * 1e6 / (double)f.QuadPart;
}
#else
#  include <time.h>
static double now_us(void) {
  struct timespec t;
  clock_gettime(CLOCK_MONOTONIC, &t);
  return (double)t.tv_sec * 1e6 + (double)t.tv_nsec * 1e-3;
}
#endif

static char g_err[256];
static void set_err(const char *fmt, ...) {
  va_list a;
  va_start(a, fmt);
  vsnprintf(g_err, sizeof g_err, fmt, a);
  va_end(a);
}

struct YadnState {
  DenoiseState *rn;
  ma_mutex lock;
  /* framing */
  float in[YADN_FRAME];
  int nin;
  float dry[YADN_FRAME];         /* previous input frame: aligned with RNNoise's output */
  float q[YADN_FRAME];           /* yadn_process: output waiting to be handed out */
  int nq;
  /* controls (written by any thread, read by the audio thread) */
  volatile int active;
  volatile float wet, gain;
  float act_cur, wet_cur, gain_cur;
  int rn_live;                   /* the network has been running since the last activation */
  /* statistics */
  double avg_us, peak_us, peak_t;
  long long frames;
  float vad;
  /* monitor */
  ma_device cap, play;
  int cap_on, play_on, rb_on, rs_on, rs_rate;
  int channel, target, primed, buffer_ms;
  ma_pcm_rb rb;
  ma_linear_resampler rs;
  volatile int underruns, overruns;
};

YADN_API const char *YADN_CALL yadn_version(void) {
  return "yadenoise 0.1 (RNNoise 0.1.1, model 2018; miniaudio " MA_VERSION_STRING ")";
}
YADN_API int YADN_CALL yadn_abi(void) { return YADN_ABI; }
YADN_API const char *YADN_CALL yadn_last_error(void) { return g_err; }

YADN_API YadnState *YADN_CALL yadn_create(void) {
  YadnState *h = calloc(1, sizeof *h);
  if (!h) { set_err("out of memory"); return NULL; }
  h->rn = rnnoise_create(NULL);
  if (!h->rn || ma_mutex_init(&h->lock) != MA_SUCCESS) {
    if (h->rn) rnnoise_destroy(h->rn);
    free(h);
    set_err("cannot create the RNNoise state");
    return NULL;
  }
  h->active = 1;
  h->wet = 1.0f;
  h->gain = 1.0f;
  h->act_cur = 1.0f;
  h->wet_cur = 1.0f;
  h->gain_cur = 1.0f;
  h->rn_live = 1;
  h->buffer_ms = 30;
  return h;
}

YADN_API void YADN_CALL yadn_destroy(YadnState *h) {
  if (!h) return;
  yadn_monitor_stop(h);
  rnnoise_destroy(h->rn);
  ma_mutex_uninit(&h->lock);
  free(h);
}

YADN_API void YADN_CALL yadn_set_active(YadnState *h, int on) { if (h) h->active = on ? 1 : 0; }
YADN_API void YADN_CALL yadn_set_mix(YadnState *h, float wet) {
  if (h) h->wet = wet < 0 ? 0.0f : wet > 1 ? 1.0f : wet;
}
YADN_API void YADN_CALL yadn_set_gain(YadnState *h, float gain) {
  if (h) h->gain = gain < 0 ? 0.0f : gain > 8 ? 8.0f : gain;
}

/* one 10 ms frame: in → out (out is the previous frame, cleaned and/or dry). Lock held. */
static void frame(YadnState *h, const float *in, float *out) {
  float x[YADN_FRAME], w[YADN_FRAME];
  const int act = h->active;
  const float a0 = h->act_cur, a1 = act ? 1.0f : 0.0f;
  const float w0 = h->wet_cur, w1 = h->wet;
  const float g0 = h->gain_cur, g1 = h->gain;
  if (act || a0 > 0.0f) {
    if (!h->rn_live) {   /* fresh state (rnnoise_init would leak the GRU buffers) */
      DenoiseState *n = rnnoise_create(NULL);
      if (n) { rnnoise_destroy(h->rn); h->rn = n; }
      h->rn_live = 1;
    }
    for (int i = 0; i < YADN_FRAME; i++) x[i] = in[i] * 32768.0f;
    const double t0 = now_us();
    const float v = rnnoise_process_frame(h->rn, w, x);
    const double t1 = now_us(), d = t1 - t0;
    h->avg_us = h->frames == 0 || h->avg_us == 0 ? d : h->avg_us + 0.02 * (d - h->avg_us);
    if (d > h->peak_us || t1 - h->peak_t > 2e6) { h->peak_us = d; h->peak_t = t1; }
    h->vad += 0.05f * (v - h->vad);
  } else {
    h->rn_live = 0;   /* off: no CPU; fresh state at the next activation */
    memset(w, 0, sizeof w);
  }
  h->frames++;
  for (int i = 0; i < YADN_FRAME; i++) {
    const float t = (float)(i + 1) / YADN_FRAME;
    const float a = a0 + (a1 - a0) * t, ww = w0 + (w1 - w0) * t, g = g0 + (g1 - g0) * t;
    const float e = a * ww;
    out[i] = g * (e * w[i] * (1.0f / 32768.0f) + (1.0f - e) * h->dry[i]);
  }
  h->act_cur = a1; h->wet_cur = w1; h->gain_cur = g1;
  memcpy(h->dry, in, sizeof h->dry);
}

YADN_API void YADN_CALL yadn_process(YadnState *h, const float *in, float *out, int n) {
  if (!h || n <= 0) return;
  ma_mutex_lock(&h->lock);
  int o = 0;
  for (int i = 0; i < n; i++) {
    h->in[h->nin++] = in[i];
    if (h->nin == YADN_FRAME) {
      frame(h, h->in, h->q);
      h->nin = 0;
      h->nq = YADN_FRAME;
    }
    /* output lags input by one frame: sample i of the output is q[...] of the frame
       completed at or before i */
    out[o++] = h->nq ? h->q[YADN_FRAME - h->nq--] : 0.0f;
  }
  ma_mutex_unlock(&h->lock);
}

YADN_API int YADN_CALL yadn_stats(YadnState *h, YadnStats *st) {
  if (!h || !st) return -1;
  memset(st, 0, sizeof *st);
  ma_mutex_lock(&h->lock);
  st->avg_us = h->avg_us;
  st->peak_us = h->peak_us;
  st->cpu_pct = h->active ? h->avg_us / 100.0 : 0.0;   /* 10 ms = 10000 µs → /100 = % */
  st->frames = h->frames;
  st->vad = h->vad;
  ma_mutex_unlock(&h->lock);
  st->underruns = h->underruns;
  st->overruns = h->overruns;
  st->running = h->play_on;
  /* capture period + framing + RNNoise frame + ring + playback period */
  st->latency_ms = h->play_on ? (h->cap_on ? 10.0 : 0.0) + 10.0 + 10.0 + h->buffer_ms + 10.0 : 10.0;
  return 0;
}

/* ---- sound card ---------------------------------------------------------- */

static ma_context g_ctx;
static int g_ctx_ok;
static ma_device_info *g_cap, *g_play;
static ma_uint32 g_ncap, g_nplay;
static ma_mutex g_glock;
static int g_glock_ok;

static void glock(int on) {
  if (!g_glock_ok) { ma_mutex_init(&g_glock); g_glock_ok = 1; }   /* first call: from the UI thread */
  if (on) ma_mutex_lock(&g_glock); else ma_mutex_unlock(&g_glock);
}
static int refresh_locked(void) {
  if (!g_ctx_ok) {
    /* YADN_NULL_AUDIO=1: finte schede audio (prove senza scheda, CI) */
    const ma_backend null_be[1] = { ma_backend_null };
    const int fake = getenv("YADN_NULL_AUDIO") != NULL;
    if (ma_context_init(fake ? null_be : NULL, fake ? 1 : 0, NULL, &g_ctx) != MA_SUCCESS) { set_err("audio: no backend"); return -1; }
    g_ctx_ok = 1;
  }
  ma_device_info *pi, *ci;
  ma_uint32 np, nc;
  if (ma_context_get_devices(&g_ctx, &pi, &np, &ci, &nc) != MA_SUCCESS) { set_err("audio: cannot list devices"); return -1; }
  free(g_cap); free(g_play);
  g_cap = malloc(sizeof(ma_device_info) * (nc ? nc : 1));
  g_play = malloc(sizeof(ma_device_info) * (np ? np : 1));
  if (!g_cap || !g_play) { g_ncap = g_nplay = 0; return -1; }
  memcpy(g_cap, ci, sizeof(ma_device_info) * nc);
  memcpy(g_play, pi, sizeof(ma_device_info) * np);
  g_ncap = nc; g_nplay = np;
  return 0;
}
static int ensure_locked(void) { return g_cap && g_play ? 0 : refresh_locked(); }

YADN_API int YADN_CALL yadn_audio_refresh(void) { glock(1); int r = refresh_locked(); glock(0); return r; }
YADN_API int YADN_CALL yadn_capture_device_count(void) { glock(1); int r = ensure_locked() ? -1 : (int)g_ncap; glock(0); return r; }
YADN_API int YADN_CALL yadn_playback_device_count(void) { glock(1); int r = ensure_locked() ? -1 : (int)g_nplay; glock(0); return r; }
static int dev_name(int play, int index, char *buf, int bufsize) {
  glock(1);
  int r = -1;
  if (!ensure_locked()) {
    const ma_device_info *l = play ? g_play : g_cap;
    if (index >= 0 && index < (int)(play ? g_nplay : g_ncap)) {
      if (buf && bufsize > 0) snprintf(buf, (size_t)bufsize, "%s", l[index].name);
      r = 0;
    }
  }
  glock(0);
  return r;
}
YADN_API int YADN_CALL yadn_capture_device_name(int i, char *buf, int n) { return dev_name(0, i, buf, n); }
YADN_API int YADN_CALL yadn_playback_device_name(int i, char *buf, int n) { return dev_name(1, i, buf, n); }
YADN_API const char *YADN_CALL yadn_audio_backend(void) {
  glock(1);
  const char *s = (g_ctx_ok || !refresh_locked()) ? ma_get_backend_name(g_ctx.backend) : "none";
  glock(0);
  return s;
}
static const ma_device_id *find_locked(int play, const char *name) {
  if (!name || !*name) return NULL;   /* default device */
  const ma_device_info *l = play ? g_play : g_cap;
  const ma_uint32 n = play ? g_nplay : g_ncap;
  for (ma_uint32 i = 0; i < n; i++)
    if (strcmp(l[i].name, name) == 0) return &l[i].id;
  return (const ma_device_id *)-1;
}

/* producer: 48 kHz mono samples → frames → ring (capture thread or yadn_push caller) */
static void produce(YadnState *h, const float *x, ma_uint32 n) {
  ma_mutex_lock(&h->lock);
  for (ma_uint32 i = 0; i < n; i++) {
    h->in[h->nin++] = x[i];
    if (h->nin < YADN_FRAME) continue;
    h->nin = 0;
    float out[YADN_FRAME];
    frame(h, h->in, out);
    if (!h->rb_on) continue;
    if (ma_pcm_rb_available_write(&h->rb) < YADN_FRAME) { h->overruns++; continue; }
    ma_uint32 done = 0;
    while (done < YADN_FRAME) {
      ma_uint32 m = YADN_FRAME - done;
      void *p;
      if (ma_pcm_rb_acquire_write(&h->rb, &m, &p) != MA_SUCCESS || m == 0) break;
      memcpy(p, out + done, m * sizeof(float));
      ma_pcm_rb_commit_write(&h->rb, m);
      done += m;
    }
  }
  ma_mutex_unlock(&h->lock);
}

static void on_capture(ma_device *dev, void *out, const void *in, ma_uint32 n) {
  (void)out;
  YadnState *h = dev->pUserData;
  const float *x = in;
  float mono[512];
  while (n > 0) {
    const ma_uint32 m = n > 512 ? 512 : n;
    for (ma_uint32 i = 0; i < m; i++) {
      const float l = x[2 * i], r = x[2 * i + 1];
      mono[i] = h->channel == 1 ? l : h->channel == 2 ? r : 0.5f * (l + r);
    }
    produce(h, mono, m);
    x += 2 * m;
    n -= m;
  }
}

static void on_play(ma_device *dev, void *out, const void *in, ma_uint32 n) {
  (void)in;
  YadnState *h = dev->pUserData;
  float *o = out;
  ma_uint32 avail = ma_pcm_rb_available_read(&h->rb);
  if (!h->primed) {
    if (avail < (ma_uint32)h->target) { memset(o, 0, n * 2 * sizeof(float)); return; }
    h->primed = 1;
  }
  /* clock drift between the two devices: too much queued → drop down to the target */
  if (avail > (ma_uint32)(2 * h->target + YADN_FRAME)) {
    ma_pcm_rb_seek_read(&h->rb, avail - (ma_uint32)h->target);
    h->overruns++;
  }
  ma_uint32 done = 0;
  while (done < n) {
    ma_uint32 m = n - done;
    void *p;
    if (ma_pcm_rb_acquire_read(&h->rb, &m, &p) != MA_SUCCESS || m == 0) break;
    const float *s = p;
    for (ma_uint32 i = 0; i < m; i++) o[2 * (done + i)] = o[2 * (done + i) + 1] = s[i];
    ma_pcm_rb_commit_read(&h->rb, m);
    done += m;
  }
  if (done < n) {
    memset(o + 2 * done, 0, (n - done) * 2 * sizeof(float));
    h->underruns++;
    h->primed = 0;   /* wait for the target fill again */
  }
}

YADN_API void YADN_CALL yadn_monitor_stop(YadnState *h) {
  if (!h) return;
  if (h->cap_on) { ma_device_uninit(&h->cap); h->cap_on = 0; }
  if (h->play_on) { ma_device_uninit(&h->play); h->play_on = 0; }
  ma_mutex_lock(&h->lock);
  if (h->rb_on) { ma_pcm_rb_uninit(&h->rb); h->rb_on = 0; }
  if (h->rs_on) { ma_linear_resampler_uninit(&h->rs, NULL); h->rs_on = 0; }
  h->nin = 0;
  ma_mutex_unlock(&h->lock);
}

YADN_API int YADN_CALL yadn_monitor_start(YadnState *h, const char *capture_name, int channel,
                                          const char *playback_name, int buffer_ms) {
  if (!h) return -1;
  yadn_monitor_stop(h);
  if (buffer_ms < 20) buffer_ms = 20;
  if (buffer_ms > 500) buffer_ms = 500;
  h->buffer_ms = buffer_ms;
  h->target = YADN_RATE / 1000 * buffer_ms;
  h->primed = 0;
  h->underruns = h->overruns = 0;
  h->channel = channel;
  ma_mutex_lock(&h->lock);
  const ma_result rr = ma_pcm_rb_init(ma_format_f32, 1, (ma_uint32)(4 * h->target + 4 * YADN_FRAME), NULL, NULL, &h->rb);
  h->rb_on = rr == MA_SUCCESS;
  ma_mutex_unlock(&h->lock);
  if (!h->rb_on) { set_err("monitor: no memory for the buffer"); return -1; }

  glock(1);
  if (ensure_locked()) { glock(0); yadn_monitor_stop(h); return -1; }
  const ma_device_id *pid = find_locked(1, playback_name);
  if (pid == (const ma_device_id *)-1) { glock(0); set_err("monitor: output device not found: %s", playback_name); yadn_monitor_stop(h); return -1; }
  ma_device_config pc = ma_device_config_init(ma_device_type_playback);
  pc.playback.pDeviceID = (ma_device_id *)pid;
  pc.playback.format = ma_format_f32;
  pc.playback.channels = 2;
  pc.sampleRate = YADN_RATE;
  pc.periodSizeInMilliseconds = 10;
  pc.dataCallback = on_play;
  pc.pUserData = h;
  ma_result r = ma_device_init(&g_ctx, &pc, &h->play);
  if (r != MA_SUCCESS) { glock(0); set_err("monitor: cannot open the output device (%s)", ma_result_description(r)); yadn_monitor_stop(h); return -1; }
  h->play_on = 1;
  if (capture_name) {
    const ma_device_id *cid = find_locked(0, capture_name);
    if (cid == (const ma_device_id *)-1) { glock(0); set_err("monitor: input device not found: %s", capture_name); yadn_monitor_stop(h); return -1; }
    ma_device_config cc = ma_device_config_init(ma_device_type_capture);
    cc.capture.pDeviceID = (ma_device_id *)cid;
    cc.capture.format = ma_format_f32;
    cc.capture.channels = 2;
    cc.sampleRate = YADN_RATE;   /* miniaudio converts from the device rate */
    cc.periodSizeInMilliseconds = 10;
    cc.dataCallback = on_capture;
    cc.pUserData = h;
    r = ma_device_init(&g_ctx, &cc, &h->cap);
    if (r != MA_SUCCESS) { glock(0); set_err("monitor: cannot open the input device (%s)", ma_result_description(r)); yadn_monitor_stop(h); return -1; }
    h->cap_on = 1;
  }
  glock(0);
  if (ma_device_start(&h->play) != MA_SUCCESS || (h->cap_on && ma_device_start(&h->cap) != MA_SUCCESS)) {
    set_err("monitor: cannot start the audio devices");
    yadn_monitor_stop(h);
    return -1;
  }
  return 0;
}

YADN_API void YADN_CALL yadn_push(YadnState *h, const float *x, int n, int rate) {
  if (!h || !x || n <= 0 || rate < 4000) return;
  if (rate == YADN_RATE) { produce(h, x, (ma_uint32)n); return; }
  if (!h->rs_on || h->rs_rate != rate) {
    if (h->rs_on) ma_linear_resampler_uninit(&h->rs, NULL);
    ma_linear_resampler_config c = ma_linear_resampler_config_init(ma_format_f32, 1, (ma_uint32)rate, YADN_RATE);
    c.lpfOrder = 4;
    h->rs_on = ma_linear_resampler_init(&c, NULL, &h->rs) == MA_SUCCESS;
    h->rs_rate = rate;
    if (!h->rs_on) return;
  }
  float y[1024];
  ma_uint64 left = (ma_uint64)n;
  const float *p = x;
  while (left > 0) {
    ma_uint64 fi = left, fo = 1024;
    if (ma_linear_resampler_process_pcm_frames(&h->rs, p, &fi, y, &fo) != MA_SUCCESS) break;
    if (fo) produce(h, y, (ma_uint32)fo);
    if (fi == 0 && fo == 0) break;
    p += fi;
    left -= fi;
  }
}
