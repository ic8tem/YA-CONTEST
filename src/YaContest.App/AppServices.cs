// YA-CONTEST — GPL-3.0-or-later
// Collega la finestra a tutto il resto: banche dati (Master.dta, call history, locatori),
// radio (Hamlib con porta condivisa), PTT, keyer CW, RTTY (IonoTTY), messaggi vocali,
// cluster, UDP N1MM e WSJT-X, punteggio online, esportazioni e importazioni.
using System.Globalization;
using System.Text;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.Net;
using YaContest.Radio;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;
using YaContest.Radio.Rotators;
using YaContest.Rtty;
using YaContest.Rtty.Cw;

namespace YaContest.App;

public sealed class AppServices : IDisposable
{
    readonly MainWindow _w;
    readonly Settings _s;

    // banche dati
    ScpDatabase _scp = new();
    CallHistory? _history;
    readonly LocatorDatabase _locators = new();
    readonly object _locLock = new();   // la banca dei locatori si carica in sottofondo e si legge dall'interfaccia
    public string DataStatus { get; private set; } = "";

    // radio e trasmissione
    IRig? _rig;
    readonly List<SharedPort> _ports = new();
    SharedPort? _rigPort;
    PttController? _ptt;
    ICwKeyer? _cw;
    FskKeyer? _fsk;
    IRotator? _rotor;
    int _ritHz;
    CancellationTokenSource? _txCts;
    readonly Dictionary<string, double> _lastFreqOnBand = new();

    // RTTY in ricezione
    RttyEngine? _rtty;
    DispatcherTimer? _rttyTimer;
    readonly StringBuilder _rxLine = new();
    readonly StringBuilder _rxPending = new();
    string _rttyError = "";

    // CW in ricezione (decodificatore di CWKey di IZ0JNY sull'ingresso audio)
    CwAudioDecoder? _cwRx;
    DispatcherTimer? _cwTimer;

    // rete
    ClusterClient? _cluster;
    N1mmBroadcaster? _n1mm;
    WsjtxServer? _wsjtx;
    ScoreUploader? _upload;
    volatile string? _scoreXml;
    volatile N1mmRadioInfo _radioSnapshot = new();
    int _ticks;

    public AppServices(MainWindow w, Settings s) { _w = w; _s = s; }

    // ================================================================== avvio e arresto
    public void Start()
    {
        _ = Task.Run(LoadDatabases);
        StartRadio();
        StartNetwork();
        OnContestChanged();
    }

    public void Restart()
    {
        StopAll();
        StartRadio();
        StartNetwork();
        OnContestChanged();
        _w.RefreshAll();
    }

    public void Dispose() => StopAll();

    int _startGen;

    void StopAll()
    {
        _startGen++;
        AbortTx();
        StopRttyRx();
        StopCwRx();
        Safe(() => _cluster?.Dispose()); _cluster = null;
        Safe(() => _n1mm?.Dispose()); _n1mm = null;
        Safe(() => _wsjtx?.Dispose()); _wsjtx = null;
        Safe(() => _upload?.Dispose()); _upload = null;
        Safe(() => _cw?.Dispose()); _cw = null;
        Safe(() => _fsk?.Dispose()); _fsk = null;
        Safe(() => _ptt?.Dispose()); _ptt = null;
        Safe(() => _rotor?.Dispose()); _rotor = null;
        Safe(() => _rig?.Dispose()); _rig = null;
        foreach (var p in _ports) Safe(() => p.Release());
        _ports.Clear(); _rigPort = null;
    }

    static void Safe(Action a) { try { a(); } catch (Exception ex) { Diagnostics.Write("Arresto", ex); } }

    void Ui(Action a) => Dispatcher.UIThread.Post(() => { try { a(); } catch (Exception ex) { Diagnostics.Write("Interfaccia", ex); } });

    // ================================================================== banche dati
    public static string DataDir => Path.Combine(Settings.ConfigDir, "dati");

    void LoadDatabases()
    {
        var notes = new List<string>();
        try
        {
            Directory.CreateDirectory(DataDir);
            var scp = new ScpDatabase();
            var appData = Path.Combine(AppContext.BaseDirectory, "data");
            foreach (var dir in new[] { DataDir, appData })
            {
                if (!Directory.Exists(dir)) continue;
                foreach (var f in Directory.EnumerateFiles(dir))
                {
                    var name = Path.GetFileName(f).ToUpperInvariant();
                    try
                    {
                        if (name.EndsWith(".DTA")) { scp.LoadMasterDta(MasterDta.Load(f), name.Contains("VHF")); notes.Add(name); }
                        else if (name.EndsWith(".SCP")) { scp.LoadScpText(File.ReadAllText(f)); notes.Add(name); }
                        else if (name.StartsWith("CALL3")) { var txt = File.ReadAllText(f, Encoding.Latin1); lock (_locLock) _locators.LoadCall3(txt); notes.Add(name); }
                        else if (name.EndsWith(".CSV") && name.Contains("VHF")) { var txt = File.ReadAllText(f, Encoding.Latin1); lock (_locLock) _locators.LoadVhfCsv(txt); notes.Add(name); }
                        else if (name.Contains("EME") && name.EndsWith(".TXT")) { var txt = File.ReadAllText(f, Encoding.Latin1); lock (_locLock) _locators.LoadEmeDb(txt); notes.Add(name); }
                    }
                    catch (Exception ex) { Diagnostics.Write("Banca dati " + name, ex); }
                }
            }
            _scp = scp;
            LoadHistoryForContest();
        }
        catch (Exception ex) { Diagnostics.Write("Banche dati", ex); }
        DataStatus = notes.Count == 0 ? "Nessuna banca dati (metti Master.dta, MASTER.SCP, call history in " + DataDir + ")" : "Banche dati: " + string.Join(", ", notes);
    }

    /// <summary>Call history: prima quella col nome del contest (es. CQWW_history.txt), poi quella generica.</summary>
    void LoadHistoryForContest()
    {
        try
        {
            if (!Directory.Exists(DataDir)) return;
            var id = _w.Session?.Def.Id ?? "";
            var files = Directory.EnumerateFiles(DataDir, "*.txt")
                .Where(f => Path.GetFileName(f).Contains("history", StringComparison.OrdinalIgnoreCase)).ToList();
            var pick = files.FirstOrDefault(f => id.Length > 0 && Path.GetFileName(f).StartsWith(id, StringComparison.OrdinalIgnoreCase))
                       ?? files.FirstOrDefault();
            _history = pick == null ? null : CallHistory.Load(pick);
            if (_history != null) lock (_locLock) _locators.LoadCallHistory(_history);
        }
        catch (Exception ex) { Diagnostics.Write("Call history", ex); }
    }

    /// <summary>Scarica cty.dat (AD1C, country-files.com) e MASTER.SCP (supercheckpartial.com) e li ricarica.</summary>
    public async Task UpdateDatabasesAsync()
    {
        var files = new (string url, string path)[]
        {
            ("https://www.country-files.com/cty/cty.dat", Path.Combine(Settings.ConfigDir, "cty.dat")),
            ("https://www.supercheckpartial.com/MASTER.SCP", Path.Combine(DataDir, "MASTER.SCP")),
        };
        var done = new List<string>();
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("YA-CONTEST/" + Version);
        foreach (var (url, path) in files)
        {
            try
            {
                var data = await http.GetByteArrayAsync(url);
                if (data.Length < 1000) throw new InvalidDataException("file troppo corto");
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                await File.WriteAllBytesAsync(path + ".tmp", data);
                File.Move(path + ".tmp", path, true);
                done.Add(Path.GetFileName(path));
            }
            catch (Exception ex) { Diagnostics.Write("Aggiornamento " + url, ex); _w.Toast($"{Path.GetFileName(path)} non scaricato: {ex.Message}"); }
        }
        if (done.Count == 0) return;
        await Task.Run(LoadDatabases);
        _w.ReloadCty();
        _w.Toast("Aggiornati: " + string.Join(", ", done));
    }

