/* yartty.c — see yartty.h. The receive chain is IonoTTY's (OK2ZAW,
 * mac/engine.c and win/main.c: front end → decoders A and B, decoder C on
 * its own thread, C's mixer following A's AFC), per handle instead of
 * global, with miniaudio for the sound card.
 *
 * Copyright (C) 2026 YA-CONTEST contributors.
 * Based on IonoTTY (C) OK2ZAW, GPL-3.0-or-later.
 * SPDX-License-Identifier: GPL-3.0-or-later
 */
#define YARTTY_BUILD 1
#include "yartty.h"

#include <math.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define MINIAUDIO_IMPLEMENTATION
#define MA_NO_DECODING
#define MA_NO_ENCODING
#define MA_NO_GENERATION
#define MA_NO_RESOURCE_MANAGER
#define MA_NO_NODE_GRAPH
#define MA_NO_ENGINE
#define MA_API static
#include "vendor/third_party/miniaudio.h"

#include "vendor/core/front.h"
#include "vendor/core/rtty_dec.h"
#include "vendor/core/spectrum.h"
#include "vendor/core/tx.h"
#include "vendor/core/words.h"
#ifdef YARTTY_DEEP
#include "vendor/core/deep.h"
#include "vendor/core/deeplex.h"
#endif

#define YARTTY_VERSION_STR "0.1.0"
#define IONOTTY_CORE_VERSION "1.0.1"

/* ---- tiny portable threads ----------------------------------------------- */
#ifdef _WIN32
#include <windows.h>
#include <process.h>
typedef CRITICAL_SECTION ylock;
static void ylock_init(ylock *l) { InitializeCriticalSection(l); }
static void ylock_free(ylock *l) { DeleteCriticalSection(l); }
static void ylock_on(ylock *l) { EnterCriticalSection(l); }
static void ylock_off(ylock *l) { LeaveCriticalSection(l); }
typedef HANDLE ythread;
typedef struct { void (*fn)(void *); void *arg; } ythread_start;
static unsigned __stdcall ythread_main(void *p) {
  ythread_start s = *(ythread_start *)p;
  free(p);
  s.fn(s.arg);
  return 0;
}
static int ythread_create(ythread *t, void (*fn)(void *), void *arg) {
  ythread_start *s = malloc(sizeof *s);
  if (!s) return -1;
  s->fn = fn; s->arg = arg;
  *t = (HANDLE)_beginthreadex(NULL, 1 << 20, ythread_main, s, 0, NULL);
  if (!*t) { free(s); return -1; }
  return 0;
}
static void ythread_join(ythread t) { WaitForSingleObject(t, INFINITE); CloseHandle(t); }
static void ysleep_ms(int ms) { Sleep((DWORD)ms); }
/* the global lock: an SRW lock can be initialised statically (Vista+) */
static SRWLOCK g_glock = SRWLOCK_INIT;
static void glock_on(void) { AcquireSRWLockExclusive(&g_glock); }
static void glock_off(void) { ReleaseSRWLockExclusive(&g_glock); }
static SRWLOCK g_ilock = SRWLOCK_INIT;
static void ilock_on(void) { AcquireSRWLockExclusive(&g_ilock); }
static void ilock_off(void) { ReleaseSRWLockExclusive(&g_ilock); }
#else
#include <pthread.h>
#include <time.h>
typedef pthread_mutex_t ylock;
static void ylock_init(ylock *l) { pthread_mutex_init(l, NULL); }
static void ylock_free(ylock *l) { pthread_mutex_destroy(l); }
static void ylock_on(ylock *l) { pthread_mutex_lock(l); }
static void ylock_off(ylock *l) { pthread_mutex_unlock(l); }
typedef pthread_t ythread;
typedef struct { void (*fn)(void *); void *arg; } ythread_start;
static void *ythread_main(void *p) {
  ythread_start s = *(ythread_start *)p;
  free(p);
  s.fn(s.arg);
  return NULL;
}
static int ythread_create(ythread *t, void (*fn)(void *), void *arg) {
  ythread_start *s = malloc(sizeof *s);
  if (!s) return -1;
  s->fn = fn; s->arg = arg;
  pthread_attr_t a;
  pthread_attr_init(&a);
  pthread_attr_setstacksize(&a, 1 << 20);
  const int r = pthread_create(t, &a, ythread_main, s);
  pthread_attr_destroy(&a);
  if (r) { free(s); return -1; }
  return 0;
}
static void ythread_join(ythread t) { pthread_join(t, NULL); }
static void ysleep_ms(int ms) {
  struct timespec ts = { ms / 1000, (long)(ms % 1000) * 1000000L };
  nanosleep(&ts, NULL);
}
static pthread_mutex_t g_glock = PTHREAD_MUTEX_INITIALIZER;
static void glock_on(void) { pthread_mutex_lock(&g_glock); }
static void glock_off(void) { pthread_mutex_unlock(&g_glock); }
static pthread_mutex_t g_ilock = PTHREAD_MUTEX_INITIALIZER;
static void ilock_on(void) { pthread_mutex_lock(&g_ilock); }
static void ilock_off(void) { pthread_mutex_unlock(&g_ilock); }
#endif

