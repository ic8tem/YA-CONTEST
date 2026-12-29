/* test_yartty.c — checks the yartty API:
 *   test_yartty loop                      TX → RX loopback (AFSK, Baudot)
 *   test_yartty dir DIR [decoders] [lowcpu]   every WAV in DIR/manifest.csv,
 *                                         CER per decoder vs NN_name.txt
 *   test_yartty wav FILE.wav [mark space baud]   print what A, B, C read
 *   test_yartty devices                   list sound-card devices
 * env YARTTY_RT=4: feed at 4x real time, decoder C on its worker thread.
 * GPL-3.0-or-later. */
#include "yartty.h"
#include <ctype.h>
#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

/* ---- WAV ------------------------------------------------------------------- */
static short *read_wav(const char *path, int *frames, int *ch, int *rate) {
  FILE *f = fopen(path, "rb");
  if (!f) return NULL;
  unsigned char h[12];
  int bits = 0;
  if (fread(h, 1, 12, f) != 12 || memcmp(h, "RIFF", 4)) { fclose(f); return NULL; }
  long len = 0;
  for (;;) {
    unsigned char c[8];
    if (fread(c, 1, 8, f) != 8) { fclose(f); return NULL; }
    len = c[4] | (c[5] << 8) | (c[6] << 16) | ((long)c[7] << 24);
    if (!memcmp(c, "fmt ", 4)) {
      unsigned char b[64];
      long k = len < 64 ? len : 64;
      if (fread(b, 1, (size_t)k, f) != (size_t)k) { fclose(f); return NULL; }
      if (len > k) fseek(f, len - k, SEEK_CUR);
      *ch = b[2] | (b[3] << 8);
      *rate = b[4] | (b[5] << 8) | (b[6] << 16) | (b[7] << 24);
      bits = b[14] | (b[15] << 8);
    } else if (!memcmp(c, "data", 4)) break;
    else fseek(f, len + (len & 1), SEEK_CUR);
  }
  if (bits != 16) { fclose(f); return NULL; }
  short *s = malloc((size_t)len + 4);
  const size_t got = fread(s, 1, (size_t)len, f);
  fclose(f);
  *frames = (int)(got / (2 * (size_t)*ch));
  return s;
}

/* ---- scoring (as IonoTTY's tools/score.py: whitespace collapsed, CER) ---- */
static char *norm(const char *s) {
  size_t n = strlen(s);
  char *o = malloc(n + 1);
  size_t k = 0;
  int sp = 1;
  for (size_t i = 0; i < n; i++) {
    int c = toupper((unsigned char)s[i]);
    if (c == '\r' || c == '\n' || c == ' ' || c == '\t') {
      if (!sp) { o[k++] = ' '; sp = 1; }
    } else { o[k++] = (char)c; sp = 0; }
  }
  while (k && o[k - 1] == ' ') k--;
  o[k] = 0;
  return o;
}
static int edit(const char *a, const char *b) {
  const int la = (int)strlen(a), lb = (int)strlen(b);
  int *prev = malloc(sizeof(int) * (lb + 1)), *cur = malloc(sizeof(int) * (lb + 1));
  for (int j = 0; j <= lb; j++) prev[j] = j;
  for (int i = 1; i <= la; i++) {
    cur[0] = i;
    for (int j = 1; j <= lb; j++) {
      int v = prev[j] + 1;
      if (cur[j - 1] + 1 < v) v = cur[j - 1] + 1;
      if (prev[j - 1] + (a[i - 1] != b[j - 1]) < v) v = prev[j - 1] + (a[i - 1] != b[j - 1]);
      cur[j] = v;
    }
    int *t = prev; prev = cur; cur = t;
  }
  const int r = prev[lb];
  free(prev); free(cur);
  return r;
}
static double cer(const char *ref, const char *cop) {
  char *r = norm(ref), *c = norm(cop);
  const double v = (double)edit(r, c) / (strlen(r) ? strlen(r) : 1);
  free(r); free(c);
  return v;
}
static char *slurp(const char *path) {
  FILE *f = fopen(path, "rb");
  if (!f) return NULL;
  fseek(f, 0, SEEK_END);
  long n = ftell(f);
  fseek(f, 0, SEEK_SET);
  char *s = malloc((size_t)n + 1);
  n = (long)fread(s, 1, (size_t)n, f);
  s[n] = 0;
  fclose(f);
  return s;
}

