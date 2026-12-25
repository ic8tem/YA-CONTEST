/* YA-CONTEST — GPL-3.0-or-later. DLL ExtIO finta per le prove (non va nei pacchetti): 96 kS/s, 16 bit, portante a 14010 kHz,
 * rumore; SetHWLO sposta il centro; il guadagno si ricorda con ExtIoGetSetting/ExtIoSetSetting. */
#include <windows.h>
#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include <stdint.h>
#define EXP __declspec(dllexport)
typedef int (*CB)(int, int, float, void *);
static CB cb; static volatile LONG run, lo = 7000000; static HANDLE th; static int gain = 10;
static DWORD WINAPI loop(LPVOID x)
{
    static int16_t b[2048]; double ph = 0; int k; LARGE_INTEGER f, t0, t; int64_t sent = 0; (void)x;
    QueryPerformanceFrequency(&f); QueryPerformanceCounter(&t0);
    while (run) {
        for (k = 0; k < 1024; k++) { ph += 6.283185307179586 * (14010000.0 - lo) / 96000.0; ph = fmod(ph, 6.283185307179586); b[2 * k] = (int16_t)(8000 * cos(ph) + rand() % 40); b[2 * k + 1] = (int16_t)(8000 * sin(ph) + rand() % 40); }
        cb(1024, 0, 0, b); sent += 1024;
        do { QueryPerformanceCounter(&t); if ((double)(t.QuadPart - t0.QuadPart) / f.QuadPart * 96000 < sent) Sleep(2); else break; } while (run);
    }
    return 0;
}
EXP char __stdcall InitHW(char *n, char *m, int *t) { strcpy(n, "Prova"); strcpy(m, "ExtIO"); *t = 3; printf("testo che non deve finire nei dati\n"); fflush(stdout); return 1; }
EXP char __stdcall OpenHW(void) { return 1; }
EXP void __stdcall CloseHW(void) { }
EXP int __stdcall StartHW(long f) { lo = f; run = 1; th = CreateThread(NULL, 0, loop, NULL, 0, NULL); return 1024; }
EXP void __stdcall StopHW(void) { run = 0; WaitForSingleObject(th, 1000); }
EXP int __stdcall SetHWLO(long f) { lo = f; return 0; }
EXP long __stdcall GetHWLO(void) { return lo; }
EXP long __stdcall GetHWSR(void) { return 96000; }
EXP int __stdcall GetStatus(void) { return 0; }
EXP void __stdcall SetCallback(CB c) { cb = c; }
EXP void __stdcall ExtIoSetSetting(int i, const char *v) { if (i == 0) gain = atoi(v) + 1; }
EXP int __stdcall ExtIoGetSetting(int i, char *d, char *v) { if (i) return 1; strcpy(d, "gain"); sprintf(v, "%d", gain); return 0; }
