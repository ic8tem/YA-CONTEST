// YA-CONTEST — GPL-3.0-or-later
// Sorgente I/Q del panadapter quando la radio è in un altro processo (modulo YA-CONTEST-VHF): apre SDRplay o l'IC-7610,
// fa lo spettro, segue la frequenza della radio (letta dal principale) con i transverter e fa girare lo skimmer CW.
// Le impostazioni (sorgente, guadagni, transverter, IC-7610) sono quelle del principale, arrivate col collegamento.
using YaContest.Core.Net;
using YaContest.Rtty.Cw;
using YaContest.Sdr;

namespace YaContest.Panadapter;

public sealed class PanadapterEngine : IDisposable
{
    /// <summary>Lo skimmer con l'IC-7610 riceve l'I/Q ridotto di 4 volte: 480 kS/s, circa ±240 kHz intorno alla radio.</summary>
    const int IcomSkimDecim = 4;
    const double SdrSideOffsetHz = 25000;   // il centro dell'SDR sta a lato del segnale: niente componente continua sopra

    VhfLinkRig _rig = new();
    IIqSource? _dev;
    IqSpectrum? _pan;
    CwSkimmer? _skim;
    int _skimDecodes;
    string _status = "";
    readonly object _lock = new();

    /// <summary>Una riga dello spettro: dB per bin, centro (Hz IF della sorgente), campionamento.</summary>
    public event Action<float[], double, double>? Row;
    /// <summary>Nominativo dallo skimmer alla frequenza vera della portante (kHz), sul thread dello skimmer.</summary>
    public event Action<SkimmerSpot, double>? SkimmerSpot;
    /// <summary>Stato della sorgente cambiato (IC-7610: in attesa, flusso, errori), sul thread del driver.</summary>
    public event Action<string>? StatusChanged;

    public bool Running => _dev != null;
    public string Source => _rig.Source;
    public bool FromIcom => _rig.Source == VhfLinkRig.SourceIc7610;
    public string SourceName => FromIcom ? "IC-7610" : "SDRplay";
    public VhfLinkRig Rig => _rig;

    public static Transverter ToXvtr(VhfLinkXvtr x) => new(x.On, x.LoMHz * 1e6, x.Inverted);
    public Transverter RigXvtr => ToXvtr(_rig.RigXvtr);
    /// <summary>Transverter fra la sorgente I/Q e la frequenza vera: l'IC-7610 è la radio, l'SDRplay ha il suo.</summary>
    public Transverter PanXvtr => FromIcom ? RigXvtr : ToXvtr(_rig.SdrXvtr);
    public double IfToRfKHz(double ifHz) => PanXvtr.ToRf(ifHz) / 1000;
    public double RfToIfHz(double rfKHz) => PanXvtr.ToIf(rfKHz * 1000);

    /// <summary>Avviso dell'IC-7610 sopra i 50 MHz senza transverter (null = scala vera).</summary>
    public string? ScaleWarning => FromIcom ? Ic7610Range.Warning(_rig.FreqKHz, RigXvtr) : null;

    public string WaitText => _dev == null ? SourceName + " spento"
        : FromIcom ? "IC-7610: " + (_status.Length > 0 ? _status : "in attesa dei dati I/Q…") : "In attesa dei dati dell'SDR…";

