/* YA-CONTEST — GPL-3.0-or-later
 * Ospite delle DLL ExtIO (interfaccia pubblica di Winrad/HDSDR): quasi tutte sono a 32 bit e YA-CONTEST è a 64 bit,
 * quindi girano in questo piccolo processo (yaextio32.exe o yaextio64.exe secondo la DLL). Così un blocco della DLL non
 * ferma il log. Nessuna DLL ExtIO è inclusa: è quella dell'utente, fornita dal costruttore del ricevitore.
 *
 * Uso: yaextio32.exe <ExtIO_xxx.dll> <frequenza Hz> <campioni/s se la DLL non li dice> <finestra 0|1> [file impostazioni]
 * stdin  (righe): "lo <Hz>", "gui <0|1>", "quit"; stdin chiuso = fine (YA-CONTEST non c'è più)
 * stdout (blocchi): uint32 magic 'YXIO', uint32 tipo, uint32 byte, dati
 *   1 = I/Q float32 alternati I,Q   2 = centro (int64 Hz)   3 = campioni/s (double)   4 = stato (UTF-8)   5 = errore (UTF-8)
 *   6 = pronto: nome del ricevitore (UTF-8)
 */
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <io.h>
#include <fcntl.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <stdint.h>

#define MAGIC 0x4F495859u
enum { T_IQ = 1, T_LO, T_RATE, T_STATUS, T_ERROR, T_READY };
enum { WM_LO = WM_APP + 1, WM_GUI, WM_END, WM_RATE, WM_LOCHG };

typedef int (*CB)(int cnt, int status, float iqoffs, void *iq);   /* senza __stdcall: come nella specifica */
typedef char (__stdcall *F_InitHW)(char *, char *, int *);        /* bool del C++: un byte */
typedef char (__stdcall *F_Bool)(void);
typedef void (__stdcall *F_Void)(void);
typedef int (__stdcall *F_Start)(long);
typedef int (__stdcall *F_Start64)(int64_t);
typedef int (__stdcall *F_SetLO)(long);
typedef int64_t (__stdcall *F_SetLO64)(int64_t);
typedef long (__stdcall *F_Long)(void);
typedef int64_t (__stdcall *F_I64)(void);
typedef void (__stdcall *F_SetCb)(CB);
typedef void (__stdcall *F_Version)(const char *, int, int);
typedef void (__stdcall *F_SetSetting)(int, const char *);
typedef int (__stdcall *F_GetSetting)(int, char *, char *);

static HANDLE out_h;
static HMODULE lib;
static DWORD main_tid;
static volatile LONG hwtype, block_n, running;
static F_Void pStop, pClose, pShow, pHide;
static F_SetLO pSetLO; static F_SetLO64 pSetLO64; static F_Long pGetLO, pGetSR; static F_I64 pGetLO64;
static F_GetSetting pGetSetting;
static const wchar_t *settings_file;

/* coda verso stdout: il flusso della DLL non aspetta mai YA-CONTEST (se resta indietro si butta un blocco) */
#define QCAP (16u << 20)
static unsigned char *q; static size_t q_head, q_len; static CRITICAL_SECTION q_cs; static HANDLE q_ev;

static void q_put(const void *d, size_t n)
{
    size_t tail = (q_head + q_len) % QCAP, a = QCAP - tail; if (a > n) a = n;
    memcpy(q + tail, d, a); memcpy(q, (const char *)d + a, n - a); q_len += n;
}

static void send_block(uint32_t type, const void *d, uint32_t n)
{
    uint32_t h[3]; h[0] = MAGIC; h[1] = type; h[2] = n;
    EnterCriticalSection(&q_cs);
    /* i blocchi I/Q lasciano sempre posto per i messaggi */
    if (q_len + sizeof h + n <= QCAP - (type == T_IQ ? 65536u : 0u)) { q_put(h, sizeof h); q_put(d, n); }
    LeaveCriticalSection(&q_cs);
    SetEvent(q_ev);
}