    bool NoDb => _w.Session?.Def.NoCallDatabases == true;

    public IReadOnlyList<string> Partial(string frag, int max)
    {
        if (NoDb)   // regolamento (es. WRTC): solo i nominativi già lavorati
            return _w.Session!.Log.Select(q => q.Call).Where(c => c.Contains(frag, StringComparison.OrdinalIgnoreCase)).Distinct().Take(max).ToList();
        try { return _scp.PartialMatches(frag, max); } catch { return Array.Empty<string>(); }
    }

    public IReadOnlyList<string> NPlusOne(string frag, Mode mode, int max)
    {
        if (NoDb) return Array.Empty<string>();
        try
        {
            var m = mode switch { Mode.CW => "CW", Mode.RTTY or Mode.PSK => "RTTY", Mode.SSB or Mode.FM or Mode.AM => "SSB", _ => "CW" };
            return _scp.NPlusOne(frag, m, max).Where(c => c.Call != frag).Select(c => c.Call).ToList();
        }
        catch { return Array.Empty<string>(); }
    }

    public IReadOnlyDictionary<string, string>? HistoryFor(string call)
    {
        if (call.Length < 3 || NoDb) return null;
        try { return _history?.Lookup(call); } catch { return null; }
    }

    public string? LocatorFor(string call)
    {
        if (call.Length < 3) return null;
        try
        {
            LocatorResult r;
            lock (_locLock) r = _locators.Lookup(call);
            if (r.Best == null) return null;
            return r.Best + (r.Conflict ? " (in conflitto: " + string.Join(", ", r.Candidates.Take(3).Select(c => c.ToString())) + ")" : "");
        }
        catch { return null; }
    }

    /// <summary>Uscita dal campo nominativo: aggiorna mappa e rotore se richiesto.</summary>
    public void Lookup(string call)
    {
        call = call.Trim().ToUpperInvariant();
        if (call.Length < 3 || _w.Session == null) return;
        var loc = LocatorFor(call);
        if (loc != null && loc.Length >= 6) _w.Map.SetSpots(new[] { (call, loc[..6]) });
    }

