// YA-CONTEST — GPL-3.0-or-later
// Apertura del modulo VHF (YA-CONTEST-VHF, secondo eseguibile nella stessa cartella): da solo nei contest che usano una delle bande scelte
// da 50 MHz in su, o dal menu Visualizza. Una copia sola; quello aperto dal programma si chiude con lui (e prima di un aggiornamento).
using System.Diagnostics;
using Avalonia.Threading;
using YaContest.Core.Diag;
using YaContest.Core.Model;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.App;

public sealed partial class AppServices
{
    const string VhfModuleName = "YA-CONTEST-VHF";
    readonly VhfModuleGate _vhfGate = new();
    DispatcherTimer? _vhfWait;
    Process? _vhfOwn;            // quello aperto da solo
    bool _vhfMissingTold;

    /// <summary>PID del modulo aperto dal programma; 0 = nessuno. Un aggiornamento lo chiude da sé, quindi non lo ferma.</summary>
    int OwnVhfModule { get { try { return _vhfOwn is { HasExited: false } p ? p.Id : 0; } catch { return 0; } } }

    static bool VhfModuleRunning() => Updater.RunningCopies().Any(r => string.Equals(Path.GetFileNameWithoutExtension(r.Path), VhfModuleName, StringComparison.OrdinalIgnoreCase));

    /// <summary>Contest, banda o scelta delle bande cambiati: fra un attimo si guarda se serve il modulo. Le altre finestre vengono prima, e una
    /// banda attraversata girando la manopola non conta.</summary>
    public void CheckVhfModule()
    {
        _vhfWait?.Stop();
        var t = _vhfWait = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
        bool busy = false;
        t.Tick += async (_, _) =>
        {
            if (busy) return;
            if (_w.GuideOpen) { t.Stop(); _w.AfterGuide(CheckVhfModule); return; }
            busy = true;
            var step = VhfModuleStep.None;
            try
            {
                if (_w.Session is { Def.IsStationLog: false, ReadOnly: false } s && !PracticeLog.Active)
                {
                    bool want = _s.VhfModuleAuto && _vhf != null && StationBands.WantsVhfModule(_w.PickedBands(), _w.SavedBands, _w.CurrentBand);
                    bool running = want && await Task.Run(VhfModuleRunning);
                    if (_vhfWait != t) return;   // intanto è cambiato il contest, o il programma si chiude
                    step = _vhfGate.Next(s.Def.Id, want, _vhf is { Clients: > 0 }, running);
                }
                else _vhfGate.Next("", false, false, false);
            }
            catch (Exception ex) { Diagnostics.Write("Modulo VHF", ex); }
            finally { busy = false; if (step != VhfModuleStep.Wait) t.Stop(); }
            if (step == VhfModuleStep.Open) OpenVhfModule(true);
        };
        t.Start();
    }

    /// <summary>Visualizza › Apri il modulo VHF.</summary>
    public void OpenVhfModuleFromMenu()
    {
        if (_vhf == null)
        {
            _w.Toast(_s.VhfLink ? "Il collegamento col modulo VHF non è partito: forse è aperta un'altra copia di YA-CONTEST" : "Il modulo VHF ha bisogno di «Collegamento modulo VHF»: accendilo in Impostazioni › Rete");
            return;
        }
        if (_vhf.Clients > 0 || VhfModuleRunning()) { _w.Toast("Il modulo VHF è già aperto"); return; }
        OpenVhfModule(false);
    }

    string? _vhfGuidePage;      // pagina della procedura guidata da aprire appena il modulo è collegato

    /// <summary>La procedura guidata del modulo VHF, da una pagina («» = da dov'era rimasta); se il modulo è chiuso lo apre. Torna la frase da mostrare.</summary>
    public string OpenVhfGuide(string page)
    {
        if (_vhf == null) return _s.VhfLink ? "Il collegamento col modulo VHF non è partito: forse è aperta un'altra copia di YA-CONTEST." : "Il modulo VHF ha bisogno di «Collegamento modulo VHF»: accendilo in Impostazioni › Rete.";
        if (_vhf.Clients > 0) { SendVhfGuide(page); return "La procedura guidata si apre nella finestra del modulo VHF."; }
        if (!VhfModuleRunning() && !OpenVhfModule(false)) return _w.ToastNow;
        bool waiting = _vhfGuidePage != null; _vhfGuidePage = page;
        if (waiting) return "Apro il modulo VHF…";
        var until = DateTime.UtcNow.AddSeconds(40);
        var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
        t.Tick += (_, _) =>
        {
            bool on = _vhf is { Clients: > 0 };
            if (!on && DateTime.UtcNow < until) return;
            t.Stop(); var p = _vhfGuidePage ?? ""; _vhfGuidePage = null;
            if (on) SendVhfGuide(p); else _w.Toast("Il modulo VHF non si è collegato: aprilo e premi «Procedura guidata»");
        };
        t.Start();
        return "Apro il modulo VHF: la procedura guidata si apre nella sua finestra.";
    }

