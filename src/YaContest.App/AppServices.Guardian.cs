// YA-CONTEST — GPL-3.0-or-later
// Trasmissione tolta quando il programma non può più farlo da solo. Tre strade, dalla più vicina alla più lontana:
//  · l'interfaccia resta ferma 5 secondi mentre si trasmette: la ferma il battito (TxBeat), da un filo suo;
//  · il programma cade per un errore: l'ultimo gesto è aprire il PTT (Emergency);
//  · il programma è stato chiuso a forza, è caduto senza poter fare niente o è bloccato tutto: ci pensa il guardiano (TxGuard).
using System.Diagnostics;
using System.Text;
using Avalonia.Threading;
using YaContest.Core.Diag;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;

namespace YaContest.App;

public sealed partial class AppServices
{
    Process? _guard;
    StreamWriter? _guardIn;
    readonly object _guardLock = new();
    TxBeat? _beat;

    /// <summary>Prima di aprire le porte: un processo avviato dopo potrebbe ereditarle aperte.</summary>
    void StartGuard()
    {
        Program.Emergency = Emergency;
        try
        {
            // da un'AppImage si riparte dal suo file: la cartella montata sparisce insieme al programma
            var exe = OperatingSystem.IsLinux() && Updater.AppImageFile(AppContext.BaseDirectory) is { } image ? image : Environment.ProcessPath;
            if (exe != null && !Path.GetFileNameWithoutExtension(exe).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
            {
                var p = Process.Start(new ProcessStartInfo(exe, TxGuard.Arg) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, StandardInputEncoding = new UTF8Encoding(false) })!;
                _guard = p; _guardIn = p.StandardInput; _guardIn.AutoFlush = true; Updater.GuardPid = p.Id;
            }
        }
        catch (Exception ex) { Diagnostics.Write("Guardiano non avviato", ex); }
        _beat = new TxBeat(() => OnAir, a => Dispatcher.UIThread.Post(a, DispatcherPriority.Send), InterfaceStuck, GuardSay);
    }

    /// <summary>Alla chiusura, a trasmissione tolta. Se la radio non ha confermato il rilascio il guardiano ci prova ancora per un minuto.</summary>
    void StopGuard()
    {
        Program.Emergency = null;
        _beat?.Dispose(); _beat = null;
        GuardSay(_catStuck ? "1" : "0");
        lock (_guardLock) { try { _guardIn?.Dispose(); } catch { } _guardIn = null; }
        try { if (!_catStuck) _guard?.WaitForExit(1500); _guard?.Dispose(); } catch { }
        _guard = null;
    }

    void GuardSay(string line)
    {
        lock (_guardLock)
        {
            if (_guardIn == null) return;
            try { _guardIn.WriteLine(line); }
            catch (Exception ex) { _guardIn = null; Diagnostics.Write("Il guardiano si è chiuso", ex); }
        }
    }

    /// <summary>In aria, o non si sa ancora se la radio ha smesso. Senza attese: lo chiede il battito.</summary>
    bool OnAir => _txOn || _cwKbd || Tuning || AirNow;

    /// <summary>Apparecchi che trasmettono davvero, o non hanno confermato di aver smesso; senza i messaggi che aspettano ancora il permesso.</summary>
    bool AirNow => _ptt?.OnAir == true || _catPtt?.OnAir == true || _cw?.IsSending == true || _fsk?.IsSending == true || Ptts2().Any(p => p.OnAir) || Releases().Any(r => r.Pending);