/* YARTTY_RT=<speed>: feed at that many times real time, decoder C on its
 * worker thread (as in the application) instead of inline */
static double g_rt;
#ifdef _WIN32
#include <windows.h>
static void sleep_us(long us) { Sleep((DWORD)(us / 1000)); }
#else
#include <time.h>
static void sleep_us(long us) { struct timespec t = { us / 1000000, (us % 1000000) * 1000 }; nanosleep(&t, NULL); }
#endif

/* decode one file with the API; texts[3] malloc'd */
static int decode(const char *path, double mark, double space, double baud, int rev, int decs,
                  int flags, char *texts[3], double *mean_conf) {
  int frames, ch, rate;
  short *s = read_wav(path, &frames, &ch, &rate);
  if (!s) { fprintf(stderr, "%s: cannot read\n", path); return -1; }
  YarttyDec *h = yartty_create(rate, mark, space, baud, decs,
                               flags | (g_rt ? 0 : YARTTY_F_DEEP_INLINE) | (rev ? YARTTY_F_REVERSE : 0));
  if (!h) { free(s); return -1; }
  size_t cap[3] = { 4096, 4096, 4096 }, len[3] = { 0, 0, 0 };
  double csum[3] = { 0, 0, 0 };
  for (int d = 0; d < 3; d++) { texts[d] = malloc(cap[d]); texts[d][0] = 0; }
  YarttyChar buf[1024];
  for (int pos = 0; pos <= frames; pos += 4096) {
    if (pos < frames) {
      const int m = frames - pos > 4096 ? 4096 : frames - pos;
      yartty_process_s16(h, s + (size_t)pos * ch, m, ch);
      if (g_rt) sleep_us((long)(1e6 * m / rate / g_rt));   /* g_rt × real time */
    } else yartty_flush(h);
    for (int d = 0; d < 3; d++) {
      int n;
      while ((n = yartty_read_chars(h, d, buf, 1024)) > 0) {
        for (int i = 0; i < n; i++) {
          if (len[d] + 2 >= cap[d]) texts[d] = realloc(texts[d], cap[d] *= 2);
          texts[d][len[d]++] = (char)buf[i].ch;
          csum[d] += buf[i].confidence;
        }
        texts[d][len[d]] = 0;
      }
    }
    if (pos >= frames) break;
  }
  for (int d = 0; d < 3; d++) mean_conf[d] = len[d] ? csum[d] / len[d] : 0;
  YarttyStatus st;
  yartty_status(h, &st);
  if (decs & YARTTY_DEC_C && st.deep_state != 1) mean_conf[2] = -st.deep_state;
  yartty_destroy(h);
  free(s);
  return 0;
}