static DWORD WINAPI writer(LPVOID x)
{
    static unsigned char buf[1 << 18]; (void)x;
    for (;;) {
        size_t n; DWORD w, o = 0;
        EnterCriticalSection(&q_cs);
        n = q_len < sizeof buf ? q_len : sizeof buf;
        if (n) { size_t a = QCAP - q_head; if (a > n) a = n; memcpy(buf, q + q_head, a); memcpy(buf + a, q, n - a); q_head = (q_head + n) % QCAP; q_len -= n; }
        LeaveCriticalSection(&q_cs);
        if (!n) { WaitForSingleObject(q_ev, 200); continue; }
        while (o < n) { if (!WriteFile(out_h, buf + o, (DWORD)(n - o), &w, NULL)) { PostThreadMessageA(main_tid, WM_END, 0, 0); return 0; } o += w; }
    }
}

static void flush_out(void) { int i; for (i = 0; i < 100; i++) { size_t n; EnterCriticalSection(&q_cs); n = q_len; LeaveCriticalSection(&q_cs); if (!n) break; Sleep(10); } Sleep(30); }
static void text(uint32_t t, const char *s) { send_block(t, s, (uint32_t)strlen(s)); }
static void fail(const char *s) { text(T_ERROR, s); flush_out(); ExitProcess(2); }

/* nomi puliti (InitHW) oppure decorati (_InitHW@12) */
static FARPROC sym(const char *name, int bytes)
{
    char d[80]; FARPROC p = GetProcAddress(lib, name);
    if (!p) { sprintf(d, "_%s@%d", name, bytes); p = GetProcAddress(lib, d); }
    return p;
}

static int64_t get_lo(void) { return pGetLO64 ? pGetLO64() : pGetLO ? (int64_t)(unsigned long)pGetLO() : 0; }
static void send_lo(int64_t v) { send_block(T_LO, &v, 8); }
static void send_rate(double fallback) { double r = pGetSR ? (double)pGetSR() : 0; if (r <= 0) r = fallback; send_block(T_RATE, &r, 8); }

static int bytes_of(int t) { switch (t) { case 9: case 10: return 1; case 3: return 2; case 5: return 3; case 6: case 7: case 11: return 4; default: return 0; } }

static float *conv; static int conv_cap;
static int callback(int cnt, int status, float off, void *iq)
{
    int n, k, t = hwtype; const unsigned char *b = (const unsigned char *)iq; (void)off;
    if (cnt < 0) {
        switch (status) {
        case 3: text(T_STATUS, "errore segnalato dal ricevitore"); break;
        case 4: text(T_STATUS, "sovraccarico dell'ingresso"); break;
        case 0: text(T_STATUS, "ricevitore scollegato"); break;
        case 100: PostThreadMessageA(main_tid, WM_RATE, 0, 0); break;
        case 101: case 104: PostThreadMessageA(main_tid, WM_LOCHG, 0, 0); break;
        case 126: InterlockedExchange(&hwtype, 9); break;
        case 127: InterlockedExchange(&hwtype, 3); break;
        case 128: InterlockedExchange(&hwtype, 5); break;
        case 129: InterlockedExchange(&hwtype, 6); break;
        case 130: InterlockedExchange(&hwtype, 7); break;
        case 146: InterlockedExchange(&hwtype, 10); break;
        case 147: InterlockedExchange(&hwtype, 11); break;
        }
        return 0;
    }
    n = block_n; if (cnt > 0 && (n <= 0 || cnt < n)) n = cnt;
    if (!iq || n <= 0 || n > 1 << 22 || !bytes_of(t)) return 0;
    if (conv_cap < 2 * n) { free(conv); conv_cap = 2 * n; conv = (float *)malloc(conv_cap * sizeof(float)); if (!conv) { conv_cap = 0; return 0; } }
    for (k = 0; k < 2 * n; k++) {
        float v = 0;
        switch (t) {
        case 9: v = (b[k] - 127.5f) / 128.0f; break;
        case 10: v = ((const signed char *)b)[k] / 128.0f; break;
        case 3: v = ((const int16_t *)b)[k] / 32768.0f; break;
        case 5: { int32_t x = (int32_t)((uint32_t)b[3 * k] << 8 | (uint32_t)b[3 * k + 1] << 16 | (uint32_t)b[3 * k + 2] << 24); v = x / 2147483648.0f; break; }
        case 6: v = ((const int32_t *)b)[k] / 8388608.0f; break;
        case 7: v = ((const float *)b)[k]; break;
        case 11: v = ((const int32_t *)b)[k] / 2147483648.0f; break;
        }
        conv[k] = v;
    }
    send_block(T_IQ, conv, (uint32_t)(2 * n * sizeof(float)));
    return 0;
}