static char g_err[512];
static void set_err(const char *fmt, const char *a) {
  snprintf(g_err, sizeof g_err, fmt, a ? a : "");
}
YARTTY_API const char *YARTTY_CALL yartty_last_error(void) { return g_err; }

/* ---- library ------------------------------------------------------------- */

YARTTY_API const char *YARTTY_CALL yartty_version(void) {
  return "yartty " YARTTY_VERSION_STR " (IonoTTY " IONOTTY_CORE_VERSION " core by OK2ZAW"
#ifdef YARTTY_DEEP
         ", DeepRTTY"
#endif
         ", miniaudio " MA_VERSION_STRING ")";
}
YARTTY_API int YARTTY_CALL yartty_abi(void) { return YARTTY_ABI; }

static int deep_ok(void) {
#ifdef YARTTY_DEEP
  /* the network is loaded once; its loader is not thread-safe: serialise */
  glock_on();
  const char *e = deep_net_error();
  glock_off();
  return e == NULL;
#else
  return 0;
#endif
}
YARTTY_API int YARTTY_CALL yartty_deep_available(void) { return deep_ok(); }

#ifdef YARTTY_DEEP
#include "vendor/third_party/drtty/drtty_kernel.h"
#endif
YARTTY_API const char *YARTTY_CALL yartty_deep_info(void) {
#ifdef YARTTY_DEEP
  glock_on();
  const char *err = NULL;
  const SkimDrttyNet *n = skim_drtty_net_shared(&err);
  glock_off();
  if (!n) return err ? err : "no network";
  return skim_dcw4_isa_name(skim_drtty_net_isa(n));
#else
  return "decoder C not built";
#endif
}

/* ---- decoder ----------------------------------------------------------- */

#define RING_N 8192
typedef struct { YarttyChar c[RING_N]; unsigned head, tail; } Ring;
static void ring_put(Ring *r, int dec, const RttyChar *c, int conf255) {
  const unsigned nx = (r->head + 1) % RING_N;
  if (nx == r->tail) r->tail = (r->tail + 1) % RING_N;   /* full: drop oldest */
  YarttyChar *o = &r->c[r->head];
  o->decoder = dec;
  o->ch = (unsigned char)c->c;
  o->confidence = (float)conf255 / 255.0f;
  o->code = (c->code & 31) | (c->fig ? 256 : 0);
  for (int k = 0; k < 5; k++) o->llr[k] = c->llr[k];
  r->head = nx;
}

struct YarttyDec {
  ylock     lock;
  int       rate;
  double    mark, space, baud;
  int       decs, flags;
  int       tx;
  Front    *front;
  RttyDec  *dec[2];
  Spectrum *spec;
  float     bins[SPEC_N / 2];
  int       bins_new;
  float     peak;
  Ring      ring[3];
  int       deep_state;
#ifdef YARTTY_DEEP
  DeepDec  *deep;
  unsigned  deep_gen;
  ylock     infer_lock;     /* one take → infer → merge at a time           */
  ythread   worker;
  int       worker_on;
  volatile int quit;
  float    *win;            /* DEEP_WINDOW floats                           */
  Scp      *scp;
  DeepLex  *lex;
#endif
  /* raw tap (yartty_capture_read_raw): ring of raw_cap samples */
  float    *raw;
  int       raw_cap, raw_w, raw_n;
  /* capture */
  ma_device dev;
  int       dev_on;
  int       channel;
};

static double capture_hz(const YarttyDec *h) { return (h->flags & YARTTY_F_AFC) ? 60.0 : 20.0; }

