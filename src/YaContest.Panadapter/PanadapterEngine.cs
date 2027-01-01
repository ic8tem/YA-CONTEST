// YA-CONTEST — GPL-3.0-or-later
// Sorgente I/Q del panadapter quando la radio è in un altro processo (modulo YA-CONTEST-VHF): apre SDRplay, l'IC-7610, il
// TCI o una DLL ExtIO, fa lo spettro, segue la frequenza della radio (letta dal principale) con i transverter e fa girare
// gli skimmer CW e RTTY.
// Le impostazioni (sorgente, guadagni, transverter, IC-7610) sono quelle del principale, arrivate col collegamento.
using YaContest.Core.Net;
using YaContest.Rtty.Cw;
using YaContest.Sdr;

namespace YaContest.Panadapter;

public sealed class PanadapterEngine : IDisposable
{
    VhfLinkRig _rig = new();
    IIqSource? _dev;
    IqSpectrum? _pan;
    readonly SkimmerSet _skim = new();
    int _cwSpots, _rttySpots;
    readonly SsbPresence _ssb = new();
    /// <summary>Voce in SSB vista sullo spettro: bordi in frequenza vera (kHz) e SNR, sul thread della sorgente.</summary>
    public event Action<double, double, double>? SsbHeard;
    string _status = "";
    readonly object _lock = new();

    /// <summary>Una riga dello spettro: dB per bin, centro (Hz IF della sorgente), campionamento.</summary>
    public event Action<float[], double, double>? Row;
    /// <summary>Riga fine della fetta ingrandita, solo mentre il panadapter è stretto.</summary>
    public event Action<float[], double, double>? ZoomRow;
    public void SetZoom(double offsetHz, double spanHz) => _pan?.Zoom.Set(offsetHz, spanHz);
    /// <summary>Nominativo dallo skimmer: modo («CW», «RTTY») e frequenza vera (kHz), sul thread dello skimmer.</summary>
    public event Action<SkimmerSpot, string, double>? SkimmerSpot;
    /// <summary>Stato della sorgente cambiato (IC-7610: in attesa, flusso, errori), sul thread del driver.</summary>
    public event Action<string>? StatusChanged;

    readonly CwPresence _cw = new();
    /// <summary>Segnali CW sullo spettro con lo skimmer spento (thread del driver).</summary>
    public event Action? CwSeen;

    public PanadapterEngine()
    {
        _ssb.Heard += l =>
        {
            if (_dev == null || ScaleWarning != null) return;
            foreach (var h in l) SsbHeard?.Invoke(IfToRfKHz(h.LoHz), IfToRfKHz(h.HiHz), h.SnrDb);
        };
        _skim.Spot += OnSkim;
        _cw.Seen += () => CwSeen?.Invoke();
    }

    void OnSkim(SkimmerSpot sp, string mode, double center)
    {
        if (_dev == null || ScaleWarning != null) return;
        if (mode == "RTTY") _rttySpots++; else _cwSpots++;
        SkimmerSpot?.Invoke(sp, mode, Math.Round(IfToRfKHz(center + sp.OffsetHz), 2));
    }

    public bool Running => _dev != null;
    public string Source => _rig.Source;
    public bool FromIcom => _rig.Source == VhfLinkRig.SourceIc7610;
    /// <summary>L'SDR è sulla presa IF della radio: resta fermo, si muove la radio.</summary>
    public bool OnTap => _rig.TapIfHz > 0 && _rig.Source is not (IqSources.Tci or IqSources.Ic7610);
    /// <summary>Il centro dello spettro segue la radio a ogni QSY.</summary>
    public double? SourceCenterHz => _dev?.CenterHz;
    public bool CenterFollowsRig => FromIcom || OnTap;
    double RigListenHz => RigXvtr.ToIf(_rig.FreqKHz * 1000) + _rig.RitHz;
    bool TapInverted => IfTapMath.Inverted((IfTapSide)Math.Clamp(_rig.TapSide, 0, 3), RigListenHz);
    public string SourceName => IqSources.Name(_rig.Source);
    public VhfLinkRig Rig => _rig;

    public static Transverter ToXvtr(VhfLinkXvtr x) => new(x.On, x.LoMHz * 1e6, x.Inverted);
    public Transverter RigXvtr => ToXvtr(_rig.RigXvtr);
    /// <summary>Transverter fra la sorgente I/Q e la frequenza vera: l'IC-7610 è la radio, l'SDRplay ha il suo.</summary>
    public Transverter PanXvtr => FromIcom || OnTap ? RigXvtr : ToXvtr(_rig.SdrXvtr);
    public double IfToRfKHz(double ifHz) => PanXvtr.ToRf(ifHz) / 1000;
    public double RfToIfHz(double rfKHz) => PanXvtr.ToIf(rfKHz * 1000);

