/* test_yadenoise — checks and measurements for yadenoise.
 *   test_yadenoise selftest            bypass = exact delay, noise reduced, CPU per frame
 *   test_yadenoise file in.f32 out.f32 [wet 0..1] [active 0|1]   48 kHz mono float raw
 *   test_yadenoise devices             list the sound cards
 *   test_yadenoise monitor [seconds] [push]   default input → RNNoise → default output
 *                                      (push: no capture, 12 kHz samples pushed as from a LAN radio)
 * SPDX-License-Identifier: GPL-3.0-or-later */
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <math.h>
#include "yadenoise.h"

static unsigned rng = 12345u;
static float urand(void) { rng = rng * 1664525u + 1013904223u; return (float)((rng >> 8) & 0xFFFFFF) / 16777216.0f - 0.5f; }

static double rms(const float *x, int n) { double s = 0; for (int i = 0; i < n; i++) s += (double)x[i] * x[i]; return sqrt(s / (n > 0 ? n : 1)); }

static int selftest(void) {
  const int n = 48000 * 10;
  float *x = malloc(sizeof(float) * n), *y = malloc(sizeof(float) * n);
  YadnState *h = yadn_create();
  if (!x || !y || !h) { puts("create failed"); return 1; }
  int fail = 0;
  /* 1) bypass: out = in delayed by 2*FRAME-1 */
  for (int i = 0; i < n; i++) x[i] = 0.3f * sinf(2 * 3.14159265f * 1000.0f * i / 48000.0f);
  yadn_set_active(h, 0);
  yadn_process(h, x, y, 48000);   /* settle the cross-fade */
  yadn_process(h, x + 48000, y + 48000, n - 48000);
  const int d = 2 * YADN_FRAME - 1;
  double err = 0;
  for (int i = 48000 + d; i < n; i++) err = fmax(err, fabs(y[i] - x[i - d]));
  printf("bypass: delay %d samples (%.1f ms), max error %.2g\n", d, d / 48.0, err);
  if (err > 1e-6) { puts("FAIL bypass"); fail = 1; }
  /* 2) noise only: RNNoise must lower it */
  for (int i = 0; i < n; i++) x[i] = 0.1f * urand();
  yadn_set_active(h, 1); yadn_set_mix(h, 1.0f);
  yadn_process(h, x, y, n);
  const double gin = rms(x + 48000, n - 48000), gout = rms(y + 48000, n - 48000);
  printf("white noise alone: %.1f dB\n", 20 * log10(gout / gin));
  if (gout > gin * 0.3) { puts("FAIL noise"); fail = 1; }
  YadnStats st; yadn_stats(h, &st);
  printf("RNNoise: %.0f us per 10 ms frame = %.2f %% of one core (peak %.0f us), %lld frames, %s\n",
         st.avg_us, st.cpu_pct, st.peak_us, st.frames, yadn_version());
  yadn_destroy(h); free(x); free(y);
  puts(fail ? "selftest FAILED" : "selftest ok");
  return fail;
}

static int file(int argc, char **argv) {
  FILE *f = fopen(argv[2], "rb");
  if (!f) { perror(argv[2]); return 1; }
  fseek(f, 0, SEEK_END); long n = ftell(f) / 4; fseek(f, 0, SEEK_SET);
  float *x = malloc(sizeof(float) * (n + 1)), *y = malloc(sizeof(float) * (n + 1));
  if (fread(x, 4, (size_t)n, f) != (size_t)n) { fclose(f); return 1; }
  fclose(f);
  YadnState *h = yadn_create();
  yadn_set_mix(h, argc > 4 ? (float)atof(argv[4]) : 1.0f);
  yadn_set_active(h, argc > 5 ? atoi(argv[5]) : 1);
  yadn_process(h, x, y, (int)n);
  YadnStats st; yadn_stats(h, &st);
  fprintf(stderr, "%.0f us/frame = %.2f %% of one core, peak %.0f us, VAD %.2f\n", st.avg_us, st.cpu_pct, st.peak_us, st.vad);
  f = fopen(argv[3], "wb"); fwrite(y, 4, (size_t)n, f); fclose(f);
  yadn_destroy(h);
  return 0;
}

#if defined(_WIN32)
#  include <windows.h>
static void sleep_ms(int ms) { Sleep((DWORD)ms); }
#else
#  include <time.h>
static void sleep_ms(int ms) { struct timespec t = { ms / 1000, (ms % 1000) * 1000000L }; nanosleep(&t, NULL); }
#endif

static int argc_buf = 30;
static int monitor(int seconds, int push) {
  YadnState *h = yadn_create();
  if (yadn_monitor_start(h, push ? NULL : "", 0, "", argc_buf) != 0) { printf("monitor: %s\n", yadn_last_error()); yadn_destroy(h); return 1; }
  float x[120];
  for (int t = 0; t < seconds * 100; t++) {   /* every 10 ms */
    if (push) { for (int i = 0; i < 120; i++) x[i] = 0.05f * urand(); yadn_push(h, x, 120, 12000); }
    sleep_ms(10);
  }
  YadnStats st; yadn_stats(h, &st);
  printf("monitor (%s, %s): %lld frames in %d s, %.0f us/frame = %.2f %% CPU, latency ~%.0f ms, underruns %d, overruns %d\n",
         push ? "push 12 kHz" : "capture", yadn_audio_backend(), st.frames, seconds, st.avg_us, st.cpu_pct, st.latency_ms, st.underruns, st.overruns);
  yadn_monitor_stop(h);
  yadn_destroy(h);
  return st.frames > 0 ? 0 : 1;
}

int main(int argc, char **argv) {
  if (argc > 4) argc_buf = atoi(argv[4]);
  if (argc > 1 && !strcmp(argv[1], "monitor")) return monitor(argc > 2 ? atoi(argv[2]) : 3, argc > 3 && !strcmp(argv[3], "push"));
  if (argc > 1 && !strcmp(argv[1], "file") && argc > 3) return file(argc, argv);
  if (argc > 1 && !strcmp(argv[1], "devices")) {
    char b[256];
    printf("backend %s\n", yadn_audio_backend());
    for (int i = 0; i < yadn_capture_device_count(); i++) { yadn_capture_device_name(i, b, sizeof b); printf("in  %d: %s\n", i, b); }
    for (int i = 0; i < yadn_playback_device_count(); i++) { yadn_playback_device_name(i, b, sizeof b); printf("out %d: %s\n", i, b); }
    return 0;
  }
  return selftest();
}