/* (re)build the chain; h->lock held */
static int rebuild_locked(YarttyDec *h) {
  if (h->front) { front_free(h->front); h->front = NULL; }
  for (int i = 0; i < 2; i++) if (h->dec[i]) { rtty_free(h->dec[i]); h->dec[i] = NULL; }
  const double shift = fabs(h->space - h->mark);
  if (h->decs & (YARTTY_DEC_A | YARTTY_DEC_B)) {
    h->front = front_new(h->rate, h->mark, h->space, front_min_rate(shift, capture_hz(h)));
    if (!h->front) return -1;
    /* IonoTTY's decoder A and B settings (mac/engine.c dsp_rebuild_locked) */
    RttyParams p;
    memset(&p, 0, sizeof p);
    p.tuned = 1;
    p.afc = (h->flags & YARTTY_F_AFC) != 0;
    p.sync = 1;
    p.ml = 1;
    p.sq_llr = 5.0;
    p.sq_q = 2.5;
    p.rate = front_out_rate(h->front);
    p.baud = h->baud;
    p.shift = shift;
    p.capture_hz = capture_hz(h);
    p.uos = (h->flags & YARTTY_F_UOS) != 0;
    p.raw = 1;
    p.rev = (h->flags & YARTTY_F_REVERSE) != 0;
    p.nosq = (h->flags & YARTTY_F_NOSQ) != 0;
    /* raised cosine tone filter on decoder A only (tools/bench, 20/12/2026: A 16.1 → 15.4 % mean CER, much
     * better with RTTY QRM next door, off tune, drift, 50 Bd, 200 Hz; B is better with the moving sum) */
    p.rcfilt = (h->flags & YARTTY_F_RCFILT) ? 1 : 0;
    /* ATC off (MMTTY): no per-tone levelling, decide on mark - space */
    if (h->flags & YARTTY_F_NOATC) { p.ml = 0; p.no_atc = 1; p.sq_llr = 0; }
    if (h->decs & YARTTY_DEC_A) h->dec[0] = rtty_new(&p);
    p.rcfilt = 0;
    p.ml = 0;
    p.bayes = 1;
    p.sq_llr = 2.0;
    if (h->decs & YARTTY_DEC_B) h->dec[1] = rtty_new(&p);
  }
  h->deep_state = 0;
#ifdef YARTTY_DEEP
  if (h->deep) { deep_free(h->deep); h->deep = NULL; }
  h->deep_gen++;
  if (h->decs & YARTTY_DEC_C) {
    if (!deep_ok()) h->deep_state = 3;
    else if (fabs(h->baud - 45.45) > 3.0 || fabs(shift - 170.0) > 15.0) h->deep_state = 2;
    else {
      const int low = (h->flags & YARTTY_F_DEEP_LOWCPU) != 0;
      h->deep = deep_new(h->rate, h->mark, h->space, (h->flags & YARTTY_F_REVERSE) != 0,
                         low ? 2.0 : 0.25);
      if (h->deep) {
        deep_set_window(h->deep, low ? 8.0 : 6.0, 0.25);
        deep_set_lexicon(h->deep, h->lex, 4.0, 2, 2.0);
      }
      h->deep_state = h->deep ? 1 : 3;
    }
  }
#endif
  return 0;
}

#ifdef YARTTY_DEEP
/* one window of decoder C if one is due: take (lock), infer, merge (lock).
 * Returns 1 if a window was run. infer_lock held by the caller. */
static int deep_step(YarttyDec *h) {
  int64_t start; uint32_t idx; int got = 0, wl = 0; unsigned gen = 0;
  ylock_on(&h->lock);
  if (h->deep && deep_take(h->deep, h->win, &start, &idx)) {
    got = 1; gen = h->deep_gen; wl = deep_window_len(h->deep);
  }
  ylock_off(&h->lock);
  if (!got) return 0;
  /* the network's scratch buffers are one per process (compat GPrivate is a plain
   * global, not thread-local): handles running decoder C at the same time on
   * different threads would corrupt each other's windows, so one at a time */
  ilock_on();
  DeepTokens *t = deep_infer(h->win, wl, start, idx);
  ilock_off();
  if (!t) return 1;
  RttyChar out[1024];
  ylock_on(&h->lock);
  if (h->deep && gen == h->deep_gen) {
    const int nc = deep_merge(h->deep, start, t, 0.0, out, 1024);
    for (int i = 0; i < nc; i++) ring_put(&h->ring[2], YARTTY_ID_C, &out[i], out[i].conf);
  }
  ylock_off(&h->lock);
  deep_tokens_free(t);
  return 1;
}
static void deep_worker(void *arg) {
  YarttyDec *h = arg;
  while (!h->quit) {
    ylock_on(&h->infer_lock);
    const int ran = deep_step(h);
    ylock_off(&h->infer_lock);
    if (!ran) ysleep_ms(10);
  }
}
#endif

static int params_ok(int rate, double mark, double space, double baud) {
  return rate >= 4000 && rate <= 384000 && mark > 0 && space > 0 && fabs(space - mark) >= 20.0 &&
         mark < rate / 2.0 && space < rate / 2.0 && baud >= 10.0 && baud <= 300.0;
}