    void SendVhfGuide(string page)
    {
        if (OperatingSystem.IsWindows()) Safe(() => AllowSetForegroundWindow(-1));   // il clic è qui, la finestra da portare davanti è del modulo
        Safe(() => _vhf?.Send(new { t = "guide", page }));
    }

    /// <summary>Falso se il modulo non è partito: il motivo è nell'avviso in basso.</summary>
    bool OpenVhfModule(bool auto)
    {
        var exe = Path.Combine(AppContext.BaseDirectory, OperatingSystem.IsWindows() ? VhfModuleName + ".exe" : VhfModuleName);
        string? bad = null;
        try
        {
            if (!File.Exists(exe)) bad = $"Il modulo VHF non si apre: manca {Path.GetFileName(exe)} nella cartella del programma";
            else
            {
                var psi = new ProcessStartInfo(exe) { UseShellExecute = false, WorkingDirectory = AppContext.BaseDirectory };
                if (auto || Core.Data.TrialProfile.On) psi.ArgumentList.Add(StationBands.ModuleAutoArg);   // nella prova si chiude sempre con lei
                var p = Process.Start(psi);
                Diagnostics.Trace(LogTopic.Net, "Modulo VHF", auto ? "aperto dal programma: il contest usa una delle bande scelte da 50 MHz in su" : "aperto dal menu");
                if (auto) { _vhfOwn = p; KeepKeyboard(); } else p?.Dispose();
            }
        }
        catch (Exception ex) { Diagnostics.Write("Modulo VHF", ex); bad = "Il modulo VHF non si apre: " + ErrorText.Of(ex); }
        if (bad == null) return true;
        if (auto && _vhfMissingTold) return false;
        _vhfMissingTold |= auto;   // da solo lo dice una volta; dal menu risponde sempre
        _w.Toast(bad);
        return false;
    }

    /// <summary>
    /// La finestra del modulo si apre senza prendere i tasti; dove il sistema glieli dà lo stesso (Mac) tornano qui, una volta sola e
    /// soltanto se è appena comparsa: se l'operatore è passato lui a un altro programma non si tocca niente.
    /// </summary>
    void KeepKeyboard()
    {
        Avalonia.Controls.Window? Active() => _w.IsActive ? _w : _w.OwnedWindows.FirstOrDefault(w => w.IsActive);
        var until = DateTime.UtcNow.AddSeconds(20); DateTime? seen = null, lost = Active() == null ? DateTime.MinValue : null; var last = Active();
        var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        t.Tick += (_, _) =>
        {
            if (_vhf is { Clients: > 0 }) seen ??= DateTime.UtcNow;
            if (Active() is { } now) { last = now; lost = null; } else lost ??= DateTime.UtcNow;
            if (seen is { } a && lost is { } b && Math.Abs((a - b).TotalSeconds) < 1.5) { t.Stop(); _w.TakeKeyboardBack(last); return; }
            if (DateTime.UtcNow > until || seen is { } s && DateTime.UtcNow - s > TimeSpan.FromSeconds(2)) t.Stop();
        };
        t.Start();
    }

    /// <summary>Prima di un aggiornamento: il modulo aperto dal programma si chiude (salva e lascia l'SDR). Uno aperto a mano non si tocca.</summary>
    void CloseOwnVhfModule()
    {
        try
        {
            if (OwnVhfModule == 0) return;
            _vhf?.Send(new { t = "quit" });
            if (!_vhfOwn!.WaitForExit(6000)) Diagnostics.Trace(LogTopic.Net, "Modulo VHF", "non si è chiuso in 6 secondi");
        }
        catch (Exception ex) { Diagnostics.Write("Modulo VHF", ex); }
    }
}
