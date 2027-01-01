// YA-CONTEST — GPL-3.0-or-later
// Durante la gara il PC non va in sospensione e lo schermo resta acceso. Windows: SetThreadExecutionState. Linux: systemd-inhibit,
// macOS: caffeinate, legati al programma (finiscono con lui, anche se si chiude male). Se il sistema non li ha, niente.
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace YaContest.App;

static class KeepAwake
{
    const uint Continuous = 0x80000000, SystemRequired = 1, DisplayRequired = 2;
    [DllImport("kernel32.dll")] static extern uint SetThreadExecutionState(uint flags);
    static bool _on;
    static Process? _helper;

    /// <summary>Sempre dal thread dell'interfaccia: Windows lega la richiesta al thread che la fa.</summary>
    public static void Set(bool on)
    {
        if (on == _on) return;
        _on = on;
        try
        {
            if (OperatingSystem.IsWindows()) SetThreadExecutionState(on ? Continuous | SystemRequired | DisplayRequired : Continuous);
            else if (on) _helper = Process.Start(OperatingSystem.IsMacOS()
                ? new ProcessStartInfo("caffeinate", $"-d -i -w {Environment.ProcessId}") { UseShellExecute = false }
                : new ProcessStartInfo("systemd-inhibit", $"--what=sleep:idle --who=YA-CONTEST --why=Contest tail --pid={Environment.ProcessId} -f /dev/null") { UseShellExecute = false });
            else { _helper?.Kill(true); _helper?.Dispose(); _helper = null; }
            Diagnostics.Trace(LogTopic.Contest, "PC sveglio", on ? "acceso" : "spento");
        }
        catch (Exception ex) { _helper = null; Diagnostics.Trace(LogTopic.Contest, "PC sveglio", "non disponibile: " + ex.Message); }
    }
}