YARTTY_API YarttyDec *YARTTY_CALL yartty_create(int sample_rate, double mark_hz, double space_hz,
                                                double baud, int decoders, int flags) {
  if (!params_ok(sample_rate, mark_hz, space_hz, baud)) { set_err("bad parameters%s", ""); return NULL; }
  YarttyDec *h = calloc(1, sizeof *h);
  if (!h) return NULL;
  ylock_init(&h->lock);
  h->rate = sample_rate;
  h->mark = mark_hz; h->space = space_hz; h->baud = baud;
  h->decs = decoders & YARTTY_DEC_ALL;
  h->flags = flags;
  h->spec = spectrum_new(sample_rate);
  h->raw_cap = 2 * sample_rate;
  h->raw = malloc(sizeof(float) * (size_t)h->raw_cap);
  if (!h->raw) h->raw_cap = 0;
#ifdef YARTTY_DEEP
  ylock_init(&h->infer_lock);
  h->win = malloc(sizeof(float) * DEEP_WINDOW);
#endif
  ylock_on(&h->lock);
  const int r = rebuild_locked(h);
  ylock_off(&h->lock);
  if (r) { yartty_destroy(h); return NULL; }
#ifdef YARTTY_DEEP
  if (!(flags & YARTTY_F_DEEP_INLINE) && (h->decs & YARTTY_DEC_C) && h->win) {
    if (ythread_create(&h->worker, deep_worker, h) == 0) h->worker_on = 1;
  }
#endif
  return h;
}

YARTTY_API YarttyDec *YARTTY_CALL yartty_create_center(int sample_rate, double center_hz,
                                                       double shift_hz, double baud,
                                                       int decoders, int flags) {
  return yartty_create(sample_rate, center_hz - 0.5 * shift_hz, center_hz + 0.5 * shift_hz, baud,
                       decoders, flags);
}

YARTTY_API void YARTTY_CALL yartty_destroy(YarttyDec *h) {
  if (!h) return;
  yartty_capture_stop(h);
#ifdef YARTTY_DEEP
  if (h->worker_on) { h->quit = 1; ythread_join(h->worker); h->worker_on = 0; }
  if (h->deep) deep_free(h->deep);
  if (h->lex) deeplex_free(h->lex);
  if (h->scp) scp_free(h->scp);
  free(h->win);
  ylock_free(&h->infer_lock);
#endif
  if (h->front) front_free(h->front);
  for (int i = 0; i < 2; i++) if (h->dec[i]) rtty_free(h->dec[i]);
  if (h->spec) spectrum_free(h->spec);
  free(h->raw);
  ylock_free(&h->lock);
  free(h);
}

YARTTY_API int YARTTY_CALL yartty_configure(YarttyDec *h, double mark_hz, double space_hz,
                                            double baud, int decoders, int flags) {
  if (!h || !params_ok(h->rate, mark_hz, space_hz, baud)) return -1;
  ylock_on(&h->lock);
  h->mark = mark_hz; h->space = space_hz; h->baud = baud;
  const int had_c = (h->decs & YARTTY_DEC_C) != 0;
  h->decs = decoders & YARTTY_DEC_ALL;
  /* the worker's mode is fixed at create */
  h->flags = (flags & ~YARTTY_F_DEEP_INLINE) | (h->flags & YARTTY_F_DEEP_INLINE);
  const int r = rebuild_locked(h);
  ylock_off(&h->lock);
#ifdef YARTTY_DEEP
  if (!had_c && (h->decs & YARTTY_DEC_C) && !h->worker_on && !(h->flags & YARTTY_F_DEEP_INLINE) && h->win) {
    h->quit = 0;
    if (ythread_create(&h->worker, deep_worker, h) == 0) h->worker_on = 1;
  }
#else
  (void)had_c;
#endif
  return r;
}

YARTTY_API int YARTTY_CALL yartty_mute_tone(YarttyDec *h, double tone_hz) {
  if (!h) return -1;
  ylock_on(&h->lock);
  int which = 0, code = 0;
  if (tone_hz > 0) {
    which = fabs(tone_hz - h->mark) <= fabs(tone_hz - h->space) ? 1 : 2;   /* 1 mark, 2 space */
    /* the front conjugates when mark < space: after it the mark is always the positive tone */
    code = which == 1 ? RT_MUTE_HI : RT_MUTE_LO;
  }
  for (int i = 0; i < 2; i++) if (h->dec[i]) rtty_set_mute(h->dec[i], code);
  ylock_off(&h->lock);
  return which;
}

static void raw_put_locked(YarttyDec *h, const float *x, int n) {
  if (!h->raw_cap) return;
  for (int i = 0; i < n; i++) {
    h->raw[h->raw_w] = x[i];
    if (++h->raw_w == h->raw_cap) h->raw_w = 0;
  }
  h->raw_n = h->raw_n + n > h->raw_cap ? h->raw_cap : h->raw_n + n;
}

YARTTY_API int YARTTY_CALL yartty_capture_read_raw(YarttyDec *h, float *out, int max) {
  if (!h) return 0;
  ylock_on(&h->lock);
  if (!out || max <= 0) { h->raw_n = 0; ylock_off(&h->lock); return 0; }
  const int n = h->raw_n < max ? h->raw_n : max;
  int r = h->raw_w - h->raw_n;
  if (r < 0) r += h->raw_cap;
  for (int i = 0; i < n; i++) {
    out[i] = h->raw[r];
    if (++r == h->raw_cap) r = 0;
  }
  h->raw_n -= n;
  ylock_off(&h->lock);
  return n;
}