    // ================================================================== radio
    void StartRadio()
    {
        try
        {
            switch (_s.RigType)
            {
                case "hamlib":
                    if (!HamlibNative.IsLoaded && !HamlibNative.Load(string.IsNullOrWhiteSpace(_s.HamlibPath) ? null : _s.HamlibPath))
                    { _w.Toast("Hamlib non trovata: " + HamlibNative.Error); break; }
                    var o = new HamlibRigOptions { Model = _s.HamlibModel, PttType = _s.PttMethod == "cat" ? HamlibPttType.Rig : HamlibPttType.None };
                    if (_s.HamlibModel > 10 && _s.RigPort.Length > 0)
                    {
                        if (_s.RigShareThroughBridge) { _rigPort = Acquire(_s.RigPort, _s.RigBaud); o.SharedPort = _rigPort; }
                        else { o.Pathname = _s.RigPort; o.Baud = _s.RigBaud; }
                    }
                    _rig = new HamlibRig(o) { ModeOptions = ModeOptions() };
                    break;
                case "rigctld":
                    var (h, p) = HostPort(_s.RigctldHost, 4532);
                    _rig = new RigctldRig(h, p) { ModeOptions = ModeOptions() };
                    break;
            }
        }
        catch (Exception ex) { Diagnostics.Write("Radio", ex); _w.Toast("Radio: " + ex.Message); _rig = null; }

        if (_rig != null)
        {
            _rig.FrequencyChanged += r => Ui(() => { if (r.FreqKHz > 0) { _w.SetRadio(r.FreqKHz, null); Remember(r.FreqKHz); } });
            _rig.ModeChanged += r => Ui(() => { _w.SetRadio(r.FreqKHz > 0 ? r.FreqKHz : _w.FreqKHz, r.Mode); UpdateRx(_w.CurrentMode); });
            _rig.StatusChanged += (st, msg) => Ui(() => _w.RefreshAll());
            var rig = _rig;
            _ = Task.Run(async () =>
            {
                try { await rig.ConnectAsync().ConfigureAwait(false); }
                catch (Exception ex) { Ui(() => _w.Toast("Radio non collegata: " + ex.Message + " (ritento)")); }
            });
        }

        // PTT
        try
        {
            _ptt = _s.PttMethod switch
            {
                "cat" when _rig != null => new PttController(PttMethod.Cat, null, _rig),
                "dtr" => LinePort(_s.RigPort) is { } pd ? new PttController(PttMethod.Dtr, pd) : null,
                "rts" => LinePort(_s.RigPort) is { } pr ? new PttController(PttMethod.Rts, pr) : null,
                _ => null,   // VOX o nessuno
            };
        }
        catch (Exception ex) { Diagnostics.Write("PTT", ex); _w.Toast("PTT: " + ex.Message); }

        // Keyer CW
        try
        {
            switch (_s.CwKeyer)
            {
                case "winkeyer" when _s.CwPort.Length > 0:
                    var port = _s.CwPort;
                    int startGen = _startGen;
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            var wk = await WinkeyerKeyer.OpenAsync(port).ConfigureAwait(false);
                            wk.SetSpeed(_s.CwWpm);
                            // nel frattempo le impostazioni sono cambiate (Restart): questo WinKeyer non serve più
                            Ui(() => { if (startGen != _startGen) { Safe(() => wk.Dispose()); return; } _cw = wk; _w.Toast("WinKeyer pronto"); });
                        }
                        catch (Exception ex) { Ui(() => _w.Toast("WinKeyer: " + ex.Message)); }
                    });
                    break;
                case "dtr":
                case "rts":
                    var kp = LinePort(_s.CwPort.Length > 0 ? _s.CwPort : _s.RigPort);
                    if (kp != null)
                    {
                        // se il PTT usa la stessa linea del keyer non serve un PTT separato
                        var pttForCw = _ptt?.Method == (_s.CwKeyer == "dtr" ? PttMethod.Dtr : PttMethod.Rts) ? null : _ptt;
                        _cw = new SerialLineCwKeyer(kp, _s.CwKeyer == "dtr" ? PortLine.Dtr : PortLine.Rts, pttForCw);
                        _cw.SetSpeed(_s.CwWpm);
                    }
                    break;
                case "cat" when _rig != null:
                    _cw = new RigCwKeyer(_rig); _cw.SetSpeed(_s.CwWpm); break;
                case "audio":
                    _cw = new AudioCwKeyer(_s.AudioOutDevice, _ptt) ; _cw.SetSpeed(_s.CwWpm); break;
            }
        }
        catch (Exception ex) { Diagnostics.Write("Keyer CW", ex); _w.Toast("Keyer CW: " + ex.Message); }

        // FSK
        try
        {
            switch (_s.RttyTx)
            {
                case "fsk-dtr":
                case "fsk-rts":
                    var fp = LinePort(_s.RttyFskPort.Length > 0 ? _s.RttyFskPort : _s.RigPort);
                    if (fp != null) _fsk = new FskKeyer(fp, _s.RttyTx == "fsk-dtr" ? PortLine.Dtr : PortLine.Rts, _ptt);
                    break;
                case "fsk-uart" when _s.RttyFskPort.Length > 0:
                    _fsk = new FskKeyer(_s.RttyFskPort, _ptt);
                    break;
            }
        }
        catch (Exception ex) { Diagnostics.Write("FSK", ex); _w.Toast("FSK: " + ex.Message); }

        StartRotor();
    }

    RigModeOptions ModeOptions() => new() { RttyAsAfsk = _s.RttyTx == "afsk", DataModeMeans = _s.RttyTx == "afsk" ? Mode.RTTY : Mode.DIGI };

    SharedPort Acquire(string name, int baud)
    {
        var p = SerialPortManager.Default.Find(name);
        if (p != null) { p.Acquire(); _ports.Add(p); return p; }
        p = SerialPortManager.Default.Acquire(name, new SerialSettings(baud));
        _ports.Add(p);
        return p;
    }

    /// <summary>Porta per le linee DTR/RTS: la stessa del CAT se coincide (IC-7300), altrimenti una nuova.</summary>
    SharedPort? LinePort(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        if (_rigPort != null && SerialPortManager.Key(name) == SerialPortManager.Key(_s.RigPort)) return _rigPort;
        if (_s.RigType == "hamlib" && !_s.RigShareThroughBridge && SerialPortManager.Key(name) == SerialPortManager.Key(_s.RigPort))
        { _w.Toast("La porta del CAT è aperta da Hamlib: per usare DTR/RTS sulla stessa porta attiva il ponte interno."); return null; }
        return Acquire(name, name == _s.RigPort ? _s.RigBaud : 9600);
    }

    static (string host, int port) HostPort(string s, int def)
    {
        var parts = s.Trim().Split(':');
        return (parts[0].Length > 0 ? parts[0] : "127.0.0.1", parts.Length > 1 && int.TryParse(parts[1], out var p) ? p : def);
    }

    void StartRotor()
    {
        try
        {
            switch (_s.RotorType)
            {
                case "hamlib":
                    if (!HamlibNative.IsLoaded) HamlibNative.Load(string.IsNullOrWhiteSpace(_s.HamlibPath) ? null : _s.HamlibPath);
                    _rotor = new HamlibRotator(new HamlibRotatorOptions { Model = _s.RotorHamlibModel, SharedPort = _s.RotorPort.Length > 0 ? Acquire(_s.RotorPort, 9600) : null });
                    break;
                case "gs232": _rotor = new Gs232Rotator(Acquire(_s.RotorPort, 9600)); break;
                case "spid": _rotor = new SpidRotator(Acquire(_s.RotorPort, 600)); break;
                case "easycomm": _rotor = new EasyCommRotator(Acquire(_s.RotorPort, 9600)); break;
                case "prosistel": _rotor = new ProsistelRotator(Acquire(_s.RotorPort, 9600)); break;
                case "dcu1": _rotor = new Dcu1Rotator(Acquire(_s.RotorPort, 4800)); break;
                case "pstrotator":
                    var (h, p) = HostPort(_s.RotorHost, 12000);
                    _rotor = new UdpRotator(RotatorUdpFormat.PstRotator, h, p); break;
                case "n1mm":
                    var (h2, p2) = HostPort(_s.RotorHost, 12040);
                    _rotor = new UdpRotator(RotatorUdpFormat.N1mm, h2, p2); break;
            }
            if (_rotor != null)
            {
                _rotor.PositionChanged += r => Ui(() => _w.Map.SetRotor(r.AzimuthDeg));
                var rot = _rotor;
                _ = Task.Run(async () => { try { await rot.ConnectAsync().ConfigureAwait(false); } catch (Exception ex) { Ui(() => _w.Toast("Rotore: " + ex.Message)); } });
            }
        }
        catch (Exception ex) { Diagnostics.Write("Rotore", ex); _w.Toast("Rotore: " + ex.Message); }
    }

    /// <summary>Gira il rotore verso la stazione nel campo nominativo (Alt+L).</summary>
    public void RotateToCurrent(bool longPath = false)
    {
        if (_rotor == null || _w.Session == null) { _w.Toast("Nessun rotore configurato"); return; }
        var ev = _w.Session.Engine.Evaluate(_w.Candidate(), _w.Session.Log);
        double? az = ev.Azimuth;
        if (az == null)
        {
            var loc = LocatorFor(_w.Candidate().Call);
            if (loc != null && loc.Length >= 4 && _s.Station.Locator.Length >= 4)
                az = YaContest.Core.Geo.Locator.Azimuth(_s.Station.Locator, loc[..Math.Min(6, loc.Length)]);
        }
        if (az == null) { _w.Toast("Direzione sconosciuta (serve il locatore)"); return; }
        var target = Bearing.Norm360(az.Value + (longPath ? 180 : 0));
        _ = _rotor.SetAzimuthAsync(target);
        _w.Toast($"Rotore → {target:0}°");
    }

    public string RadioStatus
    {
        get
        {
            var parts = new List<string>();
            if (_rig == null) parts.Add("Nessuna radio (Impostazioni › Radio)");
            else
            {
                parts.Add(_rig.Status switch { DeviceStatus.Connected => _rig.Name, DeviceStatus.Connecting => _rig.Name + " · collegamento…", DeviceStatus.Error => _rig.Name + " · errore: " + _rig.LastError, _ => _rig.Name + " · scollegata" });
                if (_rig.Split && _rig.TxFreqKHz is double tx) parts.Add($"split TX {tx:0.00}");
            }
            if (_ritHz != 0) parts.Add($"RIT {_ritHz:+0;-0} Hz");
            if (_cw != null) parts.Add($"{_cw.Name} {_s.CwWpm} wpm");
            if (_rotor?.AzimuthDeg is double az) parts.Add($"rotore {az:0}°");
            if (_rttyError.Length > 0) parts.Add(_rttyError);
            return string.Join(" · ", parts);
        }
    }

    void Remember(double khz)
    {
        var b = Band.FromKHz(khz);
        if (b != null) _lastFreqOnBand[b.Name + "/" + ModeKey(_w.CurrentMode)] = khz;
    }

    static string ModeKey(Mode m) => m is Mode.SSB or Mode.FM or Mode.AM ? "PH" : m == Mode.CW ? "CW" : "DG";

    public void SetFrequency(double khz)
    {
        Remember(_w.FreqKHz);
        if (_rig != null && _rig.Status == DeviceStatus.Connected) _ = Run(() => _rig.SetFreqAsync(khz));
        _w.SetRadio(khz, null);
        Remember(khz);
    }

    public void SetMode(Mode m)
    {
        if (_rig != null && _rig.Status == DeviceStatus.Connected) _ = Run(() => _rig.SetModeAsync(m));
        UpdateRx(m);
    }

    async Task Run(Func<Task> f)
    {
        try { await f().ConfigureAwait(false); }
        catch (Exception ex) { Ui(() => _w.Toast("Radio: " + ex.Message)); }
    }

    public void QsyBand(string band)
    {
        var b = Band.FromName(band);
        if (b == null) return;
        var mode = _w.CurrentMode;
        if (!_lastFreqOnBand.TryGetValue(b.Name + "/" + ModeKey(mode), out var f))
            f = DefaultFreq(b, mode);
        SetFrequency(f);
    }

    public static double DefaultFreq(Band b, Mode m)
    {
        // punti di partenza tipici nei contest (CW in fondo alla banda, fonia più in alto, RTTY a +80 kHz)
        double lo = b.LowKHz;
        return (b.Name, ModeKey(m)) switch
        {
            ("160", "PH") => 1840, ("80", "PH") => 3700, ("40", "PH") => 7100, ("20", "PH") => 14200, ("15", "PH") => 21250, ("10", "PH") => 28450,
            ("80", "DG") => 3580, ("40", "DG") => 7040, ("20", "DG") => 14080, ("15", "DG") => 21080, ("10", "DG") => 28080,
            ("6", "PH") => 50150, ("2", "PH") => 144300, ("70cm", "PH") => 432200,
            ("6", "CW") => 50090, ("2", "CW") => 144050, ("70cm", "CW") => 432050,
            (_, "CW") => lo + 25,
            _ => lo + 100,
        };
    }

    public void Rit(int dir)
    {
        _ritHz = Math.Clamp(_ritHz + dir * 100, -9900, 9900);
        if (_rig != null && _rig.Status == DeviceStatus.Connected) { var hz = _ritHz; _ = Run(() => _rig.SetRitAsync(hz)); }
        _w.RefreshAll();
    }

    // ================================================================== trasmissione
    public void Transmit(string text, Mode mode)
    {
        text = text.Trim();
        if (text.Length == 0) return;
        switch (mode)
        {
            case Mode.CW:
                if (_cw == null) { _w.Toast("Keyer CW non configurato (Impostazioni › Radio): " + text); return; }
                _ = SendCw(text);
                break;
            case Mode.RTTY:
            case Mode.PSK:
            case Mode.DIGI:
                _ = SendRtty(text);
                break;
            default:
                _w.Toast("In fonia i tasti F suonano i messaggi registrati");
                break;
        }
    }

    async Task SendCw(string text)
    {
        try { await _cw!.SendAsync(text + " ").ConfigureAwait(false); }
        catch (Exception ex) { Ui(() => _w.Toast("CW: " + ex.Message)); }
    }

    async Task SendRtty(string text)
    {
        int gen = Volatile.Read(ref _txGen);
        // in RTTY si manda sempre a capo prima e dopo, come MMTTY
        var payload = "\n" + text + " \n";
        _rtty?.SetTransmitting(true);
        try
        {
            if (_fsk != null) { await _fsk.SendAsync(payload).ConfigureAwait(false); return; }
            const int rate = 48000;
            float[] samples;
            try { samples = RttyEngine.TxAfsk(payload, rate, _s.RttyMark, _s.RttyMark + _s.RttyShift); }
            catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
            { Ui(() => _w.Toast("Libreria RTTY (yartty) non trovata")); return; }
            await PlayWithPtt(samples, rate, gen).ConfigureAwait(false);
        }
        catch (Exception ex) { Ui(() => _w.Toast("RTTY: " + ex.Message)); }
        finally { _rtty?.SetTransmitting(false); }
    }

    /// <summary>Numero di trasmissione: ESC lo incrementa, così un messaggio ancora in preparazione non parte.</summary>
    int _txGen;

    async Task PlayWithPtt(float[] samples, int rate, int gen = -1)
    {
        if (gen >= 0 && gen != Volatile.Read(ref _txGen)) return;   // ESC premuto mentre si preparava il messaggio
        _txCts?.Cancel();
        var cts = _txCts = new CancellationTokenSource();
        try
        {
            if (_ptt != null) await _ptt.OnAsync().ConfigureAwait(false);
            if (cts.IsCancellationRequested || (gen >= 0 && gen != Volatile.Read(ref _txGen))) return;
            RttyEngine.Play(samples, rate, _s.AudioOutDevice);
            var end = DateTime.UtcNow.AddSeconds(samples.Length / (double)rate + 2);
            await Task.Delay(100, CancellationToken.None).ConfigureAwait(false);
            while (RttyEngine.IsPlaying && !cts.IsCancellationRequested && DateTime.UtcNow < end)
                await Task.Delay(30, CancellationToken.None).ConfigureAwait(false);
            if (cts.IsCancellationRequested) { try { RttyEngine.StopPlaying(); } catch { } }
        }
        finally
        {
            if (_ptt != null) { try { await _ptt.OffAsync().ConfigureAwait(false); } catch { try { _ptt.ForceOff(); } catch { } } }
        }
    }

    public void AbortTx()
    {
        Interlocked.Increment(ref _txGen);
        _txCts?.Cancel();
        Safe(() => _cw?.Abort());
        Safe(() => _fsk?.Abort());
        try { if (RttyEngine.IsPlaying) RttyEngine.StopPlaying(); } catch { }
        // il PTT via CAT può aspettare la radio fino a 3 s: fuori dal thread dell'interfaccia
        var ptt = _ptt;
        if (ptt != null) _ = Task.Run(() => Safe(() => ptt.ForceOff()));
        Safe(() => _rtty?.SetTransmitting(false));
    }

    // ================================================================== messaggi vocali (SSB)
    public static string VoiceDir => Path.Combine(Settings.ConfigDir, "voce");

    public void PlayVoice(int k, string call) => PlayVoice(new[] { k }, call);

    /// <summary>Uno o più messaggi vocali uno dopo l'altro (ESM in fonia: suo call F5 + scambio F2).</summary>
    public void PlayVoice(int[] keys, string call)
    {
        int gen = Volatile.Read(ref _txGen);
        _ = Task.Run(async () =>
        {
            try
            {
                var parts = new List<(float[] s, int rate)>();
                foreach (var k in keys)
                {
                    if (!_s.Voice.TryGetValue($"F{k}", out var v)) continue;
                    if (v.WavPath.Length > 0 && File.Exists(v.WavPath)) parts.Add(Wav.Read(v.WavPath));
                    if (v.Composed && call.Length > 0)
                        foreach (var c in call)
                        {
                            var f = Path.Combine(VoiceDir, (c == '/' ? "stroke" : c.ToString().ToLowerInvariant()) + ".wav");
                            if (File.Exists(f)) parts.Add(Wav.Read(f));
                        }
                }
                if (parts.Count == 0) { Ui(() => _w.Toast($"F{string.Join("+F", keys)}: nessun file WAV (Impostazioni › Messaggi)")); return; }
                var (all, rate) = Wav.Concat(parts);
                await PlayWithPtt(all, rate, gen).ConfigureAwait(false);
            }
            catch (Exception ex) { Ui(() => _w.Toast("Messaggio vocale: " + ex.Message)); }
        });
    }

    // ================================================================== RTTY e CW in ricezione
    /// <summary>Accende il decodificatore del modo corrente (RTTY o CW) e spegne l'altro: usano lo stesso ingresso audio.</summary>
    void UpdateRx(Mode m)
    {
        // prima si spegne, poi si accende: la scheda audio passa da uno all'altro
        if (m is not Mode.CW) UpdateCwRx(m);
        UpdateRttyRx(m);
        if (m is Mode.CW) UpdateCwRx(m);
        _w.Digital.SetCwMode(m is Mode.CW);
    }

    void UpdateCwRx(Mode m)
    {
        var want = m is Mode.CW && _s.CwDecoder && _w.Session != null;
        if (want && _cwRx == null) StartCwRx();
        else if (!want && _cwRx != null) StopCwRx();
    }

    void StartCwRx()
    {
        try
        {
            _cwRx = CwAudioDecoder.Open(_s.AudioInDevice, 0, _s.CwPitchHz);
            _cwTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            _cwTimer.Tick += (_, _) => PollCw();
            _cwTimer.Start();
            _w.Digital.SetStatus($"CW · pitch {_s.CwPitchHz} Hz · {RttyEngine.AudioBackend}");
        }
        catch (Exception ex)
        {
            Diagnostics.Write("CW", ex);
            _w.Digital.SetStatus("Decodificatore CW non disponibile: " + ex.Message);
            Safe(() => _cwRx?.Dispose()); _cwRx = null;
        }
    }

    void StopCwRx()
    {
        _cwTimer?.Stop(); _cwTimer = null;
        if (_cwRx != null) { Safe(() => _cwRx.Dispose()); _cwRx = null; }
    }

    void PollCw()
    {
        if (_cwRx == null) return;
        string s;
        try { s = _cwRx.Poll(); }
        catch (Exception ex) { _w.Digital.SetStatus("CW: " + ex.Message); return; }
        if (s.Length > 0) _w.Digital.Append(s);
    }

    string CwStatus()
    {
        var d = _cwRx!;
        var wpm = d.SpeedLocked ? $"{d.Wpm:0} WPM" : $"~{d.Wpm:0} WPM";
        return $"CW {wpm} · {d.DecodeHz:0} Hz (pitch {d.PitchHz:0}) · SNR {d.SnrDb:0} dB";
    }

    void UpdateRttyRx(Mode m)
    {
        var want = m is Mode.RTTY && _w.Session != null;
        if (want && _rtty == null) StartRttyRx();
        else if (!want && _rtty != null) StopRttyRx();
    }

    void StartRttyRx()
    {
        try
        {
            _rtty = new RttyEngine(12000, _s.RttyMark, _s.RttyMark + _s.RttyShift, 45.45, RttyDecoders.All,
                                   RttyFlags.Afc | RttyFlags.UnshiftOnSpace | (DeepLowCpu() ? RttyFlags.DeepLowCpu : RttyFlags.None));
            try { _rtty.SetCallsignList(null); } catch { }
            _rtty.CharReceived += OnRttyChar;
            _rtty.StartCapture(_s.AudioInDevice);
            _rttyError = "";
            _rttyTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            _rttyTimer.Tick += (_, _) => PollRtty();
            _rttyTimer.Start();
            _w.Digital.SetStatus($"RTTY {_s.RttyMark}/{_s.RttyShift} Hz · {RttyEngine.AudioBackend}");
        }
        catch (Exception ex)
        {
            Diagnostics.Write("RTTY", ex);
            _rttyError = "RTTY non disponibile: " + ex.Message;
            _w.Digital.SetStatus(_rttyError);
            Safe(() => _rtty?.Dispose()); _rtty = null;
        }
    }

    /// <summary>
    /// Decodificatore C (rete neurale) in modalità "low CPU" (finestre ogni 2 s, testo ~4 s in ritardo) sui PC senza AVX2
    /// con 1–2 core: misurato su 12 kHz, completo costa ~16 % di un core con AVX2, ~27 % con SSE e ~37 % con il codice
    /// generico su uno Xeon recente, quindi su un Core 2 / Pentium dual core (e nella DLL a 32 bit) può superare un core
    /// intero e togliere CPU all'interfaccia; in low CPU è ~5–7 volte meno. YA_DEEPRTTY=full|low forza la scelta.
    /// </summary>
    static bool DeepLowCpu()
    {
        var env = (Environment.GetEnvironmentVariable("YA_DEEPRTTY") ?? "").Trim().ToLowerInvariant();
        if (env is "full" or "low") return env == "low";
        try { return !RttyEngine.DeepInfo.Contains("avx2", StringComparison.OrdinalIgnoreCase) && Environment.ProcessorCount <= 2; }
        catch { return false; }
    }

    void StopRttyRx()
    {
        _rttyTimer?.Stop(); _rttyTimer = null;
        if (_rtty != null) { Safe(() => _rtty.StopCapture()); Safe(() => _rtty.Dispose()); _rtty = null; }
    }

    void OnRttyChar(RttyChar c)
    {
        if ((int)c.Decoder != _w.Digital.SelectedDecoder) return;
        _rxPending.Append(c.Ch);
    }

    void PollRtty()
    {
        if (_rtty == null) return;
        try { _rtty.Poll(); } catch (Exception ex) { _rttyError = "RTTY: " + ex.Message; return; }
        if (_rxPending.Length == 0) return;
        var s = _rxPending.ToString(); _rxPending.Clear();
        _w.Digital.Append(s);
        foreach (var ch in s)
        {
            if (ch == '\n' || ch == '\r') { if (_rxLine.Length > 0) _w.Qtc.FeedReceived(_rxLine.ToString()); _rxLine.Clear(); }
            else { _rxLine.Append(ch); if (_rxLine.Length > 200) _rxLine.Remove(0, 100); }
        }
        // le righe QTC arrivano spesso senza a capo: si prova anche sulla riga in corso
        if (_w.Qtc.Active && _rxLine.Length > 8) _w.Qtc.FeedReceived(_rxLine.ToString());
    }

    // ================================================================== rete
    void StartNetwork()
    {
        // Cluster
        if (_s.ClusterAutoConnect && _s.ClusterHost.Length > 0 && _s.Station.Call.Length > 0)
        {
            try
            {
                var (h, p) = HostPort(_s.ClusterHost, 23);
                _cluster = new ClusterClient(h, p, _s.Station.Call);
                _cluster.SpotReceived += s => Ui(() => AddSpot(s));
                _cluster.StatusChanged += st => Ui(() => _w.Toast("Cluster: " + st));
                _cluster.Start();
            }
            catch (Exception ex) { Diagnostics.Write("Cluster", ex); }
        }
        // UDP N1MM (per programmi esterni: rotori, statistiche, mappe)
        if (_s.N1mmUdp && _s.N1mmUdpTarget.Length > 0)
        {
            try
            {
                _n1mm = new N1mmBroadcaster();
                _n1mm.SetTargets(_s.N1mmUdpTarget);
                _n1mm.StartRadioInfo(() => new[] { _radioSnapshot });
            }
            catch (Exception ex) { Diagnostics.Write("UDP N1MM", ex); }
        }
        // WSJT-X / JTDX / MSHV / NBMODES-IC8TEM
        if (_s.WsjtxUdp)
        {
            try
            {
                _wsjtx = new WsjtxServer(_s.WsjtxPort);
                _wsjtx.QsoLogged += m => Ui(() => LogFromWsjtx(m));
                _wsjtx.Decoded += d => Ui(() => { if (_w.CurrentMode is Mode.FT8 or Mode.FT4) _w.Digital.Append($"\n{d.Snr,3} {d.DeltaFrequency,4} {d.Message}"); });
                _wsjtx.Status += st => Ui(() =>
                {
                    if (_rig == null && st.DialFrequencyHz > 0)
                        _w.SetRadio(st.DialFrequencyHz / 1000.0, st.Mode.ToUpperInvariant() switch { "FT8" => Mode.FT8, "FT4" => Mode.FT4, _ => null });
                });
                _wsjtx.Error += ex => Diagnostics.Write("WSJT-X UDP", ex);
                _wsjtx.Start();
            }
            catch (Exception ex) { Diagnostics.Write("WSJT-X UDP", ex); _w.Toast($"Porta UDP {_s.WsjtxPort} occupata: WSJT-X non collegato"); }
        }
        // Punteggio online
        if (_s.ScoreUpload)
        {
            try
            {
                _upload = new ScoreUploader();
                if (_s.ScoreServers.Count > 0)
                {
                    _upload.Servers.Clear();
                    foreach (var url in _s.ScoreServers.Where(u => u.Trim().Length > 0))
                        _upload.Servers.Add(new ScoreServer { Name = new Uri(url).Host, Url = url.Trim() });
                }
                _upload.Interval = TimeSpan.FromMinutes(_s.ScoreUploadMinutes);
                _upload.Start(() => _scoreXml);
            }
            catch (Exception ex) { Diagnostics.Write("Punteggio online", ex); }
        }
    }

    void LogFromWsjtx(WsjtxQsoLogged m)
    {
        var s = _w.Session;
        if (s == null || m.DxCall.Length < 3) return;
        var mode = m.Mode.ToUpperInvariant() switch { "FT8" => Mode.FT8, "FT4" => Mode.FT4, "MSK144" or "Q65" or "JT65" => Mode.DIGI, _ => Mode.DIGI };
        var khz = m.TxFrequencyHz / 1000.0;
        var q = new Qso
        {
            TimeUtc = m.TimeOff == default ? DateTime.UtcNow : m.TimeOff, FreqKHz = khz, Band = Band.FromKHz(khz)?.Name ?? _w.CurrentBand,
            Mode = mode, Call = m.DxCall.ToUpperInvariant(), Operator = m.OperatorCall.Length > 0 ? m.OperatorCall : _s.Station.Call,
            SentRst = m.ReportSent, RcvdRst = m.ReportReceived, Comment = "da " + m.Id,
        };
        q.SentNr = s.NextSerial(q.Band);
        q.SentExch = m.ExchangeSent.Length > 0 ? m.ExchangeSent : s.Engine.SentExchange(q.SentNr, mode);
        var tokens = new Queue<string>(m.ExchangeReceived.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        var fields = s.Engine.FieldsFor(q.Call);
        var rcvd = new List<string>();
        foreach (var f in fields)
        {
            if (f.Kind == "rst") rcvd.Add(m.ReportReceived);
            else if (f.Kind == "locator" && m.DxGrid.Length >= 4) rcvd.Add(m.DxGrid.ToUpperInvariant());
            else rcvd.Add(tokens.Count > 0 ? tokens.Dequeue().ToUpperInvariant() : "");
        }
        q.RcvdExch = rcvd.ToArray();
        // lo stesso QSO può arrivare due volte (QSOLogged e LoggedADIF, o dopo un riavvio)
        if (s.Log.Any(x => x.Call == q.Call && x.Band == q.Band && x.Mode == q.Mode && Math.Abs((x.TimeUtc - q.TimeUtc).TotalSeconds) < 90)) return;
        var added = s.Add(q);
        OnQsoLogged(added);
        _w.Toast($"Registrato da {m.Id}: {q.Call}");
    }

    void AddSpot(Spot s)
    {
        var status = "";
        var session = _w.Session;
        var band = Band.FromKHz(s.FreqKHz);
        if (session != null && band != null)
        {
            if (!session.Def.Bands.Contains(band.Name)) return;   // bande fuori dal contest
            try
            {
                var q = new Qso { TimeUtc = DateTime.UtcNow, FreqKHz = s.FreqKHz, Band = band.Name, Mode = GuessMode(s), Call = s.Call, RcvdExch = Array.Empty<string>() };
                var ev = session.Engine.Evaluate(q, session.Log);
                status = ev.IsDupe ? "doppio" : ev.NewMults.Count > 0 ? "molt." : "nuovo";
            }
            catch { }
        }
        var who = s.IsRbn ? $"RBN {s.Snr} dB {s.Wpm} wpm" : s.Spotter;
        _w.SpotsPanel.Add(new SpotItem(s.FreqKHz, s.Call, who, s.Comment, s.TimeUtc, status));
        if (_w.CurrentMode is Mode.CW or Mode.RTTY or Mode.SSB) _w.SpotsPanel.Render(_w.CurrentBand);
    }

    Mode GuessMode(Spot s)
    {
        var c = s.Comment.ToUpperInvariant();
        if (c.Contains("RTTY")) return Mode.RTTY;
        if (c.Contains("FT8")) return Mode.FT8;
        if (s.IsRbn || c.Contains("CW")) return Mode.CW;
        return _w.CurrentMode;
    }

    public void NextSpot(int dir)
    {
        var list = _w.SpotsPanel.Spots.Where(x => Band.FromKHz(x.FreqKHz)?.Name == _w.CurrentBand && x.Status != "doppio" && (DateTime.UtcNow - x.Time).TotalMinutes < 30)
            .OrderBy(x => x.FreqKHz).ToList();
        if (list.Count == 0) { _w.Toast("Nessuno spot su questa banda"); return; }
        var f = _w.FreqKHz;
        var next = dir > 0 ? list.FirstOrDefault(x => x.FreqKHz > f + 0.2) : list.LastOrDefault(x => x.FreqKHz < f - 0.2);
        if (next != null) GoToSpot(next);
    }

    public void GoToSpot(SpotItem s)
    {
        SetFrequency(s.FreqKHz);
        _w.PutText(s.Call);
    }

    public void SpotCurrent(string call)
    {
        call = call.Trim().ToUpperInvariant();
        if (call.Length < 3) { _w.Toast("Scrivi il nominativo da segnalare"); return; }
        if (_cluster == null) { _w.Toast("Cluster non collegato"); return; }
        var cmd = string.Create(CultureInfo.InvariantCulture, $"DX {_w.FreqKHz:0.0} {call}");
        _ = _cluster.SendAsync(cmd);
        _w.Toast("Spot inviato: " + cmd);
    }

    // ================================================================== eventi dal log
    public void OnQsoLogged(Qso q)
    {
        try
        {
            if (_n1mm != null && _w.Session != null)
                _n1mm.SendContact(N1mmContact.FromQso(q, _s.Station.Call, _w.Session.Def.Cabrillo.Length > 0 ? _w.Session.Def.Cabrillo : _w.Session.Def.Id));
        }
        catch (Exception ex) { Diagnostics.Write("UDP contatto", ex); }
        UpdateScoreXml();
    }

    public void OnContestChanged()
    {
        _ = Task.Run(LoadHistoryForContest);
        UpdateScoreXml();
        UpdateRx(_w.CurrentMode);
        _w.SpotsPanel.Owner = _w;
    }

    void UpdateScoreXml()
    {
        var s = _w.Session;
        if (s == null || _s.Station.Call.Length == 0) { _scoreXml = null; return; }
        try { _scoreXml = ScoreXml.Build(ScoreXmlInfo.From(_s.Station, s.Def.Cabrillo.Length > 0 ? s.Def.Cabrillo : s.Def.Id, Category()), s.Score); }
        catch (Exception ex) { Diagnostics.Write("Punteggio XML", ex); }
    }

    public void Tick()
    {
        _ticks++;
        _radioSnapshot = new N1mmRadioInfo
        {
            FreqKHz = _w.FreqKHz, TxFreqKHz = _rig?.TxFreqKHz ?? _w.FreqKHz, Mode = _w.CurrentMode.ToString(),
            MyCall = _s.Station.Call, OpCall = _s.Station.Call, IsSplit = _rig?.Split ?? false,
            Rotors = _rotor?.Name ?? "",
        };
        if (_ticks % 15 == 0) _w.SpotsPanel.Render(_w.CurrentBand);
        if (_ticks % 60 == 0) UpdateScoreXml();
        if (_ticks % 5 == 0 && _rtty != null)
        {
            try { var st = _rtty.Status; _w.Digital.SetStatus($"RTTY {_s.RttyMark}/{_s.RttyShift} Hz · {st}"); } catch { }
        }
        if (_ticks % 5 == 0 && _cwRx != null)
        {
            try { _w.Digital.SetStatus(CwStatus()); } catch { }
        }
        if (_ticks % 600 == 0 && _s.BackupFolder.Length > 0) _w.Session?.Backup(_s.BackupFolder);
    }

    ContestCategory Category()
    {
        // "SINGLE-OP ALL HIGH" (operatore, banda, potenza) + modo/assistenza dal resto
        var parts = _s.Category.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var c = new ContestCategory();
        foreach (var p in parts)
        {
            if (p.StartsWith("SINGLE") || p.StartsWith("MULTI") || p == "CHECKLOG") c.Operator = p;
            else if (p is "HIGH" or "LOW" or "QRP") c.Power = p;
            else if (p is "ASSISTED" or "NON-ASSISTED") c.Assisted = p;
            else if (p is "CW" or "SSB" or "RTTY" or "MIXED" or "FM" or "DIGI") c.Mode = p;
            else if (p is "ALL" or "160M" or "80M" or "40M" or "20M" or "15M" or "10M" or "6M" or "2M" or "432") c.Band = p;
            else if (p is "ONE" or "TWO" or "LIMITED" or "UNLIMITED" or "SWL") c.Transmitter = p;
            else if (p is "FIXED" or "MOBILE" or "PORTABLE" or "ROVER") c.Station = p;
            else if (p is "6-HOURS" or "8-HOURS" or "12-HOURS" or "24-HOURS" or "6H") c.Time = p;   // 6H: Volta RTTY
            else if (p is "CLASSIC" or "ROOKIE" or "YOUTH" or "TB-WIRES" or "NOVICE-TECH" or "OVER-50" or "RESTRICTED" or "OPEN") c.Overlay = p;
        }
        if (_w.Session?.Def.Modes.Count == 1)
        {
            // Cabrillo 3.0 ammette solo CW, DIGI, FM, RTTY, SSB, MIXED
            var m = _w.Session.Def.Modes[0].ToUpperInvariant();
            c.Mode = m switch { "CW" or "SSB" or "FM" or "RTTY" => m, "PH" or "AM" => "SSB", _ => "DIGI" };
        }
        return c;
    }

    // ================================================================== esportazioni
    public async Task ExportAsync(string kind)
    {
        var s = _w.Session;
        if (s == null) return;
        try
        {
            var call = (_s.Station.Call.Length > 0 ? _s.Station.Call : "LOG").Replace('/', '_');
            var log = s.Log.OrderBy(q => q.TimeUtc).ToList();
            switch (kind)
            {
                case "cabrillo":
                {
                    var o = new CabrilloOptions
                    {
                        Contest = s.Def.Cabrillo.Length > 0 ? s.Def.Cabrillo : s.Def.Id, Category = Category(), ClaimedScore = s.Score.Score,
                        CreatedBy = "YA-CONTEST " + Version, ExactVhfFrequency = s.Def.Distance != null,
                        Location = CabrilloLocation(),
                        ModeCodes = new Dictionary<string, string>(s.Def.CabrilloModes, StringComparer.OrdinalIgnoreCase),
                        TransmitterId = s.Def.Id.StartsWith("WRTC") || _s.Category.ToUpperInvariant().Contains("MULTI-TWO"),
                        PointsColumn = s.Def.CabrilloPoints,
                    };
                    if (s.Def.Cabrillo == "CQ-WW-RTTY")
                    {
                        // CQ WW RTTY: zona + stato/provincia per W/VE, «DX» per tutti gli altri (cqwwrtty.com/cabrillo.htm)
                        static IList<string> Dx(IList<string> f) { var l = f.ToList(); if (l.Count == 2) l.Add("DX"); return l; }
                        o.SentFields = q => Dx(CabrilloWriter.DefaultSent(q));
                        o.RcvdFields = q => Dx(CabrilloWriter.DefaultRcvd(q));
                    }
                    if (s.Def.Cabrillo == "RSGB-IOTA")
                        o.ExtraHeaders.Add(new("CATEGORY-DXPEDITION", _s.Category.ToUpperInvariant().Contains("NON-DXPEDITION") || !_s.Category.ToUpperInvariant().Contains("DXPEDITION") ? "NON-DXPEDITION" : "DXPEDITION"));
                    var text = CabrilloWriter.Write(_s.Station, o, log, s.Qtcs);
                    await SaveText($"{call}.log", "Cabrillo", "*.log;*.cbr", text);
                    break;
                }
                case "adif":
                    await SaveText($"{call}_{s.Def.Id}.adi", "ADIF", "*.adi", AdifWriter.Write(_s.Station, new AdifOptions { ContestId = s.Def.Cabrillo, ProgramVersion = Version }, log));
                    break;
                case "csv":
                    await SaveText($"{call}_{s.Def.Id}.csv", "CSV", "*.csv", CsvWriter.Write(log));
                    break;
                case "edi":
                {
                    var o = new EdiOptions
                    {
                        TName = s.Def.Name, StartDate = log.FirstOrDefault()?.TimeUtc, EndDate = log.LastOrDefault()?.TimeUtc,
                        PSect = _s.Category.ToUpperInvariant().Contains("MULTI") ? "MULTI" : "SINGLE", PClub = _s.Station.Club, RName = _s.Station.Name, RCall = _s.Station.Call,
                        RAdr1 = _s.Station.Address,
                    };
                    var files = EdiWriter.WriteAll(_s.Station, o, log);
                    if (files.Count == 0) { _w.Toast("Nessun QSO da esportare"); return; }
                    var folders = await _w.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "Cartella per i file EDI (uno per banda)" });
                    var dir = folders.FirstOrDefault()?.TryGetLocalPath();
                    if (dir == null) return;
                    foreach (var (band, text) in files)
                        await File.WriteAllTextAsync(Path.Combine(dir, $"{call}_{band}.edi"), text, Encoding.Latin1);
                    _w.Toast($"Scritti {files.Count} file EDI in {dir}");
                    break;
                }
                case "summary":
                    await SaveText($"{call}_{s.Def.Id}_riepilogo.txt", "Testo", "*.txt", Summary(s));
                    break;
            }
        }
        catch (Exception ex) { Diagnostics.Write("Esportazione", ex); _w.Toast("Esportazione non riuscita: " + ex.Message); }
    }

    /// <summary>LOCATION del Cabrillo: stato/sezione per USA e Canada, «DX» per tutti gli altri (regole CQ e ARRL).</summary>
    string CabrilloLocation()
    {
        var id = _w.Session?.Def.Cabrillo ?? "";
        if (id is "ARI-SEZ" or "ARI-40-80") return _s.Station.AriAsc.Length > 0 ? _s.Station.AriAsc : "NM";   // regolamento ARI: codice ASC o NM
        var mp = _w.Cty?.Lookup(_s.Station.Call)?.Entity.MainPrefix ?? "";
        bool wve = mp is "K" or "VE" or "KL" or "KH6";
        return wve ? _s.Station.Section : "DX";
    }

    static string Version => typeof(AppServices).Assembly.GetName().Version?.ToString(3) ?? "0.1";

    string Summary(ContestSession s)
    {
        var r = s.Score;
        var sb = new StringBuilder();
        sb.AppendLine($"{s.Def.Name} — {_s.Station.Call} — {_s.Station.Locator}");
        sb.AppendLine($"Categoria: {_s.Category}");
        sb.AppendLine();
        sb.AppendLine("Banda      QSO   Punti   Molt.");
        foreach (var b in r.ByBand) sb.AppendLine(b.ToString());
        sb.AppendLine();
        sb.AppendLine($"QSO validi {r.Qsos}  doppi {r.Dupes}  QTC {r.Qtcs}");
        sb.AppendLine($"Punti {r.Points:N0}  Moltiplicatori {r.Mults:0.#}");
        foreach (var (k, v) in r.MultsById) sb.AppendLine($"  {k}: {v}");
        if (r.OdxKm > 0) sb.AppendLine($"ODX {r.OdxCall} {r.OdxKm} km");
        sb.AppendLine($"Punteggio dichiarato: {r.Score:N0}   ({r.Formula})");
        sb.AppendLine();
        sb.AppendLine($"Creato con YA-CONTEST {Version} — {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
        return sb.ToString();
    }

    async Task SaveText(string suggested, string typeName, string patterns, string text)
    {
        var f = await _w.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Salva " + typeName, SuggestedFileName = suggested, ShowOverwritePrompt = true,
            FileTypeChoices = new[] { new FilePickerFileType(typeName) { Patterns = patterns.Split(';') } },
        });
        var path = f?.TryGetLocalPath();
        if (path == null) return;
        await File.WriteAllTextAsync(path, text, new UTF8Encoding(false));
        _w.Toast("Salvato " + path);
    }

    // ================================================================== importazioni
    public async Task ImportAsync()
    {
        var s = _w.Session;
        if (s == null) return;
        var files = await _w.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Importa log Cabrillo o ADIF nel contest aperto",
            FileTypeFilter = new[] { new FilePickerFileType("Cabrillo / ADIF") { Patterns = new[] { "*.log", "*.cbr", "*.txt", "*.adi", "*.adif" } } },
        });
        var path = files.FirstOrDefault()?.TryGetLocalPath();
        if (path == null) return;
        try
        {
            var text = await File.ReadAllTextAsync(path);
            List<Qso> qsos;
            if (path.EndsWith(".adi", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".adif", StringComparison.OrdinalIgnoreCase) || text.Contains("<EOR>", StringComparison.OrdinalIgnoreCase))
                qsos = AdifReader.Parse(text);
            else
                qsos = CabrilloReader.Parse(text).Qsos;
            var known = s.Log.Select(q => (q.Call, q.Band, q.Mode, q.TimeUtc)).ToHashSet();
            var add = qsos.Where(q => !known.Contains((q.Call, q.Band, q.Mode, q.TimeUtc))).ToList();
            s.AddRange(add);
            _w.Toast($"Importati {add.Count} QSO ({qsos.Count - add.Count} già presenti)");
        }
        catch (Exception ex) { Diagnostics.Write("Importazione", ex); _w.Toast("Importazione non riuscita: " + ex.Message); }
    }

    /// <summary>Importa un file di macro N1MM (.mc): tasti F1–F12 della sezione RUN, convertiti nelle nostre variabili.</summary>
    public async Task ImportMacrosAsync()
    {
        var files = await _w.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Importa macro N1MM (.mc)", AllowMultiple = true,
            FileTypeFilter = new[] { new FilePickerFileType("Macro N1MM") { Patterns = new[] { "*.mc" } } },
        });
        var done = new List<string>();
        foreach (var f in files)
        {
            var path = f.TryGetLocalPath();
            if (path == null) continue;
            try { done.Add(MacroImport.Apply(_s, path)); }
            catch (Exception ex) { Diagnostics.Write("Macro " + path, ex); _w.Toast("Macro non lette: " + ex.Message); }
        }
        if (done.Count == 0) return;
        _s.Save();
        _w.RefreshAll();
        _w.Toast("Macro importate: " + string.Join(", ", done));
    }

    public async Task ImportUdcAsync()
    {
        var files = await _w.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Importa definizione contest N1MM (.udc)",
            FileTypeFilter = new[] { new FilePickerFileType("N1MM UDC") { Patterns = new[] { "*.udc" } } },
        });
        var path = files.FirstOrDefault()?.TryGetLocalPath();
        if (path == null) return;
        try
        {
            var def = UdcImport.Load(path);
            var dir = Path.Combine(Settings.ConfigDir, "contest");
            Directory.CreateDirectory(dir);
            await File.WriteAllTextAsync(Path.Combine(dir, def.Id + ".json"), def.ToJson());
            _w.AddDefinition(def);
            _w.Toast($"Aggiunto il contest {def.Name} ({def.Id}). Controlla punti e moltiplicatori: l'UDC non li descrive tutti.");
        }
        catch (Exception ex) { Diagnostics.Write("Importazione UDC", ex); _w.Toast("UDC non letto: " + ex.Message); }
    }
}

