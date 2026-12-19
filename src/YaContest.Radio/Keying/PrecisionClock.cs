// YA-CONTEST — GPL-3.0-or-later
// Attese precise per la manipolazione CW e FSK: si dorme finché manca più di ~2 ms e poi si gira a vuoto (SpinWait)
// fino all'istante esatto, misurato con Stopwatch su una linea temporale assoluta (niente deriva accumulata).
// Su Windows si porta la risoluzione del timer di sistema a 1 ms (timeBeginPeriod) mentre si trasmette: senza, Sleep(1)
// dura fino a 15,6 ms. Su Linux e macOS Sleep(1) è già vicino a 1 ms.
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace YaContest.Radio.Keying;

public static class PrecisionClock
{
    [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint ms);
    [DllImport("winmm.dll")] static extern uint timeEndPeriod(uint ms);

    static int _hiRes;

    /// <summary>Alta risoluzione del timer finché l'oggetto restituito non viene chiuso.</summary>
    public static IDisposable HighResolution()
    {
        if (OperatingSystem.IsWindows() && Interlocked.Increment(ref _hiRes) == 1) try { timeBeginPeriod(1); } catch { }
        return new Releaser();
    }

    sealed class Releaser : IDisposable
    {
        int _done;
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _done, 1) != 0) return;
            if (OperatingSystem.IsWindows() && Interlocked.Decrement(ref _hiRes) == 0) try { timeEndPeriod(1); } catch { }
        }
    }

    /// <summary>Attende fino a targetMs sull'orologio sw. Restituisce false se abort diventa vero (controllato spesso).</summary>
    public static bool WaitUntil(Stopwatch sw, double targetMs, Func<bool>? abort = null)
    {
        while (true)
        {
            if (abort != null && abort()) return false;
            double left = targetMs - sw.Elapsed.TotalMilliseconds;
            if (left <= 0) return true;
            if (left > 2.5) Thread.Sleep(left > 20 ? 10 : 1);
            else
            {
                var spin = new SpinWait();
                while (sw.Elapsed.TotalMilliseconds < targetMs)
                {
                    if (abort != null && abort()) return false;
                    if (spin.NextSpinWillYield) Thread.Yield(); else spin.SpinOnce();
                }
                return true;
            }
        }
    }
}