static void set_lo(int64_t hz)
{
    if (hz < 0) hz = 0;
    if (pSetLO64) pSetLO64(hz); else if (pSetLO) pSetLO((long)hz);
    { int64_t v = get_lo(); send_lo(v > 0 ? v : hz); }
}

static DWORD WINAPI reader(LPVOID x)
{
    char line[128]; int n = 0; char c; DWORD r; HANDLE in = (HANDLE)x;
    while (ReadFile(in, &c, 1, &r, NULL) && r == 1) {
        if (c != '\n') { if (n < 127) line[n++] = c; continue; }
        line[n] = 0; n = 0;
        if (!strncmp(line, "lo ", 3)) { int64_t v = _atoi64(line + 3); PostThreadMessageA(main_tid, WM_LO, (WPARAM)(uint32_t)v, (LPARAM)(int32_t)(v >> 32)); }
        else if (!strncmp(line, "gui ", 4)) PostThreadMessageA(main_tid, WM_GUI, line[4] == '1', 0);
        else if (!strncmp(line, "quit", 4)) break;
    }
    PostThreadMessageA(main_tid, WM_END, 0, 0);
    /* se la DLL non torna più, il processo si chiude lo stesso */
    Sleep(5000); ExitProcess(3);
}

/* impostazioni della DLL (guadagni, antenna…): righe "indice<TAB>valore" */
static void load_settings(void)
{
    F_SetSetting p = (F_SetSetting)sym("ExtIoSetSetting", 8); FILE *f; char l[1100];
    if (!p) return;
    p(-1, "");
    if (!settings_file || !(f = _wfopen(settings_file, L"rb"))) return;
    while (fgets(l, sizeof l, f)) { char *t = strchr(l, '\t'), *e; if (!t) continue; *t++ = 0; e = t + strcspn(t, "\r\n"); *e = 0; p(atoi(l), t); }
    fclose(f);
}

static void save_settings(void)
{
    static char d[4096], v[4096]; int i; FILE *f;
    if (!pGetSetting || !settings_file || !(f = _wfopen(settings_file, L"wb"))) return;
    for (i = 0; i < 1000; i++) { d[0] = v[0] = 0; if (pGetSetting(i, d, v) != 0) break; if (!strpbrk(v, "\r\n\t")) fprintf(f, "%d\t%s\n", i, v); }
    fclose(f);
}