/// <summary>CW come tono audio verso l'ingresso microfono/dati della radio (per radio senza tasto via porta).</summary>
public sealed class AudioCwKeyer : ICwKeyer
{
    readonly int _device;
    readonly PttController? _ptt;
    int _wpm = 28;
    CancellationTokenSource? _cts;
    public AudioCwKeyer(int device, PttController? ptt) { _device = device; _ptt = ptt; }
    public string Name => "CW audio";
    public int Wpm => _wpm;
    public bool IsSending { get; private set; }
    public double ToneHz { get; set; } = 700;
    public event Action<char>? Echo;
    public event Action<bool>? SendingChanged;

    public void SetSpeed(int wpm) => _wpm = Math.Clamp(wpm, 5, 60);

    public async Task<bool> SendAsync(string text)
    {
        const int rate = 48000;
        var els = new CwTiming(_wpm).Build(text);
        var samples = new List<float>();
        double phase = 0, w = 2 * Math.PI * ToneHz / rate;
        int ramp = rate * 5 / 1000;
        foreach (var e in els)
        {
            int n = (int)(e.Ms * rate / 1000);
            for (int i = 0; i < n; i++)
            {
                float a = 0;
                if (e.KeyDown)
                {
                    var env = Math.Min(1.0, Math.Min(i, n - i) / (double)ramp);
                    a = (float)(0.7 * env * Math.Sin(phase));
                }
                phase += w;
                samples.Add(a);
            }
        }
        _cts?.Cancel();
        var cts = _cts = new CancellationTokenSource();
        IsSending = true; SendingChanged?.Invoke(true);
        try
        {
            _ptt?.On();
            RttyEngine.Play(samples.ToArray(), rate, _device);
            foreach (var c in text) Echo?.Invoke(c);
            await Task.Delay(80).ConfigureAwait(false);
            while (RttyEngine.IsPlaying && !cts.IsCancellationRequested) await Task.Delay(20).ConfigureAwait(false);
            return !cts.IsCancellationRequested;
        }
        finally { try { _ptt?.Off(); } catch { try { _ptt?.ForceOff(); } catch { } } IsSending = false; SendingChanged?.Invoke(false); }
    }