static void process_locked(YarttyDec *h, const float *x, int n) {
  float iq[4096 * 2];
  RttyChar text[512];
  raw_put_locked(h, x, n);
  for (int i = 0; i < n; i++) {
    const float a = fabsf(x[i]);
    if (a > h->peak) h->peak = a;
  }
  if (h->spec && spectrum_feed(h->spec, x, n)) {
    memcpy(h->bins, spectrum_bins(h->spec), sizeof h->bins);
    h->bins_new = 1;
  }
  if (h->tx) return;
#ifdef YARTTY_DEEP
  if (h->deep) deep_push(h->deep, x, n);
#endif
  if (!h->front) return;
  const int k = front_process(h->front, x, n, iq, 4096);
  for (int d = 0; d < 2; d++) {
    if (!h->dec[d]) continue;
    const int nc = rtty_process_ex(h->dec[d], iq, k, text, 512);
    for (int i = 0; i < nc; i++) ring_put(&h->ring[d], d, &text[i], text[i].conf);
  }
#ifdef YARTTY_DEEP
  /* as IonoTTY: C's mixer follows decoder A's (else B's) AFC centre */
  if ((h->flags & YARTTY_F_AFC) && h->deep) {
    RttyDec *ref = h->dec[0] ? h->dec[0] : h->dec[1];
    if (ref) {
      RttyStatus as;
      rtty_status(ref, &as);
      deep_set_offset(h->deep, as.centre_hz * (h->mark > h->space ? 1.0 : -1.0));
    }
  }
#endif
}

YARTTY_API void YARTTY_CALL yartty_process(YarttyDec *h, const float *samples, int n) {
  if (!h || !samples || n <= 0) return;
  while (n > 0) {
    const int m = n > 2048 ? 2048 : n;
    ylock_on(&h->lock);
    process_locked(h, samples, m);
    ylock_off(&h->lock);
    samples += m;
    n -= m;
#ifdef YARTTY_DEEP
    if ((h->flags & YARTTY_F_DEEP_INLINE) && h->deep) {
      ylock_on(&h->infer_lock);
      while (deep_step(h)) {}
      ylock_off(&h->infer_lock);
    }
#endif
  }
}

YARTTY_API void YARTTY_CALL yartty_process_s16(YarttyDec *h, const short *s, int frames, int channels) {
  if (!h || !s || frames <= 0 || channels < 1) return;
  float x[2048];
  while (frames > 0) {
    const int m = frames > 2048 ? 2048 : frames;
    for (int i = 0; i < m; i++) x[i] = s[(size_t)i * channels] / 32768.0f;
    yartty_process(h, x, m);
    s += (size_t)m * channels;
    frames -= m;
  }
}

YARTTY_API void YARTTY_CALL yartty_flush(YarttyDec *h) {
  if (!h) return;
#ifdef YARTTY_DEEP
  ylock_on(&h->infer_lock);   /* the worker waits: the windows stay in order */
  ylock_on(&h->lock);
  if (h->deep && !h->tx) {
    /* silence after the input: the last windows come due */
    float z[2048];
    memset(z, 0, sizeof z);
    long left = (long)deep_window_len(h->deep) * (long)h->rate / DEEP_RATE + h->rate;
    while (left > 0) {
      const int m = left > 2048 ? 2048 : (int)left;
      deep_push(h->deep, z, m);
      left -= m;
    }
  }
  ylock_off(&h->lock);
  while (deep_step(h)) {}
  ylock_off(&h->infer_lock);
#endif
}

YARTTY_API void YARTTY_CALL yartty_set_tx(YarttyDec *h, int tx) {
  if (!h) return;
  ylock_on(&h->lock);
  const int was = h->tx;
  h->tx = tx != 0;
  if (was && !h->tx) for (int d = 0; d < 2; d++) if (h->dec[d]) rtty_resync(h->dec[d]);
  ylock_off(&h->lock);
}

YARTTY_API void YARTTY_CALL yartty_clear(YarttyDec *h) {
  if (!h) return;
  ylock_on(&h->lock);
  for (int i = 0; i < 3; i++) h->ring[i].head = h->ring[i].tail = 0;
  ylock_off(&h->lock);
}

static int drain(Ring *r, YarttyChar *out, int max) {
  int n = 0;
  while (n < max && r->tail != r->head) {
    out[n++] = r->c[r->tail];
    r->tail = (r->tail + 1) % RING_N;
  }
  return n;
}

YARTTY_API int YARTTY_CALL yartty_read_chars(YarttyDec *h, int decoder, YarttyChar *out, int max) {
  if (!h || !out || max <= 0) return 0;
  int n = 0;
  ylock_on(&h->lock);
  if (decoder >= 0 && decoder < 3) n = drain(&h->ring[decoder], out, max);
  else if (decoder == -1)
    for (int d = 0; d < 3 && n < max; d++) n += drain(&h->ring[d], out + n, max - n);
  ylock_off(&h->lock);
  return n;
}