    /// <summary>Avviso dell'IC-7610 sopra i 50 MHz senza transverter (null = scala vera).</summary>
    public string? ScaleWarning => FromIcom ? Ic7610Range.Warning(_rig.FreqKHz, RigXvtr) : null;

    public string WaitText => _dev == null ? SourceName + " spento"
        : FromIcom ? "IC-7610: " + (_status.Length > 0 ? _status : "in attesa dei dati I/Q…") : _status.Length > 0 ? SourceName + ": " + _status : "In attesa dei dati dell'SDR…";

    public string SkimmerStatus => _skim.Status(_cwSpots, _rttySpots);

    /// <summary>Apre la sorgente indicata dallo stato della radio; messaggio d'errore in italiano se non parte.</summary>
    public bool Open(VhfLinkRig rig, out string error)
    {
        error = "";
        lock (_lock)
        {
            if (_dev != null) return true;
            _rig = rig;
            try
            {
                if (FromIcom) _dev = OpenIcom();
                else _dev = OpenSdr(out error);
                return _dev != null;
            }
            catch (Ic7610Exception ex) { error = "IC-7610: " + ex.Message; }
            catch (Exception ex) { error = SourceName + ": " + ex.Message; }
            Close();
            return false;
        }
    }

    IIqSource? OpenSdr(out string error)
    {
        error = "";
        bool sdrplay = _rig.Source is not (IqSources.Tci or IqSources.ExtIo);
        bool fake = sdrplay && Environment.GetEnvironmentVariable("YA_FAKE_SDR") == "1";   // solo per i test senza RSP
        var xv = PanXvtr;
        bool tap = OnTap;
        double center = (tap ? _rig.TapBaseHz : xv.ToIf(_rig.FreqKHz * 1000)) + IqSources.SideOffset(_rig.Source == IqSources.Tci ? _rig.TciRate : _rig.SdrRate);
        _pan = NewSpectrum(4096);
        IIqSource dev;
        if (fake)
        {
            double frf = tap ? _rig.TapBaseHz / 1000 : _rig.FreqKHz; var fxv = tap ? Transverter.None : xv;
            dev = new FakeIqSource(center, 192000, FakeIqSource.DemoTones(frf, fxv, Environment.GetEnvironmentVariable("YA_FAKE_SDR_CW") == "1"), FakeIqSource.DemoRtty(frf, fxv));
        }
        else
        {
            if (sdrplay && !Sdrplay.ApiInstalled()) { error = "Panadapter: API SDRplay non installata (si scarica dal sito di SDRplay)"; _pan = null; return null; }
            dev = IqSources.Open(_rig.Source, center, new IqSourceOptions
            {
                SdrRate = _rig.SdrRate, GainReduction = _rig.SdrGainReduction, Lna = _rig.SdrLna, Agc = _rig.SdrAgc,
                TciAddress = _rig.TciAddress, TciReceiver = _rig.TciReceiver, TciRate = _rig.TciRate,
                ExtIoDll = _rig.ExtIoDll, ExtIoGui = _rig.ExtIoGui, ExtIoSettingsFile = _rig.ExtIoSettingsFile,
            }, st => { _status = st; StatusChanged?.Invoke(st); });
        }
        if (tap) dev = new IfTapIq(dev, _rig.TapIfHz, RigListenHz, TapInverted);
        dev.Samples += (i, q, n) => { _pan?.Push(i, q, n, dev.SampleRate); _skim.Push(i, q, n, dev.SampleRate, dev.CenterHz); };
        return dev;
    }

    IIqSource OpenIcom()
    {
        bool fake = Environment.GetEnvironmentVariable("YA_FAKE_IC7610") == "1";   // solo per le prove senza radio
        _pan = NewSpectrum(16384);   // 1,92 MS/s: bin di 117 Hz, utili con lo zoom
        Func<ID3xx> lib = fake ? FakeIcom : Ic7610Iq.NativeLibraryLoader(_rig.IcomD3xxPath);
        var dev = new Ic7610Iq(lib, _rig.IcomInvert);
        dev.SetCenterHz(Ic7610Range.CenterHz(_rig.FreqKHz, RigXvtr, _rig.IcomOffsetHz));
        dev.Samples += (i, q, n) => { _pan?.Push(i, q, n, Ic7610Iq.Rate); _skim.Push(i, q, n, Ic7610Iq.Rate, dev.CenterHz); };
        dev.StatusChanged += st => { _status = st; StatusChanged?.Invoke(st); };
        dev.Start();   // libreria assente: eccezione qui; radio assente: si riprova da soli
        return dev;
    }