    public string SkimmerStatus => _skim == null ? "" : $"skimmer CW: {_skim.Channels().Count} canali, {_skimDecodes} spot";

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
                else _dev = OpenSdrplay(out error);
                return _dev != null;
            }
            catch (Ic7610Exception ex) { error = "IC-7610: " + ex.Message; }
            catch (Exception ex) { error = SourceName + ": " + ex.Message; }
            Close();
            return false;
        }
    }

    IIqSource? OpenSdrplay(out string error)
    {
        error = "";
        bool fake = Environment.GetEnvironmentVariable("YA_FAKE_SDR") == "1";   // solo per i test senza RSP
        var xv = PanXvtr;
        double center = xv.ToIf(_rig.FreqKHz * 1000) + SdrSideOffsetHz;
        _pan = NewSpectrum(4096);
        IIqSource dev;
        if (fake)
            dev = new FakeIqSource(center, 192000, FakeIqSource.DemoTones(_rig.FreqKHz, xv, Environment.GetEnvironmentVariable("YA_FAKE_SDR_CW") == "1"));
        else
        {
            if (!Sdrplay.ApiInstalled()) { error = "Panadapter: API SDRplay non installata (si scarica dal sito di SDRplay)"; _pan = null; return null; }
            var s = new Sdrplay();
            s.Open(center, _rig.SdrRate, Math.Clamp(_rig.SdrGainReduction, 20, 59), Math.Clamp(_rig.SdrLna, 0, 9), _rig.SdrAgc);
            dev = s;
        }
        dev.Samples += (i, q, n) => { _pan?.Push(i, q, n, dev.SampleRate); _skim?.Push(i, q, n); };
        return dev;
    }

    IIqSource OpenIcom()
    {
        bool fake = Environment.GetEnvironmentVariable("YA_FAKE_IC7610") == "1";   // solo per le prove senza radio
        _pan = NewSpectrum(16384);   // 1,92 MS/s: bin di 117 Hz, utili con lo zoom
        Func<ID3xx> lib = fake ? FakeIcom : Ic7610Iq.NativeLibraryLoader(_rig.IcomD3xxPath);
        var dev = new Ic7610Iq(lib, _rig.IcomInvert);
        dev.SetCenterHz(Ic7610Range.CenterHz(_rig.FreqKHz, RigXvtr, _rig.IcomOffsetHz));
        var dec = new IqDecimator(IcomSkimDecim);
        dev.Samples += (i, q, n) => { _pan?.Push(i, q, n, Ic7610Iq.Rate); var sk = _skim; if (sk != null) dec.Process(i, q, n, sk.Push); };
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
                d.SetCenterHz(c);
                _skim?.Retune();
                return;
            }
            var ifHz = PanXvtr.ToIf(rig.FreqKHz * 1000);
            var off = ifHz - d.CenterHz;
            bool recenter = rig.SdrLoLock ? Math.Abs(off) > d.SampleRate * 0.45 : Math.Abs(off) > d.SampleRate * 0.35 || Math.Abs(off) < 5000;
            if (!recenter) return;
            d.SetCenterHz(ifHz + SdrSideOffsetHz);
            _skim?.Retune();   // le portanti sono altrove nello spettro
        }
    }

    double SkimRate => _dev is Ic7610Iq ? Ic7610Iq.Rate / IcomSkimDecim : _dev?.SampleRate ?? 0;

    /// <summary>Accende, spegne o aggiorna lo skimmer (ogni 2 s): <paramref name="want"/> = acceso dalla barra.</summary>
    public void UpdateSkimmer(bool want)
    {
        double rate = SkimRate;
        want = want && rate > 0 && ScaleWarning == null;   // con la scala falsa le frequenze degli spot sarebbero sbagliate
        var sk = _skim;
        if (!want || (sk != null && Math.Abs(sk.SampleRate - rate) > 1))
        {
            if (sk != null) { _skim = null; try { sk.Dispose(); } catch { } }
            if (!want) return;
            sk = null;
        }
        if (sk == null)
        {
            sk = new CwSkimmer(rate, Math.Clamp(_rig.SkimMaxChannels, 4, 32), Math.Clamp(_rig.SkimMinSnrDb, 4, 30));
            var me = sk;
            sk.Spot += sp =>
            {
                var d = _dev;
                if (d == null || _skim != me || ScaleWarning != null) return;
                _skimDecodes++;
                SkimmerSpot?.Invoke(sp, Math.Round(IfToRfKHz(d.CenterHz + sp.OffsetHz), 2));
            };
            _skim = sk;
        }
        sk.MaxChannels = Math.Clamp(_rig.SkimMaxChannels, 4, 32);
        sk.MinSnrDb = Math.Clamp(_rig.SkimMinSnrDb, 4, 30);
    }

    public void Close()
    {
        lock (_lock)
        {
            var sk = _skim; _skim = null;
            if (sk != null) try { sk.Dispose(); } catch { }
            var d = _dev; _dev = null; _pan = null; _status = "";
            if (d is Ic7610Iq i) { try { i.Stop(); } catch { } }   // manda sempre 1A 0B 00 (I/Q spento)
            else if (d != null) { try { d.Dispose(); } catch { } }
        }
    }

    public void Dispose() => Close();
}