    public void Abort() { _cts?.Cancel(); try { RttyEngine.StopPlaying(); } catch { } }
    public void Dispose() => Abort();
}

/// <summary>Lettura di file WAV (PCM 8/16/24/32 bit o float) in campioni mono.</summary>
public static class Wav
{
    public static (float[] samples, int rate) Read(string path)
    {
        using var br = new BinaryReader(File.OpenRead(path));
        if (new string(br.ReadChars(4)) != "RIFF") throw new InvalidDataException("non è un file WAV");
        br.ReadInt32();
        if (new string(br.ReadChars(4)) != "WAVE") throw new InvalidDataException("non è un file WAV");
        int fmt = 1, ch = 1, rate = 48000, bits = 16;
        byte[]? data = null;
        while (br.BaseStream.Position + 8 <= br.BaseStream.Length)
        {
            var id = new string(br.ReadChars(4));
            var len = br.ReadInt32();
            if (id == "fmt ")
            {
                fmt = br.ReadInt16(); ch = br.ReadInt16(); rate = br.ReadInt32(); br.ReadInt32(); br.ReadInt16(); bits = br.ReadInt16();
                if (len > 16) br.ReadBytes(len - 16);
                if (fmt == unchecked((short)0xFFFE)) fmt = bits == 32 ? 3 : 1;   // WAVE_FORMAT_EXTENSIBLE: si deduce dai bit
            }
            else if (id == "data") { data = br.ReadBytes(Math.Min(len, (int)(br.BaseStream.Length - br.BaseStream.Position))); break; }
            else br.BaseStream.Seek(len + (len & 1), SeekOrigin.Current);
        }
        if (data == null) throw new InvalidDataException("WAV senza dati");
        int bps = bits / 8, frames = data.Length / (bps * ch);
        var o = new float[frames];
        for (int f = 0; f < frames; f++)
        {
            double sum = 0;
            for (int c = 0; c < ch; c++)
            {
                int p = (f * ch + c) * bps;
                sum += (fmt, bits) switch
                {
                    (3, 32) => BitConverter.ToSingle(data, p),
                    (_, 8) => (data[p] - 128) / 128.0,
                    (_, 16) => BitConverter.ToInt16(data, p) / 32768.0,
                    (_, 24) => ((data[p] | data[p + 1] << 8 | (sbyte)data[p + 2] << 16)) / 8388608.0,
                    (_, 32) => BitConverter.ToInt32(data, p) / 2147483648.0,
                    _ => 0,
                };
            }
            o[f] = (float)(sum / ch);
        }
        return (o, rate);
    }

    /// <summary>Unisce più WAV portandoli alla frequenza del primo (ricampionamento lineare).</summary>
    public static (float[] samples, int rate) Concat(IReadOnlyList<(float[] s, int rate)> parts)
    {
        int rate = parts[0].rate;
        var all = new List<float>();
        foreach (var (s, r) in parts)
        {
            if (r == rate) { all.AddRange(s); continue; }
            double step = (double)r / rate;
            for (double x = 0; x < s.Length - 1; x += step)
            {
                int i = (int)x; double t = x - i;
                all.Add((float)(s[i] * (1 - t) + s[i + 1] * t));
            }
        }
        return (all.ToArray(), rate);
    }
}