    ID3xx FakeIcom()
    {
        var sim = new Ic7610Simulator { RealTime = true, NoiseAmp = 0.002 };
        foreach (var k in new[] { -150.0, -30.0, -12.5, 4.2, 18.0, 41.0, 100.0, 420.0 }) sim.Tones.Add((k * 1000 - _rig.IcomOffsetHz, 0.01));
        return sim;
    }

    IqSpectrum NewSpectrum(int size)
    {
        var p = new IqSpectrum(size, 12);
        p.Row += r => { var d = _dev; if (d != null) Row?.Invoke(r, d.CenterHz, d.SampleRate); };
        p.Zoom.Row += (r, off, rate) => { var d = _dev; if (d != null && _pan == p) ZoomRow?.Invoke(r, d.CenterHz + off, rate); };
        return p;
    }

    public void SetRowsPerSecond(int rps)
    {
        var p = _pan; rps = Math.Clamp(rps, 2, 40);
        if (p != null && Math.Abs(p.RowsPerSecond - rps) > 0.01) p.RowsPerSecond = rps;
    }

    /// <summary>
    /// Nuovo stato della radio dal principale: l'IC-7610 si ricentra sulla radio (IF del transverter), l'SDRplay sposta
    /// il centro solo quando la frequenza esce dalla banda ricevuta (LO lock) o è troppo vicina al centro.
    /// </summary>
    public void Follow(VhfLinkRig rig)
    {
        lock (_lock)
        {
            _rig = rig;
            var d = _dev;
            if (d == null) return;
            if (d is Ic7610Iq icom)
            {
                icom.Invert = rig.IcomInvert;
                var c = Ic7610Range.CenterHz(rig.FreqKHz, RigXvtr, rig.IcomOffsetHz);
                if (Math.Abs(c - d.CenterHz) < 1) return;
                d.SetCenterHz(c);   // gli skimmer si azzerano da soli al cambio del centro
                return;
            }
            if (d is IfTapIq t) { if (OnTap) t.Follow(RigListenHz, rig.TapIfHz, TapInverted); return; }
            var ifHz = PanXvtr.ToIf(rig.FreqKHz * 1000);
            var off = ifHz - d.CenterHz;
            if (IqSources.Recenter(off, d.SampleRate, rig.SdrLoLock || d is TciIq)) d.SetCenterHz(ifHz + IqSources.SideOffset(d.SampleRate));
        }
    }

    volatile bool _watchCw;

    /// <summary>Accende, spegne o aggiorna gli skimmer (ogni 2 s) secondo gli interruttori della barra e i modi del contest.</summary>
    public void UpdateSkimmer(bool cw, bool rtty, bool watchCw = false)
    {
        if (_pan is { } p)
        {
            _watchCw = watchCw && !cw && _rig.SkimCw && _rig.SkimAuto;
            if (!_rig.Ssb && !_watchCw) p.Fast = null;
            else p.Fast ??= (row, rate) =>
            {
                if (_pan != p || _dev is not { } d || rate < 12000) return;
                if (_rig.Tx) { _ssb.Reset(); _cw.Reset(); return; }
                if (_rig.Ssb) _ssb.Push(row, d.CenterHz, rate, Environment.TickCount64);
                if (_watchCw) _cw.Push(row, d.CenterHz, rate, Environment.TickCount64);
            };
        }
        bool ok = _dev != null && ScaleWarning == null;   // con la scala falsa le frequenze degli spot sarebbero sbagliate
        _skim.Update(_dev?.SampleRate ?? 0, new SkimmerWant(ok && cw && _rig.SkimCw, ok && rtty && _rig.SkimRtty, _rig.SkimMaxChannels, _rig.SkimMinSnrDb, Inverted: PanXvtr.Enabled && PanXvtr.Inverted));
    }

    public void Close()
    {
        lock (_lock)
        {
            _skim.Dispose();
            var d = _dev; _dev = null; _pan = null; _status = "";
            if (d is Ic7610Iq i) { try { i.Stop(); } catch { } }   // manda sempre 1A 0B 00 (I/Q spento)
            else if (d != null) { try { d.Dispose(); } catch { } }
        }
    }

    public void Dispose() => Close();
}
