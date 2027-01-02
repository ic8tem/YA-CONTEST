// YA-CONTEST — GPL-3.0-or-later
// Riduzione del rumore in SSB con RNNoise (prototipo, facoltativo): l'audio RX della radio (stessa scheda
// dei decodificatori, oppure l'audio di rete della radio) passa per la rete neurale e va all'uscita audio
// del PC. Il suono pulito si sente SOLO dalle cuffie/altoparlanti collegati al PC, non dalla radio.
// La rete lavora solo in SSB, AM e FM; negli altri modi l'audio passa com'è (cancellerebbe CW e RTTY).
using Avalonia.Threading;
using YaContest.Core.Model;
using YaContest.Radio.Audio;

namespace YaContest.App;

public sealed partial class AppServices
{
    Denoiser? _dn;
    Action<float[], int, int>? _dnLanFeed;
    DispatcherTimer? _dnTimer;

    /// <summary>Riduzione del rumore accesa e in ascolto.</summary>
    public bool DenoiseRunning => _dn != null;

    /// <summary>Stato per la diagnosi e la barra in basso ("" se spenta).</summary>
    public string DenoiseStatus { get; private set; } = "";

    void StartDenoise()
    {
        StopDenoise();
        if (YaContest.Core.Contest.PracticeLog.Held) return;
        if (RemoteDenoise()) return;   // radio remota (IP-TRX-CTRL): RNNoise sta nel percorso delle cuffie
        if (_if12 != null) { DenoiseStatus = ""; return; }   // la cuffia del PC ha il CW ricavato dalla IF
        if (!_s.DenoiseOn) { _w.SetDenoiseStatus("", null); return; }
        if (!Denoiser.Available)
        {
            DenoiseStatus = "RNNoise non disponibile (manca la libreria yadenoise)";
            _w.SetDenoiseStatus("NR —", DenoiseStatus);
            return;
        }
        try
        {
            var d = new Denoiser { MixPercent = _s.DenoiseMix, Active = Denoiser.IsVoiceMode(_w.CurrentMode) };
            bool lan = _lanAudio != null || (_s.RigLanAudio && _s.RigType is "icom-lan" or "kenwood-lan");
            if (lan)
            {
                // audio della radio in rete: i campioni arrivano già sul thread dell'interfaccia
                // i pacchetti di rete arrivano a raffiche: riserva di almeno 60 ms
                d.Start(null, _s.DenoiseOutDevice, 0, Math.Max(_s.DenoiseBufferMs, 60));
                Action<float[], int, int> feed = (x, n, rate) => { if (_dn == d) d.Push(x, n, rate); };
                LanAudioIn += feed;
                _dnLanFeed = feed;
            }
            else
            {
                // stessa scheda d'ingresso dei decodificatori (per nome: la libreria ha un suo elenco)
                string cap = "";
                if (_s.AudioInDevice >= 0)
                {
                    var l = YaContest.Rtty.RttyEngine.CaptureDevices();
                    if (_s.AudioInDevice < l.Count) cap = l[_s.AudioInDevice].Name;
                }
                d.Start(cap, _s.DenoiseOutDevice, 0, _s.DenoiseBufferMs);
            }
            _dn = d;
            _dnTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _dnTimer.Tick += (_, _) => UpdateDenoiseStatus();
            _dnTimer.Start();
            UpdateDenoiseStatus();
        }
        catch (Exception ex)
        {
            Diagnostics.Write("RNNoise", ex);
            StopDenoise();
            DenoiseStatus = "Riduzione del rumore: " + ex.Message;
            _w.SetDenoiseStatus("NR —", DenoiseStatus);
            _w.Toast(DenoiseStatus);
        }
    }

    void StopDenoise()
    {
        _dnTimer?.Stop(); _dnTimer = null;
        if (_dnLanFeed != null) { LanAudioIn -= _dnLanFeed; _dnLanFeed = null; }
        var d = _dn; _dn = null;
        if (d != null) Safe(d.Dispose);
        DenoiseStatus = "";
    }

    /// <summary>Cambio di modo: la rete lavora solo in fonia, negli altri modi l'audio passa com'è.</summary>
    void DenoiseMode(Mode m)
    {
        RemoteModeChanged(m);
        if (_dn == null) return;
        try { _dn.Active = Denoiser.IsVoiceMode(m); } catch { }
        UpdateDenoiseStatus();
    }

    void UpdateDenoiseStatus()
    {
        if (_dn is not { } d) return;
        DenoiserStats st;
        try { st = d.Stats; } catch { return; }
        bool voice = Denoiser.IsVoiceMode(_w.CurrentMode);
        var cpu = st.CpuPct.ToString("0.0", Lang.Culture);
        DenoiseStatus = voice
            ? $"RNNoise: {cpu} % di un core (picco {st.PeakUs / 1000:0.0} ms per trama da 10 ms), ritardo ~{st.LatencyMs:0} ms, miscela {_s.DenoiseMix} %, voce {st.Vad:0.00}, buchi {st.Underruns}/{st.Overruns}"
            : $"RNNoise in pausa ({_w.CurrentMode}: l'audio passa com'è), ritardo ~{st.LatencyMs:0} ms";
        _w.SetDenoiseStatus(voice ? $"NR {cpu} %" : "NR –",
            DenoiseStatus + "\nL'audio ripulito si sente solo dalle cuffie/altoparlanti collegati al PC, non dalla radio.\nClic o Ctrl+Maiusc+N: accende/spegne.");
    }

    /// <summary>Ctrl+Maiusc+N o clic sulla barra: accende/spegne la riduzione del rumore.</summary>
    public void ToggleDenoise()
    {
        _s.DenoiseOn = !_s.DenoiseOn;
        _s.Save();
        if (_s.DenoiseOn)
        {
            StartDenoise();
            if (_dn != null || _itcPhones != null) _w.Toast("Riduzione del rumore accesa: ascolta dalle cuffie collegate al PC (la radio dà sempre l'audio originale)");
        }
        else { StopDenoise(); _w.SetDenoiseStatus("", null); _w.Toast("Riduzione del rumore spenta"); }
    }
}