    /// <summary>A ogni avvio della radio: da quali apparati togliere la trasmissione. Con IP-TRX-CTRL nessuno: caduto il collegamento, la toglie il server.</summary>
    void TellGuard()
    {
        if (_ptt != null) _ptt.Changed += _ => _beat?.Nudge();
        var l = new List<GuardTarget>();
        if (!RemoteActive)
        {
            var lib = _s.HamlibPath.Trim();
            switch (_s.RigType)
            {
                case "hamlib" when _s.HamlibModel > 10 && _s.RigPort.Length > 0: l.Add(new("hamlib", _s.RigPort, _s.RigBaud, _s.HamlibModel, lib, _s.RigShareThroughBridge)); break;
                case "rigctld": var (h, p) = HostPort(_s.RigctldHost, 4532); l.Add(new("rigctld", h, p)); break;
                case "icom-lan" when _s.RigLanHost.Length > 0 && !RigPasswordLost: l.Add(new("icom-lan", _s.RigLanHost, _s.RigLanPort > 0 ? _s.RigLanPort : 50001, _s.HamlibModel, lib, User: _s.RigLanUser, Password: _s.RigLanPassword)); break;
                case "kenwood-lan" when _s.RigLanHost.Length > 0 && !RigPasswordLost:
                    int model = _s.HamlibModel == YaContest.Radio.Kenwood.KenwoodLanTransport.HamlibModelTs990S ? _s.HamlibModel : YaContest.Radio.Kenwood.KenwoodLanTransport.HamlibModelTs890S;
                    l.Add(new("kenwood-lan", _s.RigLanHost, _s.RigLanPort > 0 ? _s.RigLanPort : 60000, model, lib, User: _s.RigLanUser, Password: _s.RigLanPassword, Admin: _s.RigLanAdmin)); break;
            }
            // una porta sola volta: aprendola per il CAT anche le sue linee tornano basse
            void Port(string kind, string name) { if (name.Length > 0 && !l.Any(t => SerialPortManager.Key(t.Name) == SerialPortManager.Key(name))) l.Add(new(kind, name)); }
            if (_s.CwKeyer == "winkeyer") Port("winkeyer", _s.CwPort);
            if (_s.CwKeyer is "dtr" or "rts") Port("linea", CwLinePortName);
            if (_s.PttMethod is "dtr" or "rts") Port("linea", PttPortName);
            if (_s.RttyTx.StartsWith("fsk", StringComparison.Ordinal)) Port("linea", _s.RttyFskPort.Length > 0 ? _s.RttyFskPort : PttPortName);
            if (_s.TxAudioTci) l.Add(new("tci", _s.TciAddress.Trim()));
            GuardRadio2(l, Port);
        }
        GuardSay(TxGuard.Line(l));
    }

    /// <summary>L'interfaccia non risponde da 5 secondi e si trasmette (chiamata dal battito).</summary>
    void InterfaceStuck()
    {
        Diagnostics.Write("Interfaccia ferma da 5 s in trasmissione: trasmissione tolta", null);
        ReleaseAll();
        Ui(() => { _w.StopCqRepeat(); TxTimeUp?.Invoke(); _w.Toast("Trasmissione fermata: il programma non rispondeva da 5 secondi"); });
    }

    /// <summary>Il PTT per primo e per conto suo: il resto può aspettare qualcosa tenuto da chi è bloccato.</summary>
    Task ReleaseAll()
    {
        var all = new List<Task> { Task.Run(() => Safe(AbortTx)) };
        foreach (var p in new[] { _ptt, _catPtt }.Concat(Ptts2()).Distinct()) if (p != null && (p.OnAir || p.Retry.Pending)) all.Add(p.ForceOffAsync());
        return Task.WhenAll(all);
    }

    /// <summary>Il programma sta cadendo: PTT aperto, al massimo 4 secondi. Quello che non riesce lo fa il guardiano.</summary>
    void Emergency()
    {
        if (!OnAir) return;
        Task? work = null;
        var t = new Thread(() => { try { work = ReleaseAll(); work.Wait(4000); } catch { } }) { IsBackground = true };
        t.Start(); t.Join(4000);
        Diagnostics.Write(PttStuck ? "Rilascio d'emergenza: la radio non ha confermato, continua il guardiano" : "Rilascio d'emergenza: trasmissione tolta", null);
    }
}