YARTTY_API int YARTTY_CALL yartty_read(YarttyDec *h, int decoder, char *buf, int bufsize) {
  if (!buf || bufsize <= 0) return 0;
  buf[0] = 0;
  if (!h || decoder < 0 || decoder > 2) return 0;
  int n = 0;
  ylock_on(&h->lock);
  Ring *r = &h->ring[decoder];
  while (n < bufsize - 1 && r->tail != r->head) {
    buf[n++] = (char)r->c[r->tail].ch;
    r->tail = (r->tail + 1) % RING_N;
  }
  buf[n] = 0;
  ylock_off(&h->lock);
  return n;
}

YARTTY_API int YARTTY_CALL yartty_status(YarttyDec *h, YarttyStatus *st) {
  if (!h || !st) return -1;
  memset(st, 0, sizeof *st);
  ylock_on(&h->lock);
  RttyDec *ref = h->dec[0] ? h->dec[0] : h->dec[1];
  if (ref) {
    RttyStatus s;
    rtty_status(ref, &s);
    st->acquired = s.acquired;
    st->squelch_open = s.sq_open;
    st->centre_hz = s.centre_hz;
    st->snr_db = s.snr_db;
    st->quality = s.quality;
    st->reversed = s.reversed;
    st->figures = s.fig;
  }
  st->peak = h->peak;
  h->peak = 0;
  st->deep_state = h->deep_state;
#ifdef YARTTY_DEEP
  if (h->deep) st->deep_lag_ms = (int)(deep_mean_lag(h->deep) * 1000.0);
#endif
  st->sample_rate = h->rate;
  ylock_off(&h->lock);
  return 0;
}

YARTTY_API int YARTTY_CALL yartty_spectrum(YarttyDec *h, float *bins, int max) {
  if (!h || !bins || max < SPEC_N / 2) return 0;
  int r = 0;
  ylock_on(&h->lock);
  if (h->bins_new) {
    memcpy(bins, h->bins, sizeof h->bins);
    h->bins_new = 0;
    r = SPEC_N / 2;
  }
  ylock_off(&h->lock);
  return r;
}

YARTTY_API int YARTTY_CALL yartty_set_callsign_list(YarttyDec *h, const char *path) {
  if (!h) return -1;
#ifdef YARTTY_DEEP
  Scp *scp = NULL;
  DeepLex *lex = NULL;
  int n = 0;
  if (path && *path) {
    scp = scp_load(path);
    if (!scp) { set_err("cannot read callsign list %s", path); return -1; }
    n = scp_count(scp);
    lex = deeplex_new(scp);
  }
  ylock_on(&h->infer_lock);
  ylock_on(&h->lock);
  if (h->deep) deep_set_lexicon(h->deep, lex, 4.0, 2, 2.0);
  DeepLex *old_lex = h->lex;
  Scp *old_scp = h->scp;
  h->lex = lex;
  h->scp = scp;
  ylock_off(&h->lock);
  ylock_off(&h->infer_lock);
  if (old_lex) deeplex_free(old_lex);
  if (old_scp) scp_free(old_scp);
  return n;
#else
  (void)path;
  return 0;
#endif
}

/* ---- transmit --------------------------------------------------------------- */

YARTTY_API int YARTTY_CALL yartty_tx_sendable(int c) { return rtx_sendable(c); }

YARTTY_API int YARTTY_CALL yartty_baudot(const char *text, int usos, unsigned char *codes, int *ascii,
                                         int max) {
  if (!text) return 0;
  RttyTx *t = rtx_new(usos);
  if (!t) return -1;
  rtx_begin(t);
  const char *p = text;
  int n = 0;
  for (;;) {
    while (*p && rtx_count(t) < 4000) rtx_put(t, (unsigned char)*p++);
    int a = 0;
    const int c = rtx_next_code(t, 1, &a);
    if (c < 0) {
      if (*p) continue;
      break;
    }
    if (codes && n < max) codes[n] = (unsigned char)c;
    if (ascii && n < max) ascii[n] = a;
    n++;
  }
  rtx_free(t);
  return n;
}