static int run_dir(const char *dir, int decs, int flags) {
  char p[2048];
  snprintf(p, sizeof p, "%s/manifest.csv", dir);
  FILE *m = fopen(p, "r");
  if (!m) { perror(p); return 1; }
  char line[1024];
  double tot[3] = { 0, 0, 0 };
  int nf = 0;
  printf("%-44s %8s %8s %8s\n", "file", "CER A", "CER B", "CER C");
  if (!fgets(line, sizeof line, m)) return 1;   /* header: find the columns */
  int ib = -1, im = -1, is = -1, ip = -1, col = 0;
  for (char *tk = strtok(line, ",\r\n"); tk; tk = strtok(NULL, ",\r\n"), col++) {
    if (!strcmp(tk, "baud")) ib = col;
    else if (!strcmp(tk, "mark_hz")) im = col;
    else if (!strcmp(tk, "space_hz")) is = col;
    else if (!strcmp(tk, "polarity")) ip = col;
  }
  if (ib < 0 || im < 0 || is < 0) { fprintf(stderr, "manifest: no baud/mark_hz/space_hz\n"); return 1; }
  while (fgets(line, sizeof line, m)) {
    char file[256] = "", pol[32] = "normal";
    double baud = 45.45, mark = 2125, space = 2295;
    col = 0;
    for (char *q = line, *e; q && *q; q = e ? e + 1 : NULL, col++) {
      e = strchr(q, ',');
      const int len = e ? (int)(e - q) : (int)strcspn(q, "\r\n");
      if (col == 0) snprintf(file, sizeof file, "%.*s", len, q);
      else if (col == ib) baud = atof(q);
      else if (col == im) mark = atof(q);
      else if (col == is) space = atof(q);
      else if (col == ip) snprintf(pol, sizeof pol, "%.*s", len, q);
    }
    if (strlen(file) < 5) continue;
    char wav[2048], ref[2048];
    snprintf(wav, sizeof wav, "%s/%s", dir, file);
    snprintf(ref, sizeof ref, "%s/%.*s.txt", dir, (int)(strlen(file) - 4), file);
    char *r = slurp(ref);
    if (!r) continue;
    char *t[3];
    double mc[3];
    if (decode(wav, mark, space, baud, !strcmp(pol, "reversed"), decs, flags, t, mc)) { free(r); continue; }
    printf("%-44s", file);
    for (int d = 0; d < 3; d++) {
      if (!(decs & (1 << d))) { printf(" %8s", "-"); continue; }
      if (d == 2 && mc[2] < 0) { printf(" %8s", mc[2] == -2 ? "n/a" : "nonet"); continue; }
      const double c = cer(r, t[d]);
      tot[d] += c;
      printf(" %7.1f%%", 100 * c);
    }
    printf("\n");
    if (getenv("YARTTY_SHOW")) for (int d = 0; d < 3; d++) printf("  [%c] %s\n", 'A' + d, t[d]);
    fflush(stdout);
    nf++;
    for (int d = 0; d < 3; d++) free(t[d]);
    free(r);
  }
  fclose(m);
  if (nf) printf("%-44s %7.1f%% %7.1f%% %7.1f%%   (mean CER, n/a for C counted as 0)\n", "MEAN",
                 100 * tot[0] / nf, 100 * tot[1] / nf, 100 * tot[2] / nf);
  return 0;
}

static int loopback(void) {
  const char *msg = "CQ TEST IK2ABC IK2ABC 599 001 5NN 73/? TU\r\n";
  int fail = 0;
  /* Baudot */
  unsigned char codes[256];
  int ascii[256];
  const int nb = yartty_baudot("RY 599 ABC", YARTTY_USOS_ON, codes, ascii, 256);
  printf("baudot(\"RY 599 ABC\") = %d codes:", nb);
  for (int i = 0; i < nb; i++) printf(" %02X%s", codes[i], ascii[i] ? "" : "*");
  printf("   (* = shift)\n");
  /* expected (USOS on: a space returns to letters): LTRS R Y SPACE FIGS 5 9 9 SPACE A B C */
  static const unsigned char want[] = { 0x1F, 0x0A, 0x15, 0x04, 0x1B, 0x10, 0x18, 0x18, 0x04, 0x03, 0x19, 0x0E };
  if (nb != (int)sizeof want || memcmp(codes, want, sizeof want)) { printf("  BAUDOT MISMATCH\n"); fail = 1; }
  const int rates[] = { 11025, 48000 };
  for (int ri = 0; ri < 2; ri++) {
    const int rate = rates[ri];
    const int n = yartty_tx_afsk(msg, rate, 2125, 2295, 45.45, NULL, 0);
    float *x = calloc((size_t)n + rate * 2, sizeof(float));
    const int n2 = yartty_tx_afsk(msg, rate, 2125, 2295, 45.45, x, n);
    YarttyDec *h = yartty_create(rate, 2125, 2295, 45.45, YARTTY_DEC_A | YARTTY_DEC_B, YARTTY_F_AFC | YARTTY_F_UOS);
    yartty_process(h, x, n + rate * 2);   /* + 2 s silence */
    char a[512], b[512];
    yartty_read(h, 0, a, sizeof a);
    yartty_read(h, 1, b, sizeof b);
    YarttyStatus st;
    yartty_status(h, &st);
    printf("AFSK @%d: %d samples (%.2f s, sized %d), A read \"%s\" B read \"%s\" snr %.1f dB\n", rate, n2,
           (double)n2 / rate, n, a, b, st.snr_db);
    char *na = norm(a), *nm = norm(msg);
    if (!strstr(na, "IK2ABC IK2ABC 599 001 5NN 73/? TU")) { printf("  LOOPBACK MISMATCH\n"); fail = 1; }
    free(na); free(nm);
    yartty_destroy(h);
    free(x);
  }
  /* raw tap (ABI 2): a capture-only handle (no decoders) keeps the last 2 s */
  {
    const int rate = 8000;
    YarttyDec *h = yartty_create(rate, 2125, 2295, 45.45, 0, 0);
    float in[3000], out[20000];
    for (int i = 0; i < 3000; i++) in[i] = (float)i;
    yartty_process(h, in, 3000);
    int got = yartty_capture_read_raw(h, out, 1000);
    int ok = got == 1000 && out[0] == 0.0f && out[999] == 999.0f;
    got = yartty_capture_read_raw(h, out, 20000);
    ok = ok && got == 2000 && out[0] == 1000.0f && out[1999] == 2999.0f;
    for (int k = 0; k < 7; k++) yartty_process(h, in, 3000);   /* 21000 > 16000: overflow */
    got = yartty_capture_read_raw(h, out, 20000);
    ok = ok && got == 2 * rate && out[got - 1] == 2999.0f && yartty_capture_read_raw(h, out, 10) == 0;
    printf("raw tap: %s\n", ok ? "ok" : "MISMATCH");
    if (!ok) fail = 1;
    yartty_destroy(h);
  }
  printf("loopback %s\n", fail ? "FAILED" : "ok");
  return fail;
}