int wmain(int argc, wchar_t **argv)
{
    HANDLE in_h; MSG m; char name[256] = "", model[256] = ""; int type = 0, n; int64_t lo; double fallback; wchar_t dir[1024], *s;
    F_InitHW init; F_Bool open; F_Start start; F_Start64 start64; F_SetCb setcb; F_Version ver;
    if (argc < 5) return 1;
    /* i dati escono da una copia di stdout; quello che la DLL stampa finisce nel nulla */
    DuplicateHandle(GetCurrentProcess(), GetStdHandle(STD_OUTPUT_HANDLE), GetCurrentProcess(), &out_h, 0, FALSE, DUPLICATE_SAME_ACCESS);
    in_h = GetStdHandle(STD_INPUT_HANDLE);
    if (freopen("NUL", "w", stdout)) SetStdHandle(STD_OUTPUT_HANDLE, (HANDLE)_get_osfhandle(_fileno(stdout)));
    main_tid = GetCurrentThreadId(); PeekMessageA(&m, NULL, WM_USER, WM_USER, PM_NOREMOVE);
    InitializeCriticalSection(&q_cs); q_ev = CreateEventA(NULL, FALSE, FALSE, NULL); q = (unsigned char *)malloc(QCAP); if (!q) return 1;
    CreateThread(NULL, 0, writer, NULL, 0, NULL); CreateThread(NULL, 0, reader, in_h, 0, NULL);
    lo = _wtoi64(argv[2]); fallback = _wtof(argv[3]); settings_file = argc > 5 && argv[5][0] ? argv[5] : NULL;

    /* le DLL cercano le loro librerie e i loro file accanto a sé */
    wcsncpy(dir, argv[1], 1023); dir[1023] = 0; s = wcsrchr(dir, L'\\'); if (s) { *s = 0; SetCurrentDirectoryW(dir); }
    lib = LoadLibraryExW(argv[1], NULL, LOAD_WITH_ALTERED_SEARCH_PATH);
    if (!lib) { sprintf(name, "la DLL ExtIO non si carica (errore di Windows %lu): manca forse una sua libreria o il driver", GetLastError()); fail(name); }
    init = (F_InitHW)sym("InitHW", 12); open = (F_Bool)sym("OpenHW", 0); start = (F_Start)sym("StartHW", 4); start64 = (F_Start64)sym("StartHW64", 8);
    setcb = (F_SetCb)sym("SetCallback", 4); pStop = (F_Void)sym("StopHW", 0); pClose = (F_Void)sym("CloseHW", 0);
    pSetLO = (F_SetLO)sym("SetHWLO", 4); pSetLO64 = (F_SetLO64)sym("SetHWLO64", 8); pGetLO = (F_Long)sym("GetHWLO", 0); pGetLO64 = (F_I64)sym("GetHWLO64", 0);
    pGetSR = (F_Long)sym("GetHWSR", 0); pShow = (F_Void)sym("ShowGUI", 0); pHide = (F_Void)sym("HideGUI", 0); ver = (F_Version)sym("VersionInfo", 12);
    pGetSetting = (F_GetSetting)sym("ExtIoGetSetting", 12);
    if (!init || !open || !(start || start64) || !setcb || !pStop || !pClose || !(pSetLO || pSetLO64)) fail("questa DLL non ha le funzioni ExtIO (InitHW, OpenHW, StartHW, SetHWLO, SetCallback…)");
    load_settings();
    if (!init(name, model, &type)) fail("InitHW: il ricevitore non risponde (collegato? driver installato?)");
    InterlockedExchange(&hwtype, type);
    if (type == 4) fail("questo ricevitore manda l'I/Q alla scheda audio, non al programma: non si può usare qui");
    if (!bytes_of(type)) fail("formato dei campioni della DLL non riconosciuto");
    if (ver) ver("YA-CONTEST", 0, 8);
    setcb(callback);
    if (!open()) fail("OpenHW: il ricevitore non si apre (già usato da un altro programma?)");
    if (pShow && argv[4][0] == L'1') pShow();
    if (pSetLO64) pSetLO64(lo); else pSetLO((long)lo);
    n = start64 ? start64(lo) : start((long)lo);
    if (n < 0) { pClose(); fail("StartHW: il ricevitore non parte"); }
    InterlockedExchange(&block_n, n); running = 1;
    name[63] = model[63] = 0; strcat(name, " "); strcat(name, model); text(T_READY, name);
    send_rate(fallback); { int64_t v = get_lo(); send_lo(v > 0 ? v : lo); }

    while (GetMessageA(&m, NULL, 0, 0) > 0) {
        if (m.hwnd == NULL) switch (m.message) {
            case WM_LO: { MSG x; while (PeekMessageA(&x, (HWND)-1, WM_LO, WM_LO, PM_REMOVE)) m = x;   /* solo l'ultima frequenza */
                          set_lo((int64_t)(((uint64_t)(uint32_t)m.lParam << 32) | (uint32_t)m.wParam)); continue; }
            case WM_GUI: if (m.wParam) { if (pShow) pShow(); } else if (pHide) pHide(); continue;
            case WM_RATE: send_rate(fallback); continue;
            case WM_LOCHG: send_lo(get_lo()); continue;
            case WM_END: goto end;
        }
        TranslateMessage(&m); DispatchMessageA(&m);
    }
end:
    pStop(); save_settings(); pClose();
    ExitProcess(0);
}