YARTTY_API int YARTTY_CALL yartty_tx_afsk_ex(const char *text, int sample_rate, double mark_hz,
                                             double space_hz, double baud, double stop_bits,
                                             double lead_s, double tail_s, float amplitude,
                                             int usos, float *out, int max) {
  if (!text || sample_rate < 4000 || mark_hz <= 0 || space_hz <= 0 || baud < 10) return -1;
  AfskParams ap = { sample_rate, mark_hz, space_hz, baud, stop_bits > 0 ? stop_bits : 1.5,
                    lead_s >= 0 ? lead_s : 0.1, tail_s >= 0 ? tail_s : 0.02,
                    amplitude > 0 ? amplitude : 0.8 };
  RttyTx *t = rtx_new(usos);
  Afsk *a = afsk_new(&ap);
  if (!t || !a) { rtx_free(t); afsk_free(a); return -1; }
  rtx_begin(t);
  afsk_start(a);
  const char *p = text;
  float buf[256];
  long total = 0;
  for (;;) {
    while (*p && rtx_count(t) < 4000) rtx_put(t, (unsigned char)*p++);
    /* end only once the whole text is queued */
    const int more = afsk_render(a, t, *p == 0, buf, 256, NULL, NULL, 0);
    int k = 256;
    if (!more) while (k > 0 && buf[k - 1] == 0.0f) k--;   /* trailing silence */
    for (int i = 0; i < k; i++) {
      if (out && total < max) out[total] = buf[i];
      total++;
    }
    if (!more) break;
    if (total > 0x7fffff00L) break;
  }
  rtx_free(t);
  afsk_free(a);
  return (int)total;
}

YARTTY_API int YARTTY_CALL yartty_tx_afsk(const char *text, int sample_rate, double mark_hz,
                                          double space_hz, double baud, float *out, int max) {
  return yartty_tx_afsk_ex(text, sample_rate, mark_hz, space_hz, baud, 1.5, 0.1, 0.02, 0.8f,
                           TX_USOS_ON, out, max);
}

/* ---- sound card (miniaudio) ------------------------------------------- */

static ma_context g_ctx;
static int g_ctx_ok;
static ma_device_info *g_cap, *g_play;   /* copies of the lists */
static ma_uint32 g_ncap, g_nplay;

/* global lock held */
static int ctx_ready_locked(void) {
  if (g_ctx_ok) return 1;
  if (ma_context_init(NULL, 0, NULL, &g_ctx) != MA_SUCCESS) {
    set_err("audio: no backend%s", "");
    return 0;
  }
  g_ctx_ok = 1;
  return 1;
}
static int refresh_locked(void) {
  if (!ctx_ready_locked()) return -1;
  ma_device_info *pi, *ci;
  ma_uint32 np, nc;
  if (ma_context_get_devices(&g_ctx, &pi, &np, &ci, &nc) != MA_SUCCESS) {
    set_err("audio: cannot list devices%s", "");
    return -1;
  }
  free(g_cap); free(g_play);
  g_cap = malloc(sizeof(ma_device_info) * (nc ? nc : 1));
  g_play = malloc(sizeof(ma_device_info) * (np ? np : 1));
  if (!g_cap || !g_play) { g_ncap = g_nplay = 0; return -1; }
  memcpy(g_cap, ci, sizeof(ma_device_info) * nc);
  memcpy(g_play, pi, sizeof(ma_device_info) * np);
  g_ncap = nc; g_nplay = np;
  return 0;
}
static int ensure_list_locked(void) {
  if (g_cap && g_play) return 0;
  return refresh_locked();
}

YARTTY_API int YARTTY_CALL yartty_audio_refresh(void) {
  glock_on();
  const int r = refresh_locked();
  glock_off();
  return r;
}
YARTTY_API int YARTTY_CALL yartty_capture_device_count(void) {
  glock_on();
  const int r = ensure_list_locked() ? -1 : (int)g_ncap;
  glock_off();
  return r;
}
YARTTY_API int YARTTY_CALL yartty_playback_device_count(void) {
  glock_on();
  const int r = ensure_list_locked() ? -1 : (int)g_nplay;
  glock_off();
  return r;
}
static int dev_name(int play, int index, char *buf, int bufsize, int *is_default) {
  glock_on();
  int r = -1;
  if (!ensure_list_locked()) {
    const ma_device_info *l = play ? g_play : g_cap;
    const int n = (int)(play ? g_nplay : g_ncap);
    if (index >= 0 && index < n) {
      if (buf && bufsize > 0) snprintf(buf, (size_t)bufsize, "%s", l[index].name);
      if (is_default) *is_default = l[index].isDefault ? 1 : 0;
      r = 0;
    }
  }
  glock_off();
  return r;
}
YARTTY_API int YARTTY_CALL yartty_capture_device_name(int index, char *buf, int bufsize, int *is_default) {
  return dev_name(0, index, buf, bufsize, is_default);
}
YARTTY_API int YARTTY_CALL yartty_playback_device_name(int index, char *buf, int bufsize, int *is_default) {
  return dev_name(1, index, buf, bufsize, is_default);
}
YARTTY_API const char *YARTTY_CALL yartty_audio_backend(void) {
  glock_on();
  const char *s = ctx_ready_locked() ? ma_get_backend_name(g_ctx.backend) : "none";
  glock_off();
  return s;
}