int main(int argc, char **argv) {
  printf("%s, ABI %d, decoder C: %s (%s)\n", yartty_version(), yartty_abi(),
         yartty_deep_available() ? "available" : "NOT available", yartty_deep_info());
  if (getenv("YARTTY_RT")) g_rt = atof(getenv("YARTTY_RT"));
  if (argc < 2 || !strcmp(argv[1], "loop")) return loopback();
  if (!strcmp(argv[1], "dir") && argc > 2) {
    int decs = argc > 3 ? atoi(argv[3]) : YARTTY_DEC_ALL;
    int flags = YARTTY_F_AFC | YARTTY_F_UOS | (argc > 4 && atoi(argv[4]) ? YARTTY_F_DEEP_LOWCPU : 0);
    return run_dir(argv[2], decs, flags);
  }
  if (!strcmp(argv[1], "wav") && argc > 2) {
    double mark = argc > 3 ? atof(argv[3]) : 2125, space = argc > 4 ? atof(argv[4]) : 2295;
    double baud = argc > 5 ? atof(argv[5]) : 45.45;
    char *t[3];
    double mc[3];
    if (decode(argv[2], mark, space, baud, 0, YARTTY_DEC_ALL, YARTTY_F_AFC | YARTTY_F_UOS, t, mc)) return 1;
    for (int d = 0; d < 3; d++) printf("[%c] (mean conf %.2f)\n%s\n", 'A' + d, mc[d], t[d]);
    return 0;
  }
  if (!strcmp(argv[1], "devices")) {
    printf("backend %s\n", yartty_audio_backend());
    const int nc = yartty_capture_device_count(), np = yartty_playback_device_count();
    char name[256];
    int def;
    printf("capture %d:\n", nc);
    for (int i = 0; i < nc; i++) { yartty_capture_device_name(i, name, sizeof name, &def); printf(" %d %s%s\n", i, name, def ? " (default)" : ""); }
    printf("playback %d:\n", np);
    for (int i = 0; i < np; i++) { yartty_playback_device_name(i, name, sizeof name, &def); printf(" %d %s%s\n", i, name, def ? " (default)" : ""); }
    if (nc < 0) printf("error: %s\n", yartty_last_error());
    return 0;
  }
  fprintf(stderr, "usage: test_yartty loop | dir DIR [decoders 1..7] [lowcpu 0/1] | wav FILE [mark space baud] | devices\n");
  return 2;
}