static void on_capture(ma_device *dev, void *out, const void *in, ma_uint32 n) {
  (void)out;
  YarttyDec *h = dev->pUserData;
  const float *x = in;
  float mono[1024];
  while (n > 0) {
    const ma_uint32 m = n > 1024 ? 1024 : n;
    for (ma_uint32 i = 0; i < m; i++) {
      const float l = x[2 * i], r = x[2 * i + 1];
      mono[i] = h->channel == 1 ? l : h->channel == 2 ? r : 0.5f * (l + r);
    }
    yartty_process(h, mono, (int)m);
    x += 2 * m;
    n -= m;
  }
}

YARTTY_API int YARTTY_CALL yartty_capture_start(YarttyDec *h, int index, int channel) {
  if (!h) return -1;
  yartty_capture_stop(h);
  glock_on();
  if (ensure_list_locked()) { glock_off(); return -1; }
  ma_device_config c = ma_device_config_init(ma_device_type_capture);
  if (index >= 0) {
    if (index >= (int)g_ncap) { glock_off(); set_err("audio: no capture device %s", "at that index"); return -1; }
    c.capture.pDeviceID = &g_cap[index].id;
  }
  c.capture.format = ma_format_f32;
  c.capture.channels = 2;
  c.sampleRate = (ma_uint32)h->rate;
  c.periodSizeInMilliseconds = 20;
  c.dataCallback = on_capture;
  c.pUserData = h;
  h->channel = channel;
  const ma_result r = ma_device_init(&g_ctx, &c, &h->dev);
  glock_off();
  if (r != MA_SUCCESS) { set_err("audio: cannot open the capture device (%s)", ma_result_description(r)); return -1; }
  if (ma_device_start(&h->dev) != MA_SUCCESS) {
    ma_device_uninit(&h->dev);
    set_err("audio: cannot start the capture device%s", "");
    return -1;
  }
  h->dev_on = 1;
  return 0;
}
YARTTY_API void YARTTY_CALL yartty_capture_stop(YarttyDec *h) {
  if (!h || !h->dev_on) return;
  ma_device_uninit(&h->dev);
  h->dev_on = 0;
}
YARTTY_API int YARTTY_CALL yartty_capture_running(YarttyDec *h) { return h && h->dev_on; }

/* playback: one global stream */
static ma_device g_pdev;
static int g_pdev_on;
static float *g_pbuf;
static long g_plen;
static volatile long g_ppos;
static int g_pch;

static void on_play(ma_device *dev, void *out, const void *in, ma_uint32 n) {
  (void)dev; (void)in;
  float *o = out;
  for (ma_uint32 i = 0; i < n; i++) {
    float v = 0.0f;
    if (g_ppos < g_plen) v = g_pbuf[g_ppos++];
    o[2 * i] = g_pch == 2 ? 0.0f : v;
    o[2 * i + 1] = g_pch == 1 ? 0.0f : v;
  }
}

YARTTY_API void YARTTY_CALL yartty_play_stop(void) {
  glock_on();
  if (g_pdev_on) { ma_device_uninit(&g_pdev); g_pdev_on = 0; }
  free(g_pbuf);
  g_pbuf = NULL;
  g_plen = g_ppos = 0;
  glock_off();
}

YARTTY_API int YARTTY_CALL yartty_play(int index, int sample_rate, const float *samples, int n, int channel) {
  if (!samples || n <= 0 || sample_rate < 4000) return -1;
  yartty_play_stop();
  glock_on();
  if (ensure_list_locked()) { glock_off(); return -1; }
  g_pbuf = malloc(sizeof(float) * (size_t)n);
  if (!g_pbuf) { glock_off(); return -1; }
  memcpy(g_pbuf, samples, sizeof(float) * (size_t)n);
  g_plen = n;
  g_ppos = 0;
  g_pch = channel;
  ma_device_config c = ma_device_config_init(ma_device_type_playback);
  if (index >= 0) {
    if (index >= (int)g_nplay) { glock_off(); set_err("audio: no playback device %s", "at that index"); return -1; }
    c.playback.pDeviceID = &g_play[index].id;
  }
  c.playback.format = ma_format_f32;
  c.playback.channels = 2;
  c.sampleRate = (ma_uint32)sample_rate;
  c.periodSizeInMilliseconds = 20;
  c.dataCallback = on_play;
  ma_result r = ma_device_init(&g_ctx, &c, &g_pdev);
  if (r == MA_SUCCESS) {
    g_pdev_on = 1;
    r = ma_device_start(&g_pdev);
  }
  glock_off();
  if (r != MA_SUCCESS) {
    set_err("audio: cannot play (%s)", ma_result_description(r));
    yartty_play_stop();
    return -1;
  }
  return 0;
}

YARTTY_API int YARTTY_CALL yartty_play_busy(void) { return g_pdev_on && g_ppos < g_plen; }
