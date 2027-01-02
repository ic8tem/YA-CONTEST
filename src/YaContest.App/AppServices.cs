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
using YaContest.Radio.Audio;
using YaContest.Rtty;
using YaContest.Rtty.Cw;

namespace YaContest.App;

public sealed partial class AppServices : IDisposable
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
    AmpAdapter? _amp;
    AmpBandGuard? _ampGuard;
    SharedPort? _lanPort;
    YaContest.Radio.Ports.ILanAudio? _lanAudio;   // audio della radio in rete (se scelto)
    event Action<float[], int, int>? LanAudioIn;   // campioni dalla rete, già sul thread dell'interfaccia   // radio in rete (Kenwood KNS, Icom): porta propria, non del gestore delle COM
    PttController? _ptt;
    ICwKeyer? _cw;
    FskKeyer? _fsk;
    int _ritHz;
    CancellationTokenSource? _txCts;
    readonly Dictionary<string, double> _lastFreqOnBand = new();

    // RTTY in ricezione
    RttyEngine? _rtty;
    DispatcherTimer? _rttyTimer;
    readonly StringBuilder _rxPending = new();
    string _rttyError = "";

    // CW in ricezione (decodificatore di CWKey di IZ0JNY sull'ingresso audio)
    CwAudioDecoder? _cwRx;
    DispatcherTimer? _cwTimer;

    // rete
    ClusterClient? _cluster;
    N1mmBroadcaster? _n1mm;
    VhfLinkServer? _vhf;
    QsoRouter? _router;
    string _vhfBand = "", _vhfDx = "";
    double _vhfRotAz = double.NaN;
    WsjtxServer? _wsjtx;
    ScoreUploader? _upload;
    ClubLogClient? _clublog;
    readonly SendQueue<(Qso Q, StationInfo Me, string? Log)> _clQueue = new();
    CancellationTokenSource? _clCts;
    YaContest.Core.MultiOp.PeerLink? _link;
    string? _linkFile;
    public string MultiOpStatus => _link?.StatusText ?? "";
    QrzClient? _qrz;
    QrzLogbookClient? _qrzLog;
    readonly SendQueue<(Qso Q, StationInfo Me, string? Log)> _qrzQueue = new();
    volatile string? _scoreXml;
    volatile N1mmRadioInfo _radioSnapshot = new();
    int _ticks;

    public AppServices(MainWindow w, Settings s)
    {
        _w = w; _s = s;
        Diagnostics.Summary = DetailSummary;
        // clic sulla cascata: CW = aggancio del segnale; RTTY (cascata verticale) = sintonia a metà tra mark e space
        // CW: clic sinistro = la radio si sposta sul segnale (che finisce sul pitch); clic destro = split TX sul segnale
        _w.Digital.Waterfall.FrequencyClicked += CwTuneToAudio;
        _w.Digital.Waterfall.SplitClicked += CwSplitToAudio;
        _w.Digital.RttyWaterfall.CentreClicked += hz => _rttyRetune?.Invoke(hz);
        _w.Digital.FreeTextSend += t => Transmit(t, Mode.RTTY);   // riquadro del testo libero RTTY (Invio)
        _w.Digital.LiveText += RttyLiveType; _w.Digital.LiveFinish += RttyLiveFinish;   // lo stesso, in diretta
        _w.Digital.RttyWaterfall.HamClicked += () => _rttyRetune?.Invoke(_s.RttyMark + _s.RttyShift / 2.0);
        _w.Digital.RttyWaterfall.ToneClicked += which =>
        {
            var e = _rtty; if (e == null) return;
            var want = which == 0 || (int)e.MutedTone == which ? RttyTone.None : (RttyTone)which;
            try { e.MuteTone(want); } catch (Exception ex) { _w.Toast("RTTY: " + ex.Message); return; }
            _w.Digital.RttyWaterfall.MutedTone = (int)e.MutedTone;
            _w.Toast(e.MutedTone switch
            {
                RttyTone.Mark => "Mark escluso: si decodifica sul solo space (decoder A e B; con C scelto si mostra A). Clic di nuovo sul tono o al centro per riprenderlo",
                RttyTone.Space => "Space escluso: si decodifica sul solo mark (decoder A e B; con C scelto si mostra A). Clic di nuovo sul tono o al centro per riprenderlo",
                _ => "Di nuovo su entrambi i toni",
            });
        };
        _w.Digital.RttyTonesChanged += OnRttyTonesChanged;
        _w.Digital.RttyOptionsChanged += () =>
        {
            if (!_s.RttyRepeatMatch) { _repeat.Reset(); _repeatOut.Clear(); }
            var e = _rtty; if (e == null) return;
            try { e.Configure(e.MarkHz, e.SpaceHz, e.Baud, e.Decoders, RttyFlagsNow() | (e.Flags & RttyFlags.Reverse)); _s.Save(); }
            catch (Exception ex) { _w.Toast("RTTY: " + ex.Message); }
        };
    }

    // ================================================================== avvio e arresto
    public void Start()
    {
        _ = Task.Run(LoadDatabases);
        // banche dati incluse nel pacchetto: al primo avvio (e poi ogni 7 giorni) si aggiornano da internet dove è permesso
        if (_s.AutoUpdateDatabases && (_s.LastDbUpdate is not { } last || DateTime.UtcNow - last > TimeSpan.FromDays(7)))
            _ = Task.Delay(TimeSpan.FromSeconds(8)).ContinueWith(_ => UpdateDatabasesAsync(quiet: true));
        ScheduleRulesCheck();
        ScheduleAppUpdateCheck();
        ScheduleClockCheck();
        StartRadio();
        StartDenoise();
        StartAmp();
        StartSo2r();
        StartNetwork();
        OnContestChanged();
        if (_s.StartupNotice is { Length: > 0 } notice) { _s.StartupNotice = null; _s.Save(); _w.Toast(notice); }
    }

    int _clusterLines, _clusterSpots, _wsjtxPackets;

    /// <summary>Riga di stato del registro dettagliato, una al minuto.</summary>
    string DetailSummary() =>
        $"{_w.CurrentMode} {_w.FreqKHz:0.0} kHz; {RadioStatus}; ricezione CW {(_cwRx != null ? "accesa" : "spenta")}, RTTY {(_rtty != null ? "accesa" : "spenta")}; " +
        $"cluster {_cluster?.LastStatus ?? "spento"} ({Interlocked.Exchange(ref _clusterLines, 0)} righe, {Interlocked.Exchange(ref _clusterSpots, 0)} spot); " +
        $"WSJT-X {Interlocked.Exchange(ref _wsjtxPackets, 0)} messaggi; panadapter {(_pan != null ? "aperto" : "chiuso")}; QSO {_w.Session?.Log.Count ?? 0}";

    public void Restart()
    {
        Diagnostics.Apply(_s);   // password, chiavi e locatore possono essere cambiati
        StopAll();
        StartRadio();
        StartDenoise();
        StartAmp();
        StartSo2r();
        StartNetwork();
        OnContestChanged();
        _w.RefreshAll();
        PanadapterSourceChanged();   // sorgente del panadapter cambiata dalle impostazioni
    }

    public void Dispose() { _txWatch?.Dispose(); StopAll(); Safe(() => _tciOff?.Dispose()); CloseIcomIq(); Safe(() => _vhf?.Dispose()); _vhf = null; }   // IC-7610: I/Q spento (1A 0B 00) anche all'uscita

    int _startGen;

    void StopAll()
    {
        _startGen++;
        AbortTx();
        StopRttyRx();
        StopCwRx();
        StopDenoise(); StopRecorder();
        Safe(() => _cluster?.Dispose()); _cluster = null;
        Safe(() => _n1mm?.Dispose()); _n1mm = null;
        // il collegamento col modulo VHF resta aperto (il modulo si chiuderebbe, col panadapter che ha in prestito l'SDR):
        // si chiude solo se l'impostazione è spenta (StartNetwork) o all'uscita (Dispose)
        Safe(() => _router?.Dispose()); _router = null;
        Safe(() => _wsjtx?.Dispose()); _wsjtx = null;
        Safe(() => _upload?.Dispose()); _upload = null;
        Safe(() => _clCts?.Cancel()); _clCts = null; _clublog = null;
        Safe(() => _qrz?.Dispose()); _qrz = null; _qrzLog = null;
        StopLink();
        Safe(() => _cw?.Dispose()); _cw = null;
        Safe(() => _fsk?.Dispose()); _fsk = null;
        StopPtt();
        Safe(() => _tci?.Dispose()); _tci = null;
        Safe(_rotors.Dispose); _rotors.Selected = null;
        StopRemote();
        _stopping = true; CloseAudioIq(); _stopping = false;   // la IF 12 kHz si toglie finché la radio risponde
        CloseScopeTap();   // prima della radio: lo spegnimento dello scopio passa dalla sua porta
        Safe(() => _rig?.Dispose()); _rig = null; ResetRigFilter();
        foreach (var p in _ports) Safe(() => p.Release());
        _ports.Clear(); _rigPort = null;
        Safe(() => _lanAudio?.Dispose()); _lanAudio = null;
        Safe(() => _lanPort?.Dispose()); _lanPort = null; _kenwoodLan = null;
        StopSo2r();
        Safe(() => _amp?.Dispose()); _amp = null; _ampGuard = null; _ampNoAnswerShown = false; _w.SetAmpStatus("");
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
            // prima la cartella dell'utente, poi le copie incluse nel pacchetto (data/db): un file con lo stesso nome
            // nella cartella dell'utente (scaricato o messo da lui) sostituisce quello incluso
            var seen = new HashSet<string>();
            foreach (var dir in new[] { DataDir, appData, Path.Combine(appData, "db") })
            {
                if (!Directory.Exists(dir)) continue;
                foreach (var f in Directory.EnumerateFiles(dir))
                {
                    var name = Path.GetFileName(f).ToUpperInvariant();
                    if (!seen.Add(name)) continue;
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
            LoadIota(notes);
            TrimMemoryOnce();
            LoadHistoryForContest();
            InvalidateSpotHints();
            ResetLocCountries();
        }
        catch (Exception ex) { Diagnostics.Write("Banche dati", ex); }
        DataStatus = notes.Count == 0 ? "Nessuna banca dati (metti Master.dta, MASTER.SCP, call history in " + DataDir + " oppure Impostazioni › Scarica cty.dat e MASTER.SCP aggiornati)" : "Banche dati: " + string.Join(", ", notes);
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

    static int _trimmed;

    /// <summary>
    /// Una volta sola, dieci secondi dopo il primo caricamento delle banche dati: la memoria usata per leggerle e per aprire la
    /// finestra si compatta e si restituisce al sistema (poi il programma lavora con quella che serve davvero).
    /// </summary>
    static void TrimMemoryOnce()
    {
        if (Interlocked.Exchange(ref _trimmed, 1) == 1) return;
        _ = Task.Delay(TimeSpan.FromSeconds(10)).ContinueWith(_ =>
        {
            System.Runtime.GCSettings.LargeObjectHeapCompactionMode = System.Runtime.GCLargeObjectHeapCompactionMode.CompactOnce;
#if NET7_0_OR_GREATER
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, true, true);
#else
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, true, true);
#endif
        }, TaskScheduler.Default);
    }

    /// <summary>Scarica cty.dat (AD1C, country-files.com) e MASTER.SCP (supercheckpartial.com) e li ricarica.</summary>
    /// <summary>Marca e modello della radio dal numero Hamlib (es. 2043 → «Kenwood TS-590SG»); se non si trova, «Hamlib numero».</summary>
    string RigName(int model)
    {
        try
        {
            var e = RigCatalog.Load(_s.HamlibPath).FirstOrDefault(x => x.Model == model);
            if (e != null) return $"{e.Manufacturer} {e.Name}".Trim();
        }
        catch { }
        return "Hamlib " + model;
    }

    public bool HasMasterDb => _scp.Count > 0;

    public async Task UpdateDatabasesAsync(bool quiet = false)
    {
        var files = new (string url, string path)[]
        {
            ("https://www.country-files.com/cty/cty.dat", Path.Combine(Settings.ConfigDir, "cty.dat")),
            ("https://www.supercheckpartial.com/MASTER.SCP", Path.Combine(DataDir, "MASTER.SCP")),
        };
        var done = new List<string>(); var same = new List<string>();
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("YA-CONTEST/" + Version);
        // richieste condizionali (ETag / Last-Modified): se il file non è cambiato il server risponde 304 e non si riscarica
        var tagsPath = Path.Combine(Settings.ConfigDir, "aggiornamenti.json");
        Dictionary<string, string> tags;
        try { tags = File.Exists(tagsPath) ? System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(tagsPath)) ?? new() : new(); } catch { tags = new(); }
        foreach (var (url, path) in files)
        {
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                if (File.Exists(path))
                {
                    if (tags.TryGetValue(url + "|etag", out var et)) req.Headers.TryAddWithoutValidation("If-None-Match", et);
                    if (tags.TryGetValue(url + "|lm", out var lm)) req.Headers.TryAddWithoutValidation("If-Modified-Since", lm);
                }
                using var r = await http.SendAsync(req);
                if (r.StatusCode == System.Net.HttpStatusCode.NotModified) { same.Add(Path.GetFileName(path)); continue; }
                r.EnsureSuccessStatusCode();
                var data = await r.Content.ReadAsByteArrayAsync();
                if (data.Length < 1000) throw new InvalidDataException("file troppo corto");
                // il server può rispondere con una pagina HTML (anti-bot, errore): mai sostituire il file buono con quella
                var head = System.Text.Encoding.Latin1.GetString(data, 0, Math.Min(data.Length, 4000));
                if (head.Contains("<html", StringComparison.OrdinalIgnoreCase) || head.Contains("<!DOCTYPE", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("il server ha risposto con una pagina web invece del file");
                if (path.EndsWith("cty.dat", StringComparison.OrdinalIgnoreCase))
                {
                    var text = System.Text.Encoding.Latin1.GetString(data);
                    int entities = 0;
                    try { entities = YaContest.Core.Geo.CtyDat.Parse(text).Entities.Count; } catch { }
                    if (entities < 300) throw new InvalidDataException($"cty.dat non valido ({entities} paesi)");
                }
                else if (path.EndsWith(".SCP", StringComparison.OrdinalIgnoreCase))
                {
                    var lines = System.Text.Encoding.Latin1.GetString(data).Split('\n');
                    int calls = lines.Count(l => l.Length >= 3 && !l.StartsWith("#") && l.Trim().All(ch => char.IsLetterOrDigit(ch) || ch == '/'));
                    if (calls < 10000) throw new InvalidDataException($"MASTER.SCP non valido ({calls} nominativi)");
                }
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                await File.WriteAllBytesAsync(path + ".tmp", data);
                File.Move(path + ".tmp", path, true);
                if (r.Headers.ETag != null) tags[url + "|etag"] = r.Headers.ETag.ToString(); else tags.Remove(url + "|etag");
                if (r.Content.Headers.LastModified is { } when) tags[url + "|lm"] = when.ToString("R"); else tags.Remove(url + "|lm");
                done.Add(Path.GetFileName(path));
            }
            catch (Exception ex) { Diagnostics.Write("Aggiornamento " + url, ex); if (!quiet) _w.Toast($"{Path.GetFileName(path)} non scaricato: {ErrorText.Of(ex)}"); }
        }
        if (done.Count + same.Count > 0) { _s.LastDbUpdate = DateTime.UtcNow; try { _s.Save(); } catch { } }
        try { Directory.CreateDirectory(Settings.ConfigDir); File.WriteAllText(tagsPath, System.Text.Json.JsonSerializer.Serialize(tags)); } catch { }
        if (done.Count == 0) { if (same.Count > 0 && !quiet) _w.Toast("Già aggiornati: " + string.Join(", ", same)); return; }
        await Task.Run(LoadDatabases);
        Ui(() => _w.ReloadCty());   // l'interfaccia si tocca solo dal suo thread
        _w.Toast("Aggiornati: " + string.Join(", ", done));
    }

    bool NoDb => _w.Session?.Def.NoCallDatabases == true;

    public IReadOnlyList<string> Partial(string frag, int max)
    {
        // come CT, Win-Test e DXLog: prima i nominativi già nel log (anche quelli che il master non ha), poi il master;
        // a parità, prima quelli che cominciano col frammento (come la seconda finestra di QARTest)
        var log = _w.Session?.Log.Select(q => q.Call).Where(c => PartialHit(c, frag)).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? new List<string>();
        if (NoDb) return log.Take(max).ToList();   // regolamento (es. WRTC): solo i nominativi già lavorati
        List<string> db;
        try { db = _scp.PartialMatches(frag, max * 2).ToList(); } catch { db = new(); }
        var f = frag.Trim().ToUpperInvariant();
        return log.Concat(db.OrderByDescending(c => c.StartsWith(f, StringComparison.OrdinalIgnoreCase)))
                  .Distinct(StringComparer.OrdinalIgnoreCase).Take(max).ToList();
    }

    /// <summary>Il frammento sta nel nominativo («?» = un carattere qualsiasi, come in CT).</summary>
    static bool PartialHit(string call, string frag)
    {
        var f = frag.Trim().ToUpperInvariant();
        if (!f.Contains('?')) return call.Contains(f, StringComparison.OrdinalIgnoreCase);
        var c = call.ToUpperInvariant();
        for (int i = 0; i + f.Length <= c.Length; i++)
        {
            int k = 0;
            while (k < f.Length && (f[k] == '?' || f[k] == c[i + k])) k++;
            if (k == f.Length) return true;
        }
        return false;
    }

    /// <summary>
    /// Stato del nominativo per i colori del check (come N1MM/Win-Test): "dupe" (doppio sulla banda), "mult2" (due o
    /// più moltiplicatori nuovi), "mult1", "worked" (lavorato su un'altra banda), "new", o "" senza contest.
    /// </summary>
    public string CallStatus(string call)
    {
        var session = _w.Session;
        if (session == null || call.Length < 3) return "";
        try
        {
            var q = new Qso { TimeUtc = DateTime.UtcNow, FreqKHz = _w.FreqKHz, Band = _w.CurrentBand, Mode = _w.CurrentMode, Call = call, RcvdExch = Array.Empty<string>() };
            var ev = session.Engine.Evaluate(q, session.Log);
            if (ev.IsDupe) return "dupe";
            int mc = MainWindow.MultCount(ev);
            if (mc >= 2) return "mult2";
            if (mc == 1) return "mult1";
            return session.Log.Any(x => x.Call.Equals(call, StringComparison.OrdinalIgnoreCase)) ? "worked" : "new";
        }
        catch { return ""; }
    }

    /// <summary>Ricerca inversa per locatore (VHF): prima i nominativi del log in quel quadrato, poi le banche dati.</summary>
    public List<string> CallsInLocator(string prefix, int max = 24)
    {
        var p = prefix.Trim().ToUpperInvariant();
        var res = new List<string>();
        var s = _w.Session;
        if (s != null) lock (s.Log) res.AddRange(s.Log.Where(q => q.RcvdExch.Any(e => e != null && e.StartsWith(p, StringComparison.OrdinalIgnoreCase) && YaContest.Core.Geo.Locator.IsValid(e))).Select(q => q.Call));
        if (!NoDb) lock (_locLock) res.AddRange(_locators.CallsInLocator(p, max));
        return res.Distinct(StringComparer.OrdinalIgnoreCase).Take(max).ToList();
    }

    /// <summary>Il nominativo è nei database (MASTER.SCP/Master.dta); null se non ce n'è uno caricato o il contest li vieta.</summary>
    public bool ScpAvailable => !NoDb && _scp.Count > 0;

    public bool? KnowsCall(string call)
    {
        if (NoDb || _scp.Count == 0) return null;
        try { return _scp.Contains(call); } catch { return null; }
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

    /// <summary>
    /// N+1 con il dettaglio dell'errore (per evidenziare i caratteri diversi): log del contest, master e call history,
    /// senza doppioni; ordinati per errore tipico del modo.
    /// </summary>
    public IReadOnlyList<YaContest.Core.Data.ScpCandidate> NPlusOneDetailed(string frag, Mode mode, int max)
    {
        var m = mode switch { Mode.CW => "CW", Mode.RTTY or Mode.PSK => "RTTY", Mode.SSB or Mode.FM or Mode.AM => "SSB", _ => "CW" };
        var res = new List<YaContest.Core.Data.ScpCandidate>();
        try
        {
            foreach (var c in _w.Session?.Log.Select(q => q.Call).Distinct(StringComparer.OrdinalIgnoreCase) ?? Enumerable.Empty<string>())
                if (YaContest.Core.Data.ScpDatabase.Compare(frag, c, m) is { } e) res.Add(e with { Score = e.Score + 0.5 });   // il log prima
            if (!NoDb) res.AddRange(_scp.NPlusOne(frag, m, max * 2));
        }
        catch { }
        return res.Where(c => !c.Call.Equals(frag, StringComparison.OrdinalIgnoreCase))
                  .GroupBy(c => c.Call, StringComparer.OrdinalIgnoreCase).Select(g => g.OrderByDescending(c => c.Score).First())
                  .OrderByDescending(c => c.Score).Take(max).ToList();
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
            return r.Best + (r.Conflict ? " (in conflitto: " + LocatorDatabase.ConflictText(r) + ")" : "");
        }
        catch { return null; }
    }

    /// <summary>
    /// Locatore noto del nominativo, solo il valore (per compilare, mappa, azimut). Priorità: lo stesso nominativo già nel
    /// log del contest (un'altra banda), poi call history, poi banche dati (CALL3, vhf.csv, EME). Per /P, /M, /MM, /AM
    /// niente dalle banche dati: da portatile il locatore può essere un altro.
    /// </summary>
    public string? KnownLocator(string call)
    {
        call = call.Trim().ToUpperInvariant();
        if (call.Length < 3) return null;
        var fromLog = _w.Session?.Log.Where(q => q.Call.Equals(call, StringComparison.OrdinalIgnoreCase) && q.Counts)
            .SelectMany(q => q.RcvdExch).LastOrDefault(x => x.Length >= 6 && YaContest.Core.Geo.Locator.IsValid(x));
        if (fromLog != null) return fromLog.ToUpperInvariant()[..6];
        string? db = null;
        if (!(call.EndsWith("/P") || call.EndsWith("/M") || call.EndsWith("/MM") || call.EndsWith("/AM")))
            try { lock (_locLock) db = _locators.Lookup(call).Best; } catch { }
        if (HistoryFor(call) is { } h)
            foreach (var k in new[] { "locator", "Loc1", "LOC1", "Grid", "GRID", "Locator", "loc1" })
                if (h.TryGetValue(k, out var v) && v.Length >= 4 && YaContest.Core.Geo.Locator.IsValid(v)) return LocatorConfirm.Fuller(v.ToUpperInvariant(), db);
        return db;
    }

    /// <summary>
    /// Contest VHF: locatore scritto diverso da quello del QSO precedente con la stessa stazione, dalla call history o dalle
    /// banche dati (MasterVHF.dta, CALL3, EME/GHz, vhf.csv); null se combacia o non si sa nulla.
    /// </summary>
    public YaContest.Core.Data.ExpectedLocator? LocatorMismatch(string call, string written)
    {
        call = call.Trim().ToUpperInvariant();
        if (call.Length < 3) return null;
        try
        {
            var fromLog = _w.Session?.Log.Where(q => q.Call.Equals(call, StringComparison.OrdinalIgnoreCase) && !q.IsDupe)
                .SelectMany(q => q.RcvdExch).LastOrDefault(x => x.Length >= 4 && x.Any(char.IsLetter) && YaContest.Core.Geo.Locator.IsValid(x));
            string? hist = null;
            if (!NoDb && HistoryFor(call) is { } h)
                foreach (var k in new[] { "locator", "Loc1", "LOC1", "Grid", "GRID", "Locator", "loc1" })
                    if (h.TryGetValue(k, out var v) && v.Length >= 4 && YaContest.Core.Geo.Locator.IsValid(v)) { hist = v; break; }
            IReadOnlyList<YaContest.Core.Data.LocatorCandidate>? db = null;
            if (!NoDb && !(call.EndsWith("/P") || call.EndsWith("/M") || call.EndsWith("/MM") || call.EndsWith("/AM")))
                lock (_locLock) db = _locators.Lookup(call).Candidates;
            return YaContest.Core.Data.LocatorConfirm.Mismatch(written, fromLog, hist, db);
        }
        catch { return null; }
    }

    /// <summary>Uscita dal campo nominativo: aggiorna mappa e rotore se richiesto.</summary>
    public void Lookup(string call)
    {
        call = call.Trim().ToUpperInvariant();
        if (call.Length < 3 || _w.Session == null) return;
        var loc = KnownLocator(call);
        if (loc != null && loc.Length >= 6) _w.Map.SetSpots(new[] { (call, loc[..6]) });
    }

    /// <summary>Audio della radio in rete: i campioni vanno ai decodificatori sul thread dell'interfaccia.</summary>
    void AttachLanAudio(YaContest.Radio.Ports.ILanAudio a)
    {
        _lanAudio = a;
        a.Received += (x, n, rate) => { var copy = new float[n]; Array.Copy(x, copy, n); Ui(() => { try { LanAudioIn?.Invoke(copy, n, rate); } catch { } }); };
        try { a.Start(); } catch (Exception ex) { Diagnostics.Write("Audio LAN", ex); _w.Toast("Audio in rete: " + ErrorText.Of(ex)); }
    }

    /// <summary>
    /// Porta delle linee del PTT: quella scelta; se vuota, la porta del CW quando il CW va su DTR/RTS (interfacce a
    /// due linee: DTR = CW, RTS = PTT), altrimenti quella del CAT.
    /// </summary>
    string PttPortName =>
        _s.PttPort.Length > 0 ? _s.PttPort
        : _s.CwKeyer is "dtr" or "rts" && _s.CwPort.Length > 0 ? _s.CwPort
        : _s.RigPort;

    /// <summary>
    /// Porta del CW su DTR/RTS: quella scelta; se vuota e il PTT va su DTR/RTS di un'altra porta scelta, quella del PTT
    /// (interfacce a due linee, es. COM5: DTR = CW, RTS = PTT); altrimenti quella del CAT.
    /// </summary>
    string CwLinePortName =>
        _s.CwPort.Length > 0 ? _s.CwPort
        : _s.PttMethod is "dtr" or "rts" && _s.PttPort.Length > 0 ? _s.PttPort
        : _s.RigPort;

    // ================================================================== regolamenti: controllo mensile
    public static string RulesStorePath => Path.Combine(Settings.ConfigDir, "regolamenti.json");
    bool _rulesRunning;

    /// <summary>Una volta al mese, due minuti dopo l'avvio e senza disturbare, si ricontrollano i regolamenti.</summary>
    void ScheduleRulesCheck()
    {
        if (!_s.RulesMonthlyCheck) return;
        var store = YaContest.Core.Net.RulesWatcher.Store.Load(RulesStorePath);
        if (DateTime.UtcNow - store.LastCheckUtc < TimeSpan.FromDays(30)) return;
        DispatcherTimer.RunOnce(() => _ = CheckRulesAsync(false), TimeSpan.FromMinutes(2));
    }

    /// <summary>Scarica i regolamenti ufficiali (rulesUrl) e segnala quelli cambiati dall'ultimo controllo.</summary>
    public async Task CheckRulesAsync(bool manual)
    {
        if (_rulesRunning) { if (manual) _w.Toast("Controllo dei regolamenti già in corso"); return; }
        _rulesRunning = true;
        try
        {
            var list = _w.Definitions.Where(d => d.RulesUrl.Length > 0).Select(d => (d.Id, d.Name, d.RulesUrl)).ToList();
            if (manual) _w.Toast($"Controllo di {list.Count} regolamenti in corso (qualche minuto)…");
            var store = YaContest.Core.Net.RulesWatcher.Store.Load(RulesStorePath);
            bool first = store.Hashes.Count == 0;
            var res = await Task.Run(() => new YaContest.Core.Net.RulesWatcher().CheckAsync(list, store)).ConfigureAwait(true);
            store.Save(RulesStorePath);
            int changed = res.Count(r => r.Status == "cambiato"), errors = res.Count(r => r.Status == "errore");
            if (first) _w.Toast($"Regolamenti: situazione di partenza registrata ({res.Count - errors} pagine; {errors} non raggiungibili). Al prossimo controllo vedrai i cambiati.");
            else if (changed > 0) _w.Toast($"{changed} regolamenti cambiati: Aiuto › Regolamenti cambiati");
            else if (manual) _w.Toast($"Nessun regolamento cambiato ({errors} pagine non raggiungibili)");
        }
        catch (Exception ex) { Diagnostics.Write("Regolamenti", ex); if (manual) _w.Toast("Controllo dei regolamenti: " + ErrorText.Of(ex)); }
        finally { _rulesRunning = false; }
    }

    // ================================================================== amplificatore
    void StartAmp()
    {
        try
        {
            var a = AmpAdapter.Create(_s);
            if (a == null) return;
            _amp = a;
            var g = _ampGuard = new AmpBandGuard(a, () => new AmpBandOptions
            {
                AmpType = _s.AmpType, Excluded = AmpExcluded, Action = _s.AmpOutOfBand, AutoOperate = _s.AmpAutoOperate, ContestWarn = _s.AmpContestBandWarn,
            }, () => _w.Session?.Def.Bands, m => Ui(() => _w.Toast(m)));
            a.Changed += v => { Ui(() => _w.SetAmpStatus(v.Compact(), v.Fault.Length > 0)); try { g.OnStateChanged(); } catch { } };
            a.Alert += m => Ui(() => _w.Toast(m));
            a.NoAnswer += () => Ui(() => AmpNoAnswerNotice(a));
            _w.SetAmpStatus(a.View.Compact());
            _ = a.StartAsync().ContinueWith(t => { if (t.IsFaulted) Ui(() => _w.SetAmpStatus("Ampli: " + ErrorText.Of(t.Exception!.InnerException ?? t.Exception), true)); });
        }
        catch (Exception ex) { Diagnostics.Write("Amplificatore", ex); _w.Toast("Amplificatore: " + ErrorText.Of(ex)); }
    }

    bool _ampNoAnswerShown;

    /// <summary>«Amplificatore non risponde: è acceso?» con il pulsante «Accendi» (una volta per avvio dell'amplificatore).</summary>
    void AmpNoAnswerNotice(AmpAdapter a)
    {
        if (!ReferenceEquals(a, _amp) || _ampNoAnswerShown || !a.View.NoAnswer) return;
        _ampNoAnswerShown = true;
        var text = AmpView.NoAnswerText + "\n\nNessuna risposta dall'amplificatore da 5 secondi. Controlla che sia acceso e che il cavo seriale sia collegato alla porta scelta in Impostazioni › Radio, keyer e audio › Amplificatore." +
            (a.CanPowerOn ? "\n\n«Accendi» manda l'impulso di accensione sulle linee DTR/RTS della porta (serve il cavo che porta queste linee all'ingresso di accensione). Lo stesso fa un clic sullo stato dell'ampli in basso." : "");
        new NoticeDialog("Amplificatore", text, a.CanPowerOn ? "Accendi" : null, a.CanPowerOn ? () => AmpPowerOn() : null).Show(_w);
    }

    /// <summary>Accensione dell'amplificatore da computer (ACOM: impulso su DTR/RTS).</summary>
    public void AmpPowerOn()
    {
        var a = _amp; if (a == null) return;
        _w.Toast("Ampli: impulso di accensione…");
        _ = a.PowerOn().ContinueWith(t => Ui(() => _w.Toast(t.IsFaulted ? "Ampli: " + ErrorText.Of(t.Exception!.InnerException ?? t.Exception) : "Ampli: impulso di accensione mandato")));
    }

    /// <summary>Amplificatore: OPER/STBY (clic sulla barra di stato); se non risponde e si può, lo accende.</summary>
    public void AmpToggleOperate()
    {
        var a = _amp; if (a == null) return;
        if (a.View.NoAnswer && a.CanPowerOn) { AmpPowerOn(); return; }
        _ = a.SetOperate(a.View.Operate != true).ContinueWith(t => { if (t.IsFaulted) Ui(() => _w.Toast("Ampli: " + ErrorText.Of(t.Exception!.InnerException ?? t.Exception))); });
    }

    public void AmpReset()
    {
        var a = _amp; if (a == null) return;
        _ = a.Reset().ContinueWith(t => { if (t.IsFaulted) Ui(() => _w.Toast("Ampli: " + ErrorText.Of(t.Exception!.InnerException ?? t.Exception))); });
    }

    // ================================================================== radio
    void StartRadio()
    {
        try
        {
            Diagnostics.Trace(LogTopic.Radio, "Radio", $"tipo {_s.RigType}, {RigName(_s.HamlibModel)} (modello Hamlib {_s.HamlibModel}), porta {_s.RigPort} {_s.RigBaud} baud, ponte interno {(_s.RigShareThroughBridge ? "sì" : "no")}, PTT {_s.PttMethod} {_s.PttPort}, CW {_s.CwKeyer} {_s.CwPort}, RTTY {_s.RttyTx} {_s.RttyFskPort}");
            switch (_s.RigType)
            {
                case "hamlib":
                    if (!HamlibNative.IsLoaded && !HamlibNative.Load(string.IsNullOrWhiteSpace(_s.HamlibPath) ? null : _s.HamlibPath))
                    { _w.Toast("Hamlib non trovata: " + HamlibNative.Error); break; }
                    var o = new HamlibRigOptions { Model = _s.HamlibModel, DisplayName = RigName(_s.HamlibModel), PttType = _s.PttMethod == "cat" ? HamlibPttType.Rig : HamlibPttType.None, ReadTx = _s.ReadRadioTx, FollowMain = FollowMainOf(_s.HamlibModel) };
                    if (_s.HamlibModel > 10 && _s.RigPort.Length > 0)
                    {
                        if (_s.RigShareThroughBridge) { _rigPort = Acquire(_s.RigPort, _s.RigBaud); o.SharedPort = _rigPort; }
                        else { o.Pathname = _s.RigPort; o.Baud = _s.RigBaud; }
                    }
                    _rig = new HamlibRig(o) { ModeOptions = ModeOptions() };
                    break;
                case "kenwood-lan":
                {
                    // Kenwood TS-890S / TS-990S via LAN (KNS): YA-CONTEST fa il login e Hamlib parla CAT dal ponte locale
                    if (!HamlibNative.IsLoaded && !HamlibNative.Load(string.IsNullOrWhiteSpace(_s.HamlibPath) ? null : _s.HamlibPath))
                    { _w.Toast("Hamlib non trovata: " + HamlibNative.Error); break; }
                    if (_s.RigLanHost.Length == 0) { _w.Toast("Kenwood in rete: manca l'indirizzo IP della radio (Impostazioni › Radio)"); break; }
                    bool is990 = _s.HamlibModel == YaContest.Radio.Kenwood.KenwoodLanTransport.HamlibModelTs990S;
                    var lan = new YaContest.Radio.Kenwood.KenwoodLanTransport(new YaContest.Radio.Kenwood.KenwoodLanSettings
                    {
                        Host = _s.RigLanHost, Port = _s.RigLanPort > 0 ? _s.RigLanPort : 60000, User = _s.RigLanUser, Password = _s.RigLanPassword,
                        IsAdmin = _s.RigLanAdmin, Model = is990 ? YaContest.Radio.Kenwood.KenwoodLanModel.Ts990 : YaContest.Radio.Kenwood.KenwoodLanModel.Ts890,
                    });
                    lan.Trace = Diagnostics.Tap(LogTopic.Radio, "Kenwood LAN");
                    lan.StatusChanged += (st, msg) => Ui(() => { if (msg.Length > 0) _w.Toast("Kenwood LAN: " + msg); _w.RefreshAll(); });
                    _lanPort = new SharedPort(lan); _kenwoodLan = lan;
                    // audio TX attenuato come IP-TRX-CTRL di IC8TEM (misura di open890rc su ARCP-890: la radio arriva al fondo scala
                    // molto prima del PCM pieno); da verificare alla radio con l'ALC
                    if (_s.RigLanAudio) AttachLanAudio(new YaContest.Radio.Kenwood.KenwoodLanAudio(lan, new YaContest.Radio.Kenwood.KenwoodLanAudioSettings { TxGain = KenwoodTs890TxGain }));
                    int model = is990 || _s.HamlibModel == YaContest.Radio.Kenwood.KenwoodLanTransport.HamlibModelTs890S ? _s.HamlibModel : YaContest.Radio.Kenwood.KenwoodLanTransport.HamlibModelTs890S;
                    _rig = new HamlibRig(new HamlibRigOptions { Model = model, DisplayName = RigName(model), PttType = HamlibPttType.Rig, SharedPort = _lanPort, ReadTx = _s.ReadRadioTx }) { ModeOptions = ModeOptions() };
                    break;
                }
                case "icom-lan":
                {
                    // Icom in rete (protocollo RS-BA1, come wfview): YA-CONTEST fa il login UDP e Hamlib parla CI-V dal ponte locale
                    if (!HamlibNative.IsLoaded && !HamlibNative.Load(string.IsNullOrWhiteSpace(_s.HamlibPath) ? null : _s.HamlibPath))
                    { _w.Toast("Hamlib non trovata: " + HamlibNative.Error); break; }
                    if (_s.RigLanHost.Length == 0) { _w.Toast("Icom in rete: manca l'indirizzo IP della radio (Impostazioni › Radio)"); break; }
                    var icom = new YaContest.Radio.Icom.IcomLanTransport(new YaContest.Radio.Icom.IcomLanSettings
                    {
                        Host = _s.RigLanHost, ControlPort = _s.RigLanPort > 0 ? _s.RigLanPort : 50001, User = _s.RigLanUser, Password = _s.RigLanPassword,
                        EnableAudio = _s.RigLanAudio,
                    });
                    if (_s.RigLanAudio && icom.Audio != null) AttachLanAudio(icom.Audio);
                    _icomLan = icom;   // scopio della radio per il panadapter (sorgente «spettro della radio»)
                    icom.Trace = Diagnostics.Tap(LogTopic.Radio, "Icom LAN");
                    icom.StatusChanged += (st, msg) => Ui(() => { if (msg.Length > 0) _w.Toast("Icom LAN: " + msg); _w.RefreshAll(); });
                    _lanPort = new SharedPort(icom) { Trace = Diagnostics.Tap(LogTopic.Radio, "CI-V in rete") };
                    _rig = new HamlibRig(new HamlibRigOptions { Model = _s.HamlibModel, DisplayName = RigName(_s.HamlibModel), PttType = HamlibPttType.Rig, SharedPort = _lanPort, ReadTx = _s.ReadRadioTx, FollowMain = FollowMainOf(_s.HamlibModel) }) { ModeOptions = ModeOptions() };
                    break;
                }
                case "ip-trx-ctrl":
                    // radio della stazione attraverso un server IP-TRX-CTRL (di IC8TEM): CAT, PTT, CW e audio cifrati in rete
                    _rig = StartRemoteRig();
                    break;
                case "rigctld":
                    var (h, p) = HostPort(_s.RigctldHost, 4532);
                    _rig = new RigctldRig(h, p) { ModeOptions = ModeOptions(), ReadTx = _s.ReadRadioTx };
                    break;
            }
        }
        catch (Exception ex) { Diagnostics.Write("Radio", ex); _w.Toast("Radio: " + ErrorText.Of(ex)); _rig = null; }

        if (_rig != null)
        {
            _bandRead = false;
            if (_rig is YaContest.Radio.DeviceWorker dw) dw.Trace = Diagnostics.Tap(LogTopic.Radio, "CAT");
            void RigState(IRig r) { if (Diagnostics.On(LogTopic.Radio)) Diagnostics.Trace(LogTopic.Radio, "Radio", $"{r.FreqKHz:0.00} kHz {r.RawMode} filtro {r.FilterHz} Hz{(r.Split ? $" split TX {r.TxFreqKHz:0.00}" : "")}{(r.RitHz != 0 ? $" RIT {r.RitHz}" : "")}"); }
            _rig.FrequencyChanged += RigState; _rig.ModeChanged += RigState; _rig.FilterChanged += RigState;
            _rig.FrequencyChanged += r => { if (r.FreqKHz > 0) { try { BandFollow(r.FreqKHz); BandTell.Tell(RigToRf(r.FreqKHz), HasXvtr); } catch { } } Ui(() => { if (r.FreqKHz > 0) { var rf = RigToRf(r.FreqKHz); _w.SetRadio(rf, null); Remember(rf); } }); };
            _rig.FrequencyChanged += r => Ui(() => ListenChanged(r));
            _rig.ModeChanged += r => Ui(() => RigMode(r));
            _rig.FilterChanged += r => Ui(OnRigFilterRead);
            var (cat, catRig) = (StartCatWatch(), _rig);
            _rig.StatusChanged += (st, msg) => Ui(() => { CatStatus(cat, catRig, st == DeviceStatus.Connected); _w.RefreshAll(); ShowRigFilter(); if (st == DeviceStatus.Connected) { _ = ReadRigPitchAsync(); RestoreIf12AtStart(); } });
            var rig = _rig;
            _ = Task.Run(async () =>
            {
                try { await rig.ConnectAsync().ConfigureAwait(false); }
                catch (Exception ex) { Ui(() => _w.Toast("Radio non collegata: " + ErrorText.Of(ex) + " (ritento)")); }
            });
        }

        // PTT
        try
        {
            // radio remota: il PTT passa sempre dal protocollo di IP-TRX-CTRL (DTR/RTS e VOX del PC non arrivano alla radio)
            _ptt = RemoteActive && _rig != null ? new PttController(PttMethod.Cat, null, _rig) : _s.PttMethod switch
            {
                "cat" when _rig != null => new PttController(PttMethod.Cat, null, _rig),
                "dtr" => LinePort(PttPortName) is { } pd ? new PttController(PttMethod.Dtr, pd) : null,
                "rts" => LinePort(PttPortName) is { } pr ? new PttController(PttMethod.Rts, pr) : null,
                _ => null,   // VOX o nessuno
            };
            // ritardo tra PTT e inizio dell'emissione (relè di radio e ampli) e coda prima di chiudere
            if (_ptt != null) _ptt.Changed += on => Diagnostics.Trace(LogTopic.Radio, "PTT", on ? "chiuso (trasmette)" : "aperto (riceve)");
            ApplyPttTimes();
        }
        catch (Exception ex) { Diagnostics.Write("PTT", ex); _w.Toast("PTT: " + ErrorText.Of(ex)); }
        StartPtt();

        // Keyer CW
        try
        {
            // radio remota: macro e testo CW vanno al server come testo; lì escono col metodo impostato sul server
            if (RemoteActive && _itcRig != null) { _cw = new YaContest.Radio.IpTrx.IpTrxCwKeyer(_itcRig); _cw.SetSpeed(_s.CwWpm); }
            else switch (_s.CwKeyer)
            {
                case "winkeyer" when _s.CwPort.Length > 0:
                    var port = _s.CwPort;
                    int startGen = _startGen;
                    _ = Task.Run(async () =>
                    {
                        // non collegato all'avvio: si riprova finché risponde, o finché cambiano le impostazioni
                        for (int n = 0; startGen == Volatile.Read(ref _startGen); n++)
                        try
                        {
                            if (n > 0) { await Task.Delay(5000).ConfigureAwait(false); if (startGen != Volatile.Read(ref _startGen)) return; }
                            var wk = await WinkeyerKeyer.OpenAsync(port).ConfigureAwait(false);
                            wk.SetSpeed(_s.CwWpm);
                            var times = PttTimes; wk.SetPttTiming(times.Lead, times.Tail);
                            wk.SetWeight(_s.CwWeight);
                            // nel frattempo le impostazioni sono cambiate (Restart): questo WinKeyer non serve più
                            Ui(() => { if (startGen != _startGen) { Safe(() => wk.Dispose()); return; } _cw = wk; _wkTimes = (-1, -1); ApplyPttTimes(); _w.Toast("WinKeyer pronto"); });
                            return;
                        }
                        catch (Exception ex) { if (n == 0) Ui(() => _w.Toast("WinKeyer: " + ErrorText.Of(ex) + " (ritento)")); }
                    });
                    break;
                case "dtr":
                case "rts":
                    var kp = LinePort(CwLinePortName);
                    if (kp != null)
                    {
                        // se il PTT usa la stessa linea del keyer non serve un PTT separato
                        var pttForCw = _ptt?.Method == (_s.CwKeyer == "dtr" ? PttMethod.Dtr : PttMethod.Rts) ? null : _ptt;
                        _cw = new SerialLineCwKeyer(kp, _s.CwKeyer == "dtr" ? PortLine.Dtr : PortLine.Rts, pttForCw) { Weight = Math.Clamp(_s.CwWeight, 25, 75) };
                        _cw.SetSpeed(_s.CwWpm);
                    }
                    break;
                case "cat" when _rig != null:
                    _cw = new RigCwKeyer(_rig, _s.CwCatPacing switch { "letters" => RigCwPacing.Letters, "words" => RigCwPacing.Words, _ => RigCwPacing.Auto }) { Trace = Diagnostics.Tap(LogTopic.Audio, "CW via CAT", false) };
                    Diagnostics.Trace(LogTopic.Audio, "CW via CAT", $"{_cw.Name}: testo {(((RigCwKeyer)_cw).ByWords ? "a parole" : "lettera per lettera")}");
                    _cw.SetSpeed(_s.CwWpm); break;
                case "audio":
                    _cw = new AudioCwKeyer(_s.AudioOutDevice, _ptt) { Weight = Math.Clamp(_s.CwWeight, 25, 75) }; _cw.SetSpeed(_s.CwWpm); break;
            }
        }
        catch (Exception ex) { Diagnostics.Write("Keyer CW", ex); _w.Toast("Keyer CW: " + ErrorText.Of(ex)); }

        // FSK
        try
        {
            switch (_s.RttyTx)
            {
                case "fsk-dtr":
                case "fsk-rts":
                    // porta FSK: quella scelta, altrimenti quella del PTT o del CW su linea (es. COM2), altrimenti quella del CAT
                    var fp = LinePort(_s.RttyFskPort.Length > 0 ? _s.RttyFskPort : PttPortName);
                    if (fp != null) _fsk = new FskKeyer(fp, _s.RttyTx == "fsk-dtr" ? PortLine.Dtr : PortLine.Rts, _ptt);
                    break;
                case "fsk-uart" when _s.RttyFskPort.Length > 0:
                    _fsk = new FskKeyer(_s.RttyFskPort, _ptt);
                    break;
            }
        }
        catch (Exception ex) { Diagnostics.Write("FSK", ex); _w.Toast("FSK: " + ErrorText.Of(ex)); }

        StartRotors();
    }

    /// <summary>Guadagno dell'audio TX verso il TS-890S in rete (IP-TRX-CTRL KenwoodKnsLink.TxAttenuation).</summary>
    const float KenwoodTs890TxGain = 0.09f;

    RigModeOptions ModeOptions() => new() { RttyAsAfsk = _s.RttyTx == "afsk", DataModeMeans = _s.RttyTx == "afsk" ? Mode.RTTY : Mode.DIGI, DataIsSsb = DataIsSsb };

    SharedPort Acquire(string name, int baud)
    {
        var p = SerialPortManager.Default.Find(name);
        if (p != null) { p.Acquire(later: true); _ports.Add(p); return p; }
        Diagnostics.Trace(LogTopic.Radio, "Porta " + name, $"apertura a {baud} baud");
        // la porta può mancare (cavo staccato, radio spenta): resta registrata, e CAT, rotori, PTT e keyer la riaprono da soli
        p = SerialPortManager.Default.Acquire(name, new SerialSettings(baud), later: true);
        if (!p.IsOpen) Diagnostics.Trace(LogTopic.Radio, "Porta " + name, "non aperta: " + p.LastError);
        p.Trace = Diagnostics.Tap(LogTopic.Radio, "Porta " + name);
        p.Faulted += m => Diagnostics.Trace(LogTopic.Radio, "Porta " + name, "GUASTO: " + m);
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
        var p = Acquire(name, name == _s.RigPort ? _s.RigBaud : 9600);
        if (!p.IsOpen) _w.Toast(p.LastError + " (riprovo alla prossima trasmissione)");
        return p;
    }

    static (string host, int port) HostPort(string s, int def)
    {
        var parts = s.Trim().Split(':');
        return (parts[0].Length > 0 ? parts[0] : "127.0.0.1", parts.Length > 1 && int.TryParse(parts[1], out var p) ? p : def);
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
                if (ListenText.Length > 0) parts.Add(ListenText);
                if (IfText.Length > 0) parts.Add(IfText);
            }
            if (_ritHz != 0) parts.Add($"RIT {_ritHz:+0;-0} Hz");
            if (_ptt != null && _ptt.Method is PttMethod.Dtr or PttMethod.Rts) parts.Add(_ptt.Name);
            if (_cw != null) parts.Add($"{_cw.Name} {_s.CwWpm} wpm");
            if (RotorNow?.Azimuth is double az) parts.Add($"rotore {az:0}°");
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

    /// <summary>Frequenza RF (kHz) del segnale udito a audioHz con il pitch CW attuale (CWR: banda laterale rovesciata).</summary>
    double CwAudioToKHz(double audioHz)
    {
        int sign = string.Equals(_rig?.RawMode, "CWR", StringComparison.OrdinalIgnoreCase) ? -1 : 1;
        return _w.FreqKHz + sign * (audioHz - _s.CwPitchHz) / 1000.0;   // il pitch della radio (impostazioni) è l'offset fra portante e nota
    }

    bool RigReady => _rig != null && _rig.Status == DeviceStatus.Connected && _w.FreqKHz > 0;

    void CwTuneToAudio(double audioHz)
    {
        if (!RigReady || _rig!.Ptt || RadioOnAir) { if (_cwRx != null) _cwRx.PitchHz = audioHz; return; }   // senza radio: solo il decoder segue il segnale
        double khz = Math.Round(CwAudioToKHz(audioHz), 2);
        SetFrequency(khz);
        if (_cwRx != null) _cwRx.PitchHz = _s.CwPitchHz;   // dopo lo spostamento il segnale cade sul pitch
    }

    void CwSplitToAudio(double audioHz)
    {
        if (!RigReady) { _w.Toast("Split: radio non collegata"); return; }
        if (_rig!.Ptt || RadioOnAir) return;   // mai comandi alla radio durante la trasmissione
        if (SplitTxKHz != null && Math.Abs(audioHz - _s.CwPitchHz) <= 15)
        {   // clic destro sul proprio pitch = split spento
            SplitOff();
            return;
        }
        SetSplitTx(Math.Round(CwAudioToKHz(audioHz), 2));   // anche qui niente TX nei segmenti dei beacon
    }

    /// <returns>Falso: la radio non ci può andare (e lo si è detto), non è cambiato niente.</returns>
    public bool SetFrequency(double khz, bool splitDone = false)
    {
        // radio remota (IP-TRX-CTRL): niente QSY durante la trasmissione (stato «in trasmissione» del programma, Transmitting);
        // il server lo rifiuterebbe comunque e il campo frequenza resterebbe sbagliato
        if (RemoteActive && QsyBlockedByTx()) return false;
        bool cat = _rig != null && _rig.Status == DeviceStatus.Connected;
        if (!FreqPossible(khz)) return false;
        var splitTx = SplitTxKHz;   // prima di BandGo: dopo, l'oscillatore è quello della banda nuova
        BandGo(khz);
        if (!splitDone && YaContest.Core.Contest.SplitHints.BandLeft(_w.FreqKHz, khz, splitTx)) SplitRitOff();
        Remember(_w.FreqKHz);
        // la radio è già su quella IF: non annuncerà niente, amplificatore e SO2R lo sanno da qui
        if (cat && BandSetup.Silent(_s.BandRows, _rig!.FreqKHz, khz)) BandTell.Tell(khz, true, silent: true);
        if (cat) _ = Run(() => _rig!.SetFreqAsync(RigToIf(khz)));   // transverter: la radio va sulla IF
        _w.SetRadio(khz, null);
        // col CAT la ricorda FrequencyChanged quando la radio ci è arrivata: se la rifiuta, lo schermo torna indietro e non si ricorda
        if (!cat) { Remember(khz); CatConfirm(); }
        return true;
    }

    public void SetMode(Mode m)
    {
        if (RemoteActive && Transmitting) { _w.Toast("In trasmissione: cambio di modo bloccato"); return; }
        if (_if12 != null)
        {
            if (m == _if12Mode) return;
            if (If12ModeOk(m)) If12Switch(m); else If12ModeLeft(target: m);   // spegnendosi mette lei la radio nel modo nuovo
            UpdateRx(m); return;
        }
        if (_rig != null && _rig.Status == DeviceStatus.Connected) _ = Run(() => _rig.SetModeAsync(m)); else CatConfirm();
        UpdateRx(m);
        if (_if12Back) Ui(() => If12Return());   // tornati in CW: la IF 12 kHz si riaccende
    }

    async Task Run(Func<Task> f)
    {
        try { await f().ConfigureAwait(false); }
        catch (Exception ex) { Ui(() => _w.Toast("Radio: " + ErrorText.Of(ex))); }
    }

    public void QsyBand(string band)
    {
        var b = Band.FromName(band);
        if (b == null) return;
        var mode = _w.CurrentMode;
        if (!_lastFreqOnBand.TryGetValue(b.Name + "/" + ModeKey(mode), out var f))
            f = DefaultFreq(b, mode);
        if (!FreqPossible(f)) return;
        SplitRitOff();
        SetFrequency(f, splitDone: true);
    }

    public static double DefaultFreq(Band b, Mode m)
    {
        // punti di partenza tipici nei contest (CW in fondo alla banda, fonia più in alto, RTTY a +80 kHz)
        double lo = b.LowKHz;
        // FT8/FT4: le frequenze standard di WSJT-X
        if (m is Mode.FT8 or Mode.FT4)
        {
            var ft = (b.Name, m) switch
            {
                ("160", Mode.FT8) => 1840, ("80", Mode.FT8) => 3573, ("40", Mode.FT8) => 7074, ("30", Mode.FT8) => 10136, ("20", Mode.FT8) => 14074,
                ("17", Mode.FT8) => 18100, ("15", Mode.FT8) => 21074, ("12", Mode.FT8) => 24915, ("10", Mode.FT8) => 28074, ("6", Mode.FT8) => 50313,
                ("4", Mode.FT8) => 70154, ("2", Mode.FT8) => 144174, ("70cm", Mode.FT8) => 432174, ("23cm", Mode.FT8) => 1296174,
                ("160", Mode.FT4) => 1843, ("80", Mode.FT4) => 3575, ("40", Mode.FT4) => 7047.5, ("20", Mode.FT4) => 14080, ("15", Mode.FT4) => 21140, ("10", Mode.FT4) => 28180,
                ("6", Mode.FT4) => 50318, ("2", Mode.FT4) => 144170, ("70cm", Mode.FT4) => 432170,
                _ => 0.0,
            };
            if (ft > 0) return ft;
        }
        return (b.Name, ModeKey(m)) switch
        {
            ("160", "PH") => 1840, ("80", "PH") => 3700, ("40", "PH") => 7100, ("20", "PH") => 14200, ("15", "PH") => 21250, ("10", "PH") => 28450,
            ("80", "DG") => 3580, ("40", "DG") => 7040, ("20", "DG") => 14080, ("15", "DG") => 21080, ("10", "DG") => 28080,
            // VHF/UHF/SHF: zone di chiamata in banda stretta (CW poco sotto, SSB sulla frequenza di attività dei contest)
            ("6", "PH") => 50150, ("4", "PH") => 70200, ("2", "PH") => 144300, ("1.25m", "PH") => 222100, ("70cm", "PH") => 432200,
            ("33cm", "PH") => 903100, ("23cm", "PH") => 1296200, ("13cm", "PH") => 2320200, ("9cm", "PH") => 3400100,
            ("6cm", "PH") => 5760100, ("3cm", "PH") => 10368200, ("1.2cm", "PH") => 24048200, ("6mm", "PH") => 47088200,
            ("6", "CW") => 50090, ("4", "CW") => 70050, ("2", "CW") => 144050, ("1.25m", "CW") => 222050, ("70cm", "CW") => 432050,
            ("33cm", "CW") => 903050, ("23cm", "CW") => 1296050, ("13cm", "CW") => 2320050, ("9cm", "CW") => 3400050,
            ("6cm", "CW") => 5760050, ("3cm", "CW") => 10368050, ("1.2cm", "CW") => 24048050, ("6mm", "CW") => 47088050,
            ("6", "DG") => 50300, ("4", "DG") => 70150, ("2", "DG") => 144150, ("70cm", "DG") => 432150, ("23cm", "DG") => 1296150,
            (_, "CW") => lo + 25,
            _ when lo >= 50000 => lo + Math.Min(100, (b.HighKHz - lo) / 2),
            _ => lo + 100,
        };
    }

    /// <summary>Velocità del CW (PagSu/PagGiù, ±2 WPM): subito sul keyer, anche a metà messaggio se il keyer lo permette.</summary>
    public void ChangeCwSpeed(int delta)
    {
        _s.CwWpm = Math.Clamp(_s.CwWpm + delta, 10, 60);
        try { _cw?.SetSpeed(CwSpeedSteps.Wpm(_s.CwWpm, _cwDelta)); } catch (Exception ex) { Diagnostics.Write("Velocità CW", ex); }
        _w.Toast($"CW {_s.CwWpm} WPM");
        _w.RefreshAll();
        _s.Save();
    }

    /// <summary>Differenza del tratto fra «&lt;» e «&gt;» in trasmissione: cambiando velocità a metà del tratto resta.</summary>
    volatile int _cwDelta;

    public void Rit(int dir)
    {
        SetRit(_ritHz + dir * 100);
    }

    /// <summary>RIT a passi fini dal riquadro di sintonia; 0 = lo azzera.</summary>
    public void RitBy(int hz) => SetRit(hz == 0 ? 0 : _ritHz + hz);

    double _tuneTarget;
    DateTime _tuneAt;

    /// <summary>Sposta la radio di tanti Hz. Con clic ravvicinati si parte dall'ultima frequenza chiesta, non da una lettura vecchia.</summary>
    public void TuneBy(double hz)
    {
        if (QsyBlockedByTx()) return;
        double from = (DateTime.UtcNow - _tuneAt).TotalMilliseconds < 900 ? _tuneTarget : _w.FreqKHz;
        double to = Math.Round(from + hz / 1000.0, 3);
        if (to < 100) return;
        _tuneTarget = to; _tuneAt = DateTime.UtcNow;
        SetFrequency(to);
    }

    /// <summary>
    /// Di quanti Hz spostare la radio perché un segnale che ora sta a <paramref name="offHz"/> dai toni impostati ci cada sopra.
    /// In LSB (e RTTY normale) una nota più alta è una frequenza più bassa: la radio scende; in USB e RTTY-R sale.
    /// </summary>
    public static double RttyTuneHz(string rawMode, double offHz) => rawMode is "USB" or "PKTUSB" or "RTTYR" ? offHz : -offHz;

    /// <summary>«Centra»: la radio si sposta finché il segnale RTTY agganciato cade sul mark e sullo space delle impostazioni.</summary>
    public void CentreRtty()
    {
        if (_rtty is not { } e) { _w.Toast("Centra: il decodificatore RTTY non è attivo"); return; }
        if (_rig == null || _rig.Status != DeviceStatus.Connected) { _w.Toast("Centra: nessuna radio collegata"); return; }
        var st = e.Status;
        if (!st.Acquired || st.SnrDb < 6) { _w.Toast("Centra: nessun segnale RTTY agganciato"); return; }
        double off = (e.MarkHz + e.SpaceHz) / 2 + AfcAudio(e, st) - (_s.RttyMark + _s.RttyShift / 2.0);
        if (Math.Abs(off) < 3) { _w.Toast("Segnale già centrato"); return; }
        if (QsyBlockedByTx()) return;
        TuneBy(Math.Round(RttyTuneHz(_rig.RawMode, off) / 10) * 10);
        try { e.Configure(_s.RttyMark, _s.RttyMark + _s.RttyShift, e.Baud, e.Decoders, e.Flags); } catch (Exception ex) { _w.Toast("RTTY: " + ex.Message); return; }
        _w.Toast($"Segnale centrato: era a {off:+0;-0} Hz dai toni");
    }

    void SetRit(int value)
    {
        _ritHz = Math.Clamp(value, -9900, 9900);
        _w.Digital.Tune.SetRit(_ritHz);
        if (_rig != null && _rig.Status == DeviceStatus.Connected) { var hz = _ritHz; _ = Run(() => _rig.SetRitAsync(hz)); }
        _w.RefreshAll();
    }

    // ================================================================== trasmissione
    /// <summary>Manda il testo; il risultato dice se è partito (serve prima di registrare il QSO).</summary>
    public TxAttempt Transmit(string text, Mode mode)
    {
        text = text.Trim();
        if (text.Length == 0) return TxAttempt.ByHand();
        var tx = new TxAttempt();
        Diagnostics.Trace(LogTopic.Audio, "Trasmissione", $"{mode}: «{text}»");
        switch (mode)
        {
            case Mode.CW:
                if (_cw == null)
                {   // nessun keyer scelto: il CW lo fa l'operatore a mano; scelto ma non aperto: il messaggio non parte
                    _w.Toast("Keyer CW non configurato (Impostazioni › Radio): " + text);
                    return _s.CwKeyer == "none" && !RemoteActive ? TxAttempt.ByHand() : TxAttempt.Failed("il keyer CW non è pronto (Impostazioni › Radio)");
                }
                _ = FollowTx(() => SendCw(text, tx), tx);
                break;
            case Mode.RTTY:
            case Mode.PSK:
            case Mode.DIGI:
                _ = SendRtty(text, tx);
                break;
            default:
                _w.Toast("In fonia i tasti F suonano i messaggi registrati");
                return TxAttempt.ByHand();
        }
        return tx;
    }

    /// <summary>Segue un messaggio fino in fondo: qualunque strada prenda, dice se è partito e se l'ha fermato Esc.</summary>
    async Task FollowTx(Func<Task> send, TxAttempt tx)
    {
        int gen = Volatile.Read(ref _txGen);
        try { await send().ConfigureAwait(false); }
        catch (Exception ex) { Diagnostics.Write("Trasmissione", ex); Ui(() => _w.Toast("Trasmissione: " + ErrorText.Of(ex))); if (gen == Volatile.Read(ref _txGen)) tx.Fail(ErrorText.Of(ex)); }
        finally { if (gen != Volatile.Read(ref _txGen)) tx.Stop(); tx.End(); }
    }

    /// <summary>PTT o CW via CAT con la radio scollegata: il messaggio non può partire. Lo dice; vero se è così.</summary>
    bool NoCat(TxAttempt tx, bool catCw = false)
    {
        if (!catCw && NoPtt)
        {   // suonato senza PTT il messaggio non va in aria, e il QSO entrerebbe nel log
            Ui(() => _w.Toast("Messaggio non partito: il PTT non è pronto (Impostazioni › Radio)"));
            tx.Fail("il PTT non è pronto"); return true;
        }
        if (!catCw && _ptt?.Method != PttMethod.Cat || _rig is { Status: DeviceStatus.Connected }) return false;
        Ui(() => _w.Toast("Messaggio non partito: la radio non è collegata"));
        tx.Fail("la radio non è collegata"); return true;
    }

    bool NoPtt => !RemoteActive && PttController.Missing(_s.PttMethod, _s.RigType != "none", _ptt);

    async Task SendCw(string text, TxAttempt tx)
    {
        if (_cw is RigCwKeyer && NoCat(tx, true) || _cw is SerialLineCwKeyer or AudioCwKeyer && NoCat(tx)) return;
        int gen = Volatile.Read(ref _txGen);
        // eco del testo trasmesso: carattere per carattere mentre esce (keyer che lo dicono), altrimenti tutto alla partenza
        var shown = text.Replace("<", "").Replace(">", "");
        bool live = HookEcho();
        _txEchoLive = false;
        int echoStart = 0; bool sentOk = false;
        Ui(() => { _w.Digital.BeginTx(); echoStart = _cwEchoCount; if (!live) _w.Digital.TxChars(shown); });
        if (!await TxGate(tx).ConfigureAwait(false)) { Ui(() => _w.Digital.EndTx()); return; }
        try
        {
            if (gen != Volatile.Read(ref _txGen)) return;   // ESC mentre si aspettava il permesso
            // nelle macro «<» alza e «>» abbassa la velocità di 2 WPM; a fine messaggio torna quella di prima
            // (o quella scelta nel frattempo con PagSu/PagGiù)
            if (text.IndexOfAny(new[] { '<', '>' }) >= 0)
            {
                try
                {
                    foreach (var (seg, delta) in CwSpeedSteps.Split(text + " "))
                    {
                        _cwDelta = delta;
                        _cw!.SetSpeed(CwSpeedSteps.Wpm(_s.CwWpm, delta));
                        if (!await tx.Follow(_cw.SendAsync(seg)).ConfigureAwait(false)) return;
                    }
                    sentOk = true;
                }
                finally { _cwDelta = 0; _cw?.SetSpeed(_s.CwWpm); }
                return;
            }
            sentOk = await tx.Follow(_cw!.SendAsync(text + " ")).ConfigureAwait(false);
        }
        catch (Exception ex) { Ui(() => _w.Toast("CW: " + ErrorText.Of(ex))); if (gen == Volatile.Read(ref _txGen)) tx.Fail(ErrorText.Of(ex)); }
        finally
        {
            if (!sentOk && gen == Volatile.Read(ref _txGen)) tx.Fail("il keyer CW non ha trasmesso");
            Diagnostics.Trace(LogTopic.Audio, "Trasmissione", sentOk ? "CW finito" : "CW interrotto o non riuscito");
            TxDone();
            Ui(() =>
            {
                // messaggio trasmesso tutto ma l'eco non ha detto tutti i caratteri: si completa la riga col testo mancante
                if (live && sentOk)
                {
                    var want = shown.TrimEnd(); int got = _cwEchoCount - echoStart;
                    if (got < want.Length)
                    {
                        var rest = want[Math.Max(0, got)..].TrimStart();
                        if (rest.Length > 0) { _w.Digital.TxChars(rest); Diagnostics.Write($"Eco CW: {got} caratteri su {want.Length} («{want}»)", null); }
                    }
                }
                _w.Digital.EndTx();
            });
        }
    }

    /// <summary>Messaggio AFSK col suo esito: chi aspetta in coda va in aria (e il suo QSO nel log) solo quando è il suo turno.</summary>
    sealed record AfskMsg(string Text, TxAttempt Tx);
    readonly TxQueue<AfskMsg> _afskQ = new();

    /// <summary>In FSK la coda la tiene il keyer; in AFSK un tasto premuto durante un messaggio aspetta la fine, non lo taglia.</summary>
    async Task SendRtty(string text, TxAttempt tx)
    {
        if (_fsk != null || _s.RttyTx != "afsk") { await FollowTx(() => SendRttyNow(text, tx), tx).ConfigureAwait(false); return; }
        var first = new AfskMsg(text, tx);
        if (!_afskQ.Enter(first)) { QueuedTx(); return; }
        for (AfskMsg? m = first; m != null; _txKind.Value = TxKind.Message, m = _afskQ.Leave())
        {
            var now = m;
            await FollowTx(async () =>
            {
                // testo scritto in diretta ancora aperto: si chiude dopo l'ultimo carattere, poi parte il messaggio
                int gen = Volatile.Read(ref _txGen);
                if (_live) { RttyLiveFinish(); while (_live && gen == Volatile.Read(ref _txGen)) await Task.Delay(20).ConfigureAwait(false); }
                if (gen == Volatile.Read(ref _txGen)) await SendRttyNow(now.Text, now.Tx).ConfigureAwait(false);
            }, now.Tx).ConfigureAwait(false);
        }
    }

    /// <summary>A capo prima e dopo (di serie, come MMTTY e i programmi da contest); {CR} nella macro = a capo dove si vuole.</summary>
    string RttyPayload(string text)
    {
        text = text.Replace("{CR}", "\n", StringComparison.OrdinalIgnoreCase);
        return _s.RttyAutoCrLf ? "\n" + text + " \n" : text + " ";
    }

    async Task SendRttyNow(string text, TxAttempt tx)
    {
        int gen = Volatile.Read(ref _txGen);
        if ((_fsk != null || !_s.TxAudioTci) && NoCat(tx)) return;
        var payload = RttyPayload(text);
        if (!await TxGate(tx).ConfigureAwait(false)) return;
        bool liveRtty = HookEcho() && _fsk != null;
        _txEchoLive = false;
        Ui(() => _w.Digital.BeginTx());   // il testo trasmesso si vede nel riquadro, in rosso, mentre esce
        _rtty?.SetTransmitting(true);
        try
        {
            if (_fsk != null)
            {
                // FSK: ritardo RTTY tra PTT e primo carattere (la radio trasmette il mark a riposo), poi si torna a quello del CW
                var ptt = _ptt;
                if (ptt != null) ptt.LeadMs = RttyLead;
                if (gen != Volatile.Read(ref _txGen)) return;   // ESC mentre si aspettava il permesso
                try { if (!await tx.Follow(_fsk.SendAsync(payload)).ConfigureAwait(false) && gen == Volatile.Read(ref _txGen)) tx.Fail("il keyer FSK non ha trasmesso"); }
                finally { if (ptt != null) ptt.LeadMs = PttTimes.Lead; }
                return;
            }
            if (_s.RttyTx != "afsk")
            {
                // FSK scelto ma non attivo: l'audio AFSK con la radio in RTTY darebbe solo il mark, quindi non si trasmette
                Ui(() => _w.Toast("RTTY in FSK non attivo (linea o porta non disponibile): controlla Impostazioni › Radio, oppure scegli AFSK"));
                tx.Fail("RTTY in FSK non attivo"); return;
            }
            const int rate = 48000;
            float[] Afsk(string p)
            {
                var samples = RttyEngine.TxAfsk(p, rate, _s.RttyMark, _s.RttyMark + _s.RttyShift);
                // AFSK: prima dei caratteri la nota del mark per il ritardo RTTY, così chi riceve si aggancia e non perde le prime lettere
                int lead = Math.Clamp(_s.RttyLeadMs, 0, 2000) * rate / 1000;
                if (lead > 0)
                {
                    var idle = Tone(_s.RttyMark, lead / (double)rate, rate);
                    var all = new float[idle.Length + samples.Length];
                    idle.CopyTo(all, 0); samples.CopyTo(all, idle.Length);
                    samples = all;
                }
                return samples;
            }
            float[] head;
            try { head = Afsk(payload); }
            catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
            { Ui(() => _w.Toast("Libreria RTTY (yartty) non trovata")); tx.Fail("libreria RTTY non trovata"); return; }
            // AFSK: l'eco segue i tempi della trasmissione (ritardi del PTT, nota del mark, 7,5 bit per carattere)
            var echo = EchoByTimeAsync(payload, PttTimes.Lead + Math.Clamp(_s.RttyLeadMs, 0, 2000) + 100, 7.5 / 45.45, gen);
            async Task EchoAfter(Task before, string p) { await before.ConfigureAwait(false); await EchoByTimeAsync(p, Math.Clamp(_s.RttyLeadMs, 0, 2000) + 50, 7.5 / 45.45, gen).ConfigureAwait(false); }
            await PlayWithPtt(head, rate, gen, () =>
            {
                // tasti premuti intanto: uno dopo l'altro col PTT chiuso, come in fonia
                if (gen != Volatile.Read(ref _txGen) || _afskQ.Next() is not { } m) return null;
                tx.End(); tx = m.Tx;   // finito quello di prima: da qui si parla di questo
                var p = RttyPayload(m.Text); var a = Afsk(p);
                echo = EchoAfter(echo, p);
                return (a, rate);
            }, started: () => tx.OnAir()).ConfigureAwait(false);
            await echo.ConfigureAwait(false);
        }
        catch (Exception ex) { Ui(() => _w.Toast("RTTY: " + ErrorText.Of(ex))); if (gen == Volatile.Read(ref _txGen)) tx.Fail(ErrorText.Of(ex)); }
        finally
        {
            if (gen != Volatile.Read(ref _txGen)) tx.Stop();
            tx.End();   // l'ultimo della coda: il primo lo chiude già chi ha chiamato
            Diagnostics.Trace(LogTopic.Audio, "Trasmissione", "RTTY finito"); _rtty?.SetTransmitting(false); TxDone(); Ui(() => _w.Digital.EndTx());
        }
    }

    /// <summary>Numero di trasmissione: ESC lo incrementa, così un messaggio ancora in preparazione non parte.</summary>
    int _txGen;

    /// <summary>
    /// Trasmette l'audio col PTT chiuso. <paramref name="next"/> dà il messaggio seguente in coda (fonia, come WavPTT):
    /// 50 ms di pausa e il PTT resta chiuso. Un messaggio alla volta (la scheda audio è una sola): chi arriva mentre un altro è
    /// in aria aspetta che finisca; ESC, o <paramref name="stop"/>, lo toglie anche dall'attesa. <paramref name="started"/>: l'audio di ogni messaggio sta uscendo davvero.
    /// </summary>
    async Task PlayWithPtt(float[] samples, int rate, int gen = -1, Func<(float[] s, int rate)?>? next = null, CancellationToken stop = default, Action? started = null)
    {
        var cts = CancellationTokenSource.CreateLinkedTokenSource(stop);
        bool Stopped() => cts.IsCancellationRequested || (gen >= 0 && gen != Volatile.Read(ref _txGen));
        try { await _audioTurn.WaitAsync(stop).ConfigureAwait(false); } catch (OperationCanceledException) { return; }
        try
        {
            _txCts = cts;
            if (!Stopped()) await PlayTurn(samples, rate, next, cts, Stopped, started).ConfigureAwait(false);   // ESC premuto mentre si preparava o aspettava
        }
        finally { _audioTurn.Release(); }
    }

    readonly SemaphoreSlim _audioTurn = new(1, 1);

    async Task PlayTurn(float[] samples, int rate, Func<(float[] s, int rate)?>? next, CancellationTokenSource cts, Func<bool> Stopped, Action? started)
    {
        // col TCI il PTT lo chiude la radio: il tempo per il preamplificatore sul palo è silenzio davanti al messaggio
        if (_s.TxAudioTci && PttFloor > 0) samples = VoiceChain.PrependSilence(samples, rate, PttFloor);
        if (_s.TxAudioTci) { await PlayTci(samples, rate, next, cts, Stopped, started).ConfigureAwait(false); return; }
        if (NoPtt) throw new IOException("il PTT non è pronto (Impostazioni › Radio)");   // testo in diretta, TUNE
        try
        {
            if (_ptt != null) await _ptt.OnAsync().ConfigureAwait(false);
            while (!Stopped())
            {
                await PlayAudio(samples, rate, cts, started).ConfigureAwait(false);
                if (Stopped() || next?.Invoke() is not { } n) break;
                _txLimit.Touch(DateTime.UtcNow);
                await Task.Delay(50, CancellationToken.None).ConfigureAwait(false);
                (samples, rate) = n;
            }
        }
        finally
        {
            if (_ptt != null) { try { await _ptt.OffAsync().ConfigureAwait(false); } catch { try { _ptt.ForceOff(); } catch { } } }
        }
    }

    async Task PlayAudio(float[] samples, int rate, CancellationTokenSource cts, Action? started = null)
    {
        if (_lanAudio is { CanTransmit: true } la)
        {
            // radio in rete: l'audio (AFSK, messaggi vocali, TUNE) va alla radio via LAN
            la.Send(samples, samples.Length, rate); started?.Invoke();
            var stop = DateTime.UtcNow.AddSeconds(samples.Length / (double)rate + 0.3);
            while (!cts.IsCancellationRequested && DateTime.UtcNow < stop) await Task.Delay(30, CancellationToken.None).ConfigureAwait(false);
            while (!cts.IsCancellationRequested && LanTxQueued(la) > 0) await Task.Delay(20, CancellationToken.None).ConfigureAwait(false);
            if (cts.IsCancellationRequested) LanClearTx(la);
            return;
        }
        StopReplay();   // l'uscita del programma è una sola: fermato dopo, taglierebbe il messaggio
        RttyEngine.Play(samples, rate, _s.AudioOutDevice); started?.Invoke();
        var end = DateTime.UtcNow.AddSeconds(samples.Length / (double)rate + 2);
        await Task.Delay(100, CancellationToken.None).ConfigureAwait(false);
        while (RttyEngine.IsPlaying && !cts.IsCancellationRequested && DateTime.UtcNow < end)
            await Task.Delay(30, CancellationToken.None).ConfigureAwait(false);
        if (cts.IsCancellationRequested) { try { RttyEngine.StopPlaying(); } catch { } }
    }

    // ------------------------------------------------------------------ TCI (SunSDR / ExpertSDR), come WavPTT
    YaContest.Radio.Audio.TciAudio? _tci;

    async Task<YaContest.Radio.Audio.TciAudio> Tci()
    {
        if (_tci is { IsOpen: true } t && t.Address == _s.TciAddress.Trim()) return t;
        Safe(() => _tci?.Dispose()); _tci = null;
        return _tci = await YaContest.Radio.Audio.TciAudio.ConnectAsync(_s.TciAddress).ConfigureAwait(false);
    }

    async Task PlayTci(float[] samples, int rate, Func<(float[] s, int rate)?>? next, CancellationTokenSource cts, Func<bool> stopped, Action? started = null)
    {
        if (TciOff.Started() is { } old) await Task.WhenAny(old, Task.Delay(3000)).ConfigureAwait(false);   // un rilascio in ritardo non deve tagliare questo messaggio
        var t = await Tci().ConfigureAwait(false);
        try
        {
            await t.PttAsync(true).ConfigureAwait(false);
            while (!stopped())
            {
                started?.Invoke();
                try { await t.PlayAsync(samples, rate, cts.Token).ConfigureAwait(false); }
                catch (OperationCanceledException) { break; }
                if (stopped() || next?.Invoke() is not { } n) break;
                _txLimit.Touch(DateTime.UtcNow);
                await Task.Delay(50, CancellationToken.None).ConfigureAwait(false);
                (samples, rate) = n;
            }
        }
        finally
        {
            TciOff.Request();   // se non riesce ritenta da solo, ricollegandosi
            if (!await TciOff.WaitAsync().ConfigureAwait(false)) { if (_tci == t) _tci = null; Safe(() => t.Dispose()); }
        }
    }

    // ================================================================== accordatura (TUNE)
    CancellationTokenSource? _tuneCts;
    public bool Tuning => _tuneCts != null;
    /// <summary>Fine prevista dell'accordatura (per il conto alla rovescia sul pulsante).</summary>
    public DateTime TuneEndUtc { get; private set; }

    /// <summary>Sinusoide con fronti morbidi (5 ms), ampiezza 0,7.</summary>
    public static float[] Tone(double hz, double seconds, int rate)
    {
        int n = (int)(seconds * rate), ramp = rate * 5 / 1000;
        var x = new float[n];
        double w = 2 * Math.PI * hz / rate;
        for (int i = 0; i < n; i++) x[i] = (float)(0.7 * Math.Min(1.0, Math.Min(i, n - i) / (double)ramp) * Math.Sin(w * i));
        return x;
    }

    /// <summary>
    /// TUNE: portante per i secondi impostati. CW/SSB: radio in CW e tasto giù (keyer audio: nota continua in SSB;
    /// solo CAT: RTTY con PTT, portante fissa sul mark). RTTY: solo la nota del mark (AFSK) o FSK fermo sul mark.
    /// Ripremendo si ferma; a fine accordatura la radio torna nel modo di prima.
    /// </summary>
    public void ToggleTune()
    {
        if (_tuneCts != null) { _tuneCts.Cancel(); return; }
        if (!CanTune) { _w.Toast(_itc!.Telemetry.TxDenied.Length > 0 ? "TUNE: " + _itc.Telemetry.TxDenied : "TUNE: la radio remota ora non può trasmettere"); return; }
        var cts = _tuneCts = new CancellationTokenSource();
        var dur = TimeSpan.FromSeconds(RemoteTuner != null ? RemoteTuneMaxSec : Math.Clamp(_s.TuneSeconds, 1, 60));
        TuneEndUtc = DateTime.UtcNow + dur;
        var mode = _w.CurrentMode;
        _w.RefreshAll();
        _ = Task.Run(async () =>
        {
            _txKind.Value = TxKind.Tune;
            Mode? restore = null;
            bool gate = false;
            try
            {
                if (!(gate = await TxGate().ConfigureAwait(false))) return;
                if (await RemoteTuneAsync(cts.Token).ConfigureAwait(false)) return;   // accordatore della radio remota
                var rig = _rig;
                bool rigOk = rig != null && rig.Status == DeviceStatus.Connected;
                if (mode is Mode.RTTY or Mode.PSK or Mode.DIGI)
                {
                    if (_fsk != null && _ptt != null)
                    {
                        await _ptt.OnAsync().ConfigureAwait(false);   // FSK a riposo = mark
                        try { await Task.Delay(dur, cts.Token).ConfigureAwait(false); } catch (OperationCanceledException) { }
                        finally { try { await _ptt.OffAsync().ConfigureAwait(false); } catch { _ptt.ForceOff(); } }
                    }
                    else
                    {
                        const int rate = 48000;
                        int gen = Volatile.Read(ref _txGen);
                        await PlayWithPtt(Tone(_s.RttyMark, dur.TotalSeconds, rate), rate, gen, null, cts.Token).ConfigureAwait(false);
                    }
                    return;
                }
                if (_cw is AudioCwKeyer ak) { await ak.TuneAsync(dur, cts.Token).ConfigureAwait(false); return; }
                if (rigOk && mode is not Mode.CW) { restore = mode; await rig!.SetModeAsync(Mode.CW).ConfigureAwait(false); await Task.Delay(150).ConfigureAwait(false); }
                bool done = _cw != null && await _cw.TuneAsync(dur, cts.Token).ConfigureAwait(false);
                if (!done && rigOk)
                {
                    // nessun tasto da tenere giù (CW via CAT): portante fissa in RTTY, sul mark
                    restore ??= mode;
                    await rig!.SetModeAsync(Mode.RTTY).ConfigureAwait(false);
                    await Task.Delay(150).ConfigureAwait(false);
                    if (_catPtt is not { } cp) return;
                    await cp.OnAsync().ConfigureAwait(false);
                    try { await Task.Delay(dur, cts.Token).ConfigureAwait(false); } catch (OperationCanceledException) { }
                    finally { await cp.OffAsync().ConfigureAwait(false); }
                }
                else if (!done) Ui(() => _w.Toast("TUNE: serve un keyer CW (DTR/RTS, WinKeyer, audio) o la radio collegata via CAT"));
            }
            catch (Exception ex) { Ui(() => _w.Toast("TUNE: " + ErrorText.Of(ex))); }
            finally
            {
                if (restore != null && _rig is { } r) { try { await r.SetModeAsync(restore.Value).ConfigureAwait(false); } catch { } }
                if (gate) TxDone();   // permesso negato: non si toglie quello di una macro in aria
                _tuneCts = null;
                Ui(() => _w.RefreshAll());
            }
        });
    }

    static int LanTxQueued(YaContest.Radio.Ports.ILanAudio a) => a switch
    {
        YaContest.Radio.Kenwood.KenwoodLanAudio k => k.TxQueued, YaContest.Radio.Icom.IcomLanAudio i => i.TxQueued, YaContest.Radio.IpTrx.IpTrxAudio r => r.TxQueued, _ => 0,
    };
    static void LanClearTx(YaContest.Radio.Ports.ILanAudio? a)
    {
        if (a is YaContest.Radio.Kenwood.KenwoodLanAudio k) k.ClearTx(); else if (a is YaContest.Radio.Icom.IcomLanAudio i) i.ClearTx();
        else if (a is YaContest.Radio.IpTrx.IpTrxAudio r) r.ClearTx();
    }

    public void AbortTx()
    {
        Diagnostics.Trace(LogTopic.Audio, "Trasmissione", "interruzione (ESC o arresto)");
        _tuneCts?.Cancel();
        LanClearTx(_lanAudio);
        Interlocked.Increment(ref _txGen);
        _kbd.Cancel();   // tastiera CW che si sta aprendo
        StopVoiceQueue();
        foreach (var m in _afskQ.Clear()) { m.Tx.Stop(); m.Tx.End(); }
        _txCts?.Cancel();
        Safe(() => _cw?.Abort());
        Safe(() => _fsk?.Abort());
        try { if (RttyEngine.IsPlaying) RttyEngine.StopPlaying(); } catch { }
        // il PTT via CAT può aspettare la radio fino a 3 s: fuori dal thread dell'interfaccia
        var ptt = _ptt;
        if (ptt != null) _ = Task.Run(() => Safe(() => ptt.ForceOff()));
        RetryRelease();
        Safe(() => _rtty?.SetTransmitting(false));
    }

    // ================================================================== messaggi vocali (SSB)
    public static string VoiceDir => Path.Combine(Settings.ConfigDir, "voce");

    public TxAttempt PlayVoice(int k, string call) => PlayVoice(new[] { k }, call);

    static string LetterFile(char c) => Path.Combine(VoiceDir, (c == '/' ? "stroke" : c.ToString().ToLowerInvariant()) + ".wav");
    /// <summary>Ci sono i file registrati di tutte le lettere e le cifre del testo (intestazioni e righe QTC in fonia).</summary>
    public bool CanSpell(string text) => text.Where(c => c != ' ').Distinct().All(c => File.Exists(LetterFile(c)));
    public void SpeakText(string text) => PlayVoice(new[] { 0 }, text);

    /// <summary>Messaggio vocale col suo esito; <paramref name="Gen"/> = _txGen alla pressione: Esc ferma solo quelli premuti prima.</summary>
    sealed record VoiceMsg(int[] Keys, string Call, TxAttempt Tx, int Gen);
    readonly TxQueue<VoiceMsg> _voiceQ = new();

    void StopVoiceQueue() { foreach (var m in _voiceQ.Clear()) { m.Tx.Stop(); m.Tx.End(); } }

    /// <summary>Il tasto ha un messaggio vocale: un file scelto (anche se poi non si apre) o il nominativo composto dalle lettere registrate.</summary>
    public bool HasVoice(int k, string call) => _s.VoiceFor(k) is { } v && (v.WavPath.Length > 0 || v.Composed && call.Any(c => File.Exists(LetterFile(c))));

    /// <summary>
    /// Uno o più messaggi vocali uno dopo l'altro (ESM in fonia: suo call F5 + scambio F2). Come in WavPTT,
    /// un tasto premuto durante la trasmissione va in coda: 50 ms di pausa e il PTT resta chiuso.
    /// </summary>
    public TxAttempt PlayVoice(int[] keys, string call)
    {
        var tx = new TxAttempt();
        PlayVoice(keys, call, tx);
        return tx;
    }

    void PlayVoice(int[] keys, string call, TxAttempt tx)
    {
        var first = new VoiceMsg(keys, call, tx, Volatile.Read(ref _txGen));
        if (!_voiceQ.Enter(first))
        {
            QueuedTx();
            int n = _voiceQ.Count;
            Ui(() => _w.Toast($"{MacroSeries.KeyNames(keys)} in coda ({n})"));
            return;
        }
        _ = Task.Run(async () =>
        {
            // chi è arrivato proprio alla fine, o dopo Esc mentre il messaggio di prima si chiudeva, parte da qui
            for (VoiceMsg? m = first; m != null; _txKind.Value = TxKind.Message, m = _voiceQ.Leave()) await PlayVoiceNow(m).ConfigureAwait(false);
        });
    }

    async Task PlayVoiceNow(VoiceMsg m)
    {
        static string NoFile(int[] k) => $"nessun file WAV per {MacroSeries.KeyNames(k)}";
        int gen = m.Gen; var tx = m.Tx;
        try
        {
            if (gen != Volatile.Read(ref _txGen) || !_s.TxAudioTci && NoCat(tx)) return;
            if (LoadVoice(m.Keys, m.Call) is not { } first) { tx.Fail(NoFile(m.Keys)); return; }
            if (!await TxGate(tx).ConfigureAwait(false)) return;
            try
            {
                // ritardo PTT → voce: la parte che il PTT non ha già atteso
                int lead = Math.Clamp(_s.VoiceLeadMs, 0, 300) - (_s.TxAudioTci || _ptt == null ? 0 : PttTimes.Lead);
                await PlayWithPtt(VoiceChain.PrependSilence(first.s, first.rate, lead), first.rate, gen, () =>
                {
                    while (gen == Volatile.Read(ref _txGen) && _voiceQ.Next() is { } q)
                    {
                        tx.End(); tx = q.Tx;   // finito quello di prima: da qui si parla di questo
                        if (LoadVoice(q.Keys, q.Call) is { } v) return v;
                        tx.Fail(NoFile(q.Keys));
                    }
                    return null;
                }, started: () => tx.OnAir()).ConfigureAwait(false);
            }
            finally { TxDone(); }
        }
        catch (Exception ex) { Ui(() => _w.Toast("Messaggio vocale: " + ErrorText.Of(ex))); if (gen == Volatile.Read(ref _txGen)) tx.Fail(ErrorText.Of(ex)); }
        finally
        {
            if (gen != Volatile.Read(ref _txGen)) tx.Stop();
            tx.End();
        }
    }

    /// <summary>Messaggio pronto da trasmettere: file WAV (e voce composta), lavorato come in WavPTT.</summary>
    (float[] s, int rate)? LoadVoice(int[] keys, string call)
    {
        var parts = new List<(float[] s, int rate)>();
        foreach (var k in keys)
        {
            if (k == 0)
            {   // testo detto lettera per lettera; allo spazio una pausa
                foreach (var c in call)
                    if (c == ' ') { if (parts.Count > 0) parts.Add((new float[parts[^1].rate / 4], parts[^1].rate)); }
                    else if (File.Exists(LetterFile(c))) parts.Add(Wav.Read(LetterFile(c)));
                continue;
            }
            if (_s.VoiceFor(k) is not { } v) continue;
            var f0 = Settings.WavFile(v.WavPath);
            if (f0.Length > 0 && File.Exists(f0)) parts.Add(Wav.Read(f0));
            if (v.Composed && call.Length > 0)
                foreach (var c in call)
                {
                    var f = Path.Combine(VoiceDir, (c == '/' ? "stroke" : c.ToString().ToLowerInvariant()) + ".wav");
                    if (File.Exists(f)) parts.Add(Wav.Read(f));
                }
        }
        if (parts.Count == 0) { Ui(() => _w.Toast(MacroSeries.KeyNames(keys) + ": nessun file WAV (tasto destro sul pulsante per le impostazioni)")); return null; }
        var (all, rate) = Wav.Concat(parts);
        return (VoiceChain.Process(all, rate, _s.VoiceVolume, _s.VoiceFilter, _s.VoiceCompDb), rate);
    }

    /// <summary>Ascolto di prova (senza PTT) sulla scheda audio predefinita, con la lavorazione scelta.</summary>
    public static void PreviewVoice(string wavPath, int volume, int filter, int compDb)
    {
        var (s, rate) = Wav.Read(Settings.WavFile(wavPath));
        try { if (RttyEngine.IsPlaying) RttyEngine.StopPlaying(); } catch { }
        RttyEngine.Play(VoiceChain.Process(s, rate, volume, filter, compDb), rate, -1);
    }

    public static void StopPreview() { try { RttyEngine.StopPlaying(); } catch { } }

    // ================================================================== RTTY e CW in ricezione
    /// <summary>Accende il decodificatore del modo corrente (RTTY o CW) e spegne l'altro: usano lo stesso ingresso audio.</summary>
    void UpdateRx(Mode m)
    {
        // prima si spegne, poi si accende: la scheda audio passa da uno all'altro
        if (m is not Mode.CW) UpdateCwRx(m);
        UpdateRttyRx(m);
        if (m is Mode.CW) UpdateCwRx(m);
        _w.Digital.SetCwMode(m is Mode.CW, m is Mode.RTTY);
        DenoiseMode(m);   // riduzione del rumore: solo in fonia   // CW: cascata orizzontale; RTTY: verticale (stile MMTTY/IonoTTY)
    }

    void UpdateCwRx(Mode m)
    {
        var want = m is Mode.CW && _s.CwDecoder && _w.Session != null;
        if (want && _cwRx == null) StartCwRx();
        else if (!want && _cwRx != null) StopCwRx();
    }

    /// <summary>
    /// Pitch del CW dalla radio (Hamlib, livello CWPITCH), appena la radio è collegata e a ogni passaggio in CW:
    /// decodificatore, cascata e clic sul segnale usano così la stessa nota della radio invece del valore fisso.
    /// </summary>
    async Task ReadRigPitchAsync()
    {
        var rig = _rig;
        if (rig == null || rig.Status != DeviceStatus.Connected) return;
        int? p;
        try { p = await rig.GetCwPitchAsync().ConfigureAwait(false); } catch { return; }
        if (p is not int hz || hz < 200 || hz > 1500) return;   // la radio non lo dà (o valore strano): resta quello delle impostazioni
        Ui(() =>
        {
            if (hz == _s.CwPitchHz) return;
            _s.CwPitchHz = hz; _s.Save();
            _w.Toast($"Pitch CW letto dalla radio: {hz} Hz");
            if (_cwRx != null) { StopCwRx(); UpdateRx(_w.CurrentMode); }   // il decodificatore riparte sulla nota nuova
        });
    }

    void StartCwRx()
    {
        try
        {
            if (_lanAudio != null)
            {
                // audio dalla radio in rete: niente scheda audio, i campioni arrivano da LanAudioIn
                var d = _cwRx = new CwAudioDecoder(_s.CwPitchHz);
                Action<float[], int, int> feed = (x, n, rate) => { if (_cwRx == d) d.FeedRadio(x, n, rate); };
                LanAudioIn += feed;
                _cwLanFeed = feed;
            }
            else if (Environment.GetEnvironmentVariable("YA_CW_WAV") is { Length: > 0 } wavPath && File.Exists(wavPath))
            {
                // prova senza radio: il file WAV fa da audio della radio, in tempo reale e a ripetizione
                var d = _cwRx = new CwAudioDecoder(_s.CwPitchHz);
                var (pcm, rate) = Wav.Read(wavPath);
                int pos = 0, step = rate / 20;
                var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
                t.Tick += (_, _) =>
                {
                    if (_cwRx != d) { t.Stop(); return; }
                    var chunk = new float[step];
                    for (int i = 0; i < step; i++) { chunk[i] = pcm[pos]; pos = (pos + 1) % pcm.Length; }
                    d.Feed(chunk, step, rate);
                };
                t.Start();
            }
            else _cwRx = CwAudioDecoder.Open(_s.AudioInDevice, 0, _s.CwPitchHz);
            try { _cwRx.UseDeep = _s.CwDeep && CwAudioDecoder.DeepAvailable; } catch (Exception ex) { Diagnostics.Write("DeepCW", ex); }
            // cascata: le righe dello spettro arrivano dal Poll (thread dell'interfaccia)
            var wf = _w.Digital.Waterfall;
            wf.PitchHz = _s.CwPitchHz;
            wf.Seconds = Math.Clamp(_s.CwWaterfallSeconds, 3, 20);
            // il decodificatore cerca il segnale in tutto il filtro della radio; la cascata mostra quella banda
            double half = (_cwFilterUsed = CwFilterNow) / 2.0;
            _cwRx.SearchHz = half;
            _cwRx.AutoTrack = true;
            wf.SetRange(_s.CwPitchHz - half * 1.3 - 50, _s.CwPitchHz + half * 1.3 + 50);
            StartSdr(_cwRx);
            StartAudioSkimmer(_cwRx);   // tutti i CW della banda passante, non solo quello al pitch
            var rx = _cwRx;
            rx.Receiver.SpectrumRow += (row, sec) => { wf.Add(row, sec); wf.DecodeHz = rx.DecodeHz; };
            _cwTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            _cwTimer.Tick += (_, _) => { PollCw(); wf.Refresh(); };
            _cwTimer.Start();
            Diagnostics.Trace(LogTopic.Audio, "Ricezione CW", $"accesa: ingresso «{(_lanAudio != null ? "audio della radio in rete" : _s.AudioInDevice)}», {_cwRx.CaptureRate} Hz, DeepCW {(_cwRx.UseDeep ? "sì" : "no")}, pitch {_s.CwPitchHz} Hz, {RttyEngine.AudioBackend}");
            _w.Digital.SetStatus($"CW{(_cwRx.UseDeep ? " · DeepCW" : "")} · pitch {_s.CwPitchHz} Hz · {RttyEngine.AudioBackend}");
        }
        catch (Exception ex)
        {
            Diagnostics.Write("CW", ex);
            Safe(() => _cwRx?.Dispose()); _cwRx = null;
            // l'ingresso audio può essere ancora occupato dal decodificatore RTTY appena chiuso: si riprova
            if (_cwRetries < 5)
            {
                _cwRetries++;
                _w.Digital.SetStatus($"Decodificatore CW: {ex.Message} — nuovo tentativo {_cwRetries}/5…");
                DispatcherTimer.RunOnce(() => { if (_cwRx == null && _w.CurrentMode is Mode.CW) UpdateCwRx(Mode.CW); }, TimeSpan.FromSeconds(2));
            }
            else _w.Digital.SetStatus("Decodificatore CW non disponibile: " + ex.Message + " (controlla l'ingresso audio in Impostazioni › Radio)");
            return;
        }
        _cwRetries = 0;
    }

    int _cwRetries;

    Action<float[], int, int>? _cwLanFeed, _rttyLanFeed;

    void StopCwRx()
    {
        StopAudioSkimmer();
        _cwPick?.Reset(); _w.Digital.ClearMarkedCalls(); _w.ClearDecodedCall();
        StopSdr();
        if (_cwLanFeed != null) { LanAudioIn -= _cwLanFeed; _cwLanFeed = null; }
        _cwTimer?.Stop(); _cwTimer = null;
        if (_cwRx != null) { Diagnostics.Trace(LogTopic.Audio, "Ricezione CW", "spenta"); Safe(() => _cwRx.Dispose()); _cwRx = null; }
    }

    void PollCw()
    {
        if (_cwRx == null) return;
        string s;
        try { s = _cwRx.Poll(); }
        catch (Exception ex) { _w.Digital.SetStatus("CW: " + ex.Message); return; }
        CheckCwQsy();
        // mentre si trasmette il decodificatore sente il proprio segnale: il suo testo non va mescolato all'eco
        if (s.Length > 0 && _cw?.IsSending != true)
        {
            _w.Digital.Append(s);
            try { OnCwDecodedText(s); } catch (Exception ex) { Diagnostics.Write("Nominativi dal CW", ex); }
        }
    }

    string CwStatus()
    {
        var d = _cwRx!;
        var wpm = d.SpeedLocked ? $"{d.Wpm:0} WPM" : $"~{d.Wpm:0} WPM";
        return $"CW {wpm} · {d.DecodeHz:0} Hz (pitch {d.PitchHz:0}) · SNR {d.SnrDb:0} dB" + (d.UseDeep ? " · DeepCW" : "");
    }

    void UpdateRttyRx(Mode m)
    {
        var want = m is Mode.RTTY && _w.Session != null;
        if (want && _rtty == null) StartRttyRx();
        else if (!want && _rtty != null) StopRttyRx();
    }

    /// <summary>Opzioni del motore RTTY: AFC e ATC a scelta (come MMTTY), unshift on space, DeepRTTY leggero se serve.</summary>
    RttyFlags RttyFlagsNow() => RttyFlags.UnshiftOnSpace | RttyFlags.RcFilter   // A con il filtro raised cosine (come 2Tone)
        | (_s.RttyAfc ? RttyFlags.Afc : RttyFlags.None)
        | (_s.RttyAtc ? RttyFlags.None : RttyFlags.NoAtc)
        | (DeepLowCpu() ? RttyFlags.DeepLowCpu : RttyFlags.None);

    /// <summary>
    /// Scostamento audio inseguito dall'AFC. Il motore dà CentreHz positivo verso il mark: con mark sotto lo space
    /// (2125/2295) un segnale più alto in frequenza ha CentreHz negativo (come IonoTTY).
    /// </summary>
    static double AfcAudio(RttyEngine e, RttyStatus st) => double.IsFinite(st.CentreHz) ? st.CentreHz * (e.MarkHz > e.SpaceHz ? 1 : -1) : 0;

    void StartRttyRx()
    {
        try
        {
            _rtty = new RttyEngine(12000, _s.RttyMark, _s.RttyMark + _s.RttyShift, 45.45, RttyDecoders.All,
                                   RttyFlagsNow());
            try
            {
                // elenco nominativi per la correzione del decoder C (MASTER.SCP, se c'è): nessun costo, qualche nominativo in più a −9/−12 dB
                var scpFile = new[] { DataDir, Path.Combine(AppContext.BaseDirectory, "data") }.Select(d => Path.Combine(d, "MASTER.SCP")).FirstOrDefault(File.Exists);
                _rtty.SetCallsignList(scpFile);
            }
            catch { try { _rtty.SetCallsignList(null); } catch { } }
            _rtty.CharReceived += OnRttyChar;
            if (FeedRttyFromIf(_rtty)) { }
            else if (_lanAudio != null)
            {
                var eng = _rtty;
                Action<float[], int, int> feed = (x, n, rate) =>
                {
                    if (_rtty != eng) return;
                    var y = rate == eng.SampleRate ? x : YaContest.Radio.Ports.LanAudioDsp.Resample(x, n, rate, eng.SampleRate);
                    eng.Process(y, rate == eng.SampleRate ? n : y.Length);
                };
                LanAudioIn += feed;
                _rttyLanFeed = feed;
            }
            else if (Environment.GetEnvironmentVariable("YA_RTTY_WAV") is { Length: > 0 } wavPath && File.Exists(wavPath))
            {
                // prova senza radio: il file WAV fa da audio della radio, in tempo reale e a ripetizione
                var eng = _rtty;
                var (pcm, rate) = Wav.Read(wavPath);
                if (rate != eng.SampleRate) pcm = VoiceChain.Resample(pcm, rate, eng.SampleRate);
                int pos = 0, step = eng.SampleRate / 20;
                var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
                t.Tick += (_, _) =>
                {
                    if (_rtty != eng) { t.Stop(); return; }
                    var chunk = new float[step];
                    for (int i = 0; i < step; i++) { chunk[i] = pcm[pos]; pos = (pos + 1) % pcm.Length; }
                    eng.Process(chunk, step);
                };
                t.Start();
            }
            else _rtty.StartCapture(_s.AudioInDevice);
            _rttyError = "";
            // spettro e cascata VERTICALE (stile MMTTY/IonoTTY): clic a metà tra le due tracce = sintonia
            var vw = _w.Digital.RttyWaterfall;
            var eng0 = _rtty;
            vw.BinHz = eng0.SampleRate / 2048.0;
            // scheda audio o audio LAN della radio: già filtrato, al più 600 Hz attorno alla coppia; lo spettro largo
            // servirà con un SDR (ricezione via TCI, non ancora presente: oggi la sorgente è sempre «audio»)
            const bool wideSource = false;
            vw.SetSource(wideSource, wideSource ? _s.RttyWfSpanSdr : _s.RttyWfSpanAudio);
            var bins = new float[1024];
            // croce di sintonia: stesso audio del decodificatore, 20 volte al secondo
            _w.Digital.SyncRttyTones();
            var cross = new CrossScope(eng0.SampleRate, eng0.MarkHz, eng0.SpaceHz);
            var raw = new float[4096];
            _w.Digital.Scope.Source = cross;
            var scopeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
            scopeTimer.Tick += (_, _) =>
            {
                if (_rtty != eng0) { scopeTimer.Stop(); if (_w.Digital.Scope.Source == cross) _w.Digital.Scope.Source = null; return; }
                try
                {
                    cross.Tune(eng0.MarkHz, eng0.SpaceHz);
                    int n; while ((n = eng0.ReadRaw(raw)) > 0) cross.Feed(raw.AsSpan(0, n));
                }
                catch { scopeTimer.Stop(); return; }
                if (YaContest.Panadapter.DrawCache.IsShown(_w.Digital.Scope)) _w.Digital.Scope.InvalidateVisual();
            };
            scopeTimer.Start();
            _rttyRetune = hz =>
            {
                if (_rtty != eng0) return;
                double shift = _s.RttyShift, mark = hz - shift / 2;
                try { eng0.Configure(mark, mark + shift, eng0.Baud, eng0.Decoders, eng0.Flags); _w.Toast($"RTTY sintonizzato: mark {mark:0} Hz, space {mark + shift:0} Hz"); } catch (Exception ex) { _w.Toast("RTTY: " + ex.Message); }
            };
            _rttyTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            _rttyTimer.Tick += (_, _) =>
            {
                if (_rtty == eng0)
                {
                    try
                    {
                        while (eng0.TryGetSpectrum(bins)) vw.AddRow(bins);
                        var st = eng0.Status;
                        vw.MarkHz = eng0.MarkHz; vw.SpaceHz = eng0.SpaceHz; vw.Baud = eng0.Baud;
                        vw.AfcAudioHz = st.Acquired && st.SnrDb >= 6 ? AfcAudio(eng0, st) : double.NaN;
                        vw.SnrDb = st.SnrDb; vw.Reversed = st.Reversed; vw.MutedTone = (int)eng0.MutedTone;
                    }
                    catch { }
                }
                PollRtty();
            };
            _rttyTimer.Start();
            Diagnostics.Trace(LogTopic.Audio, "Ricezione RTTY", $"accesa: ingresso «{(_lanAudio != null ? "audio della radio in rete" : _s.AudioInDevice)}», {_rtty.SampleRate} Hz, mark {_s.RttyMark}, {RttyEngine.AudioBackend}");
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

    Action<double>? _rttyRetune;

    void StopRttyRx()
    {
        _rttyRetune = null;
        _rttyTimer?.Stop(); _rttyTimer = null;
        if (_rttyLanFeed != null) { LanAudioIn -= _rttyLanFeed; _rttyLanFeed = null; }
        if (_rtty != null) { Diagnostics.Trace(LogTopic.Audio, "Ricezione RTTY", "spenta"); Safe(() => _rtty.StopCapture()); Safe(() => _rtty.Dispose()); _rtty = null; }
    }

    // Repeat Match (2Tone): parole ripetute combinate; A/B bit per bit con gli LLR, C carattere per carattere
    readonly RepeatMatch _repeat = new();
    readonly Queue<string> _repeatOut = new();

    void OnRttyChar(RttyChar c)
    {
        var shown = _rtty!.Shown((RttyDecoderId)_w.Digital.SelectedDecoder);
        // A e B combinano i bit (LLR), C i caratteri (confidenza della rete): si usa il decoder mostrato
        if (c.Decoder == shown && _s.RttyRepeatMatch && _repeat.Add(c) is { } comb) _repeatOut.Enqueue(comb);
        if (c.Decoder != shown) return;   // C non attivo (50 Bd, 200 Hz): mostra A
        // la parola combinata entra tra { } alla fine della parola mostrata, se il decoder mostrato
        // non ha già ricevuto proprio quella (C, più lento di A, spesso l'ha già giusta)
        if (c.Ch is ' ' or '\n' or '\r')
        {
            if (_shownWord.Length > 0) { _shownRecent.Enqueue(_shownWord.ToString()); if (_shownRecent.Count > 12) _shownRecent.Dequeue(); _shownWord.Clear(); }
            while (_repeatOut.Count > 0)
            {
                var p = _repeatOut.Dequeue();
                if (!_shownRecent.TakeLast(3).Contains(p)) _rxPending.Append(" {").Append(p).Append('}');
            }
        }
        else _shownWord.Append(char.ToUpperInvariant(c.Ch));
        _rxPending.Append(c.Ch);
    }
    readonly StringBuilder _shownWord = new();
    readonly Queue<string> _shownRecent = new();

    void PollRtty()
    {
        if (_rtty == null) return;
        try { _rtty.Poll(); } catch (Exception ex) { _rttyError = "RTTY: " + ex.Message; return; }
        if (_rxPending.Length == 0) return;
        var s = _rxPending.ToString(); _rxPending.Clear();
        _w.Digital.Append(s);
        try { OnRttyDecodedText(s); } catch (Exception ex) { Diagnostics.Write("Nominativi dal RTTY", ex); }
        _w.Qtc.Feed(s);   // sessione QTC in ricezione: la rete cerca le righe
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
                _cluster.LineReceived += l => { Interlocked.Increment(ref _clusterLines); if (!l.StartsWith("DX de", StringComparison.OrdinalIgnoreCase)) Diagnostics.Trace(LogTopic.Net, "Cluster", l, true); else if (Diagnostics.On(LogTopic.Spots)) Diagnostics.Trace(LogTopic.Spots, "Cluster", l); };
                _cluster.StatusChanged += st => Diagnostics.Trace(LogTopic.Net, "Cluster", $"{_s.ClusterHost}: {st}");
                _cluster.SpotReceived += s => Interlocked.Increment(ref _clusterSpots);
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
                StartRadioInfoTimer();   // RadioInfo subito a ogni cambio (al massimo 5 al secondo) e ogni 10 s
            }
            catch (Exception ex) { Diagnostics.Write("UDP N1MM", ex); }
        }
        // vie d'invio dei QSO via UDP (HamConnect, log di stazione, altre istanze)
        try { _router = new QsoRouter(_s.QsoRoutes ?? new()); if (_router.Count == 0) { _router.Dispose(); _router = null; } }
        catch (Exception ex) { Diagnostics.Write("Vie d'invio QSO", ex); _router = null; }
        // modulo VHF (secondo eseguibile): collegamento locale
        if (!_s.VhfLink) { Safe(() => _vhf?.Dispose()); _vhf = null; _sdrLentToVhf = false; }
        else if (_vhf == null)
        {
            try
            {
                _vhf = new VhfLinkServer(VhfHello);
                _vhf.Command += (t, _) => Diagnostics.Trace(LogTopic.Net, "Modulo VHF", "comando " + t, true);
                _vhf.Command += (t, e) => Dispatcher.UIThread.Post(() => OnVhfCommand(t, e));
                _vhf.ClientDropped += () => Dispatcher.UIThread.Post(OnVhfClientDropped);
                _vhf.Start();
            }
            catch (Exception ex) { Diagnostics.Write("Collegamento VHF", ex); _vhf = null; }
        }
        // WSJT-X / JTDX / MSHV / NBMODES-IC8TEM
        if (_s.WsjtxUdp)
        {
            try
            {
                var mc = System.Net.IPAddress.TryParse(_s.WsjtxMulticast.Trim(), out var g) ? g : null;
                _wsjtx = new WsjtxServer(_s.WsjtxPort, null, mc);
                _wsjtx.QsoLogged += m => { if (m.Id != QsoRouter.ClientId) Ui(() => LogFromWsjtx(m)); };   // mai i propri QSO rimandati indietro
                // con un client WSJT-X attivo le decodifiche si mostrano sempre (anche se la radio dice USB/DATA)
                _wsjtx.Decoded += _ => Interlocked.Increment(ref _wsjtxPackets);
                _wsjtx.Status += st => { if (Diagnostics.On(LogTopic.Net)) Diagnostics.Trace(LogTopic.Net, "WSJT-X", $"{st.Mode} {st.DialFrequencyHz / 1000.0:0.0} kHz", true); };
                _wsjtx.Decoded += d => Ui(() => { _wsjtxSeen = DateTime.UtcNow; _w.Digital.Append($"\n{d.Snr,3} {d.DeltaFrequency,4} {d.Message}"); });
                _wsjtx.Status += st => Ui(() =>
                {
                    _wsjtxSeen = DateTime.UtcNow;
                    var mode = st.Mode.ToUpperInvariant() switch { "FT8" => Mode.FT8, "FT4" => Mode.FT4, _ => (Mode?)null };
                    if (mode != null) _wsjtxMode = mode;
                    if (mode != null) mode = WsjtxModes.Follow(mode.Value, _rig is { Status: DeviceStatus.Connected } rg ? rg.Mode : null, _w.Session?.Def.Modes);
                    // la frequenza la dà la radio se c'è il CAT; il modo segue WSJT-X (la radio vede solo USB/DATA)
                    var khz = _rig == null && st.DialFrequencyHz > 0 ? WsjtxKHz(st.DialFrequencyHz / 1000.0) : _w.FreqKHz;
                    if (mode != null && mode != _w.CurrentMode) { _w.SetRadio(khz, mode); UpdateRx(_w.CurrentMode); }
                    else if (_rig == null && st.DialFrequencyHz > 0) _w.SetRadio(khz, null);
                });
                _wsjtx.Error += ex => Diagnostics.Write("WSJT-X UDP", ex);
                _wsjtx.Start();
            }
            catch (Exception ex)
            {
                Diagnostics.Write("WSJT-X UDP", ex);
                _w.Toast($"WSJT-X non collegato: la porta UDP {_s.WsjtxPort} è già usata in esclusiva da un altro programma (JTAlert, GridTracker, un altro logger o una copia di YA-CONTEST ancora aperta). " +
                         "Chiudilo, oppure in WSJT-X e qui (Impostazioni › Rete) usa l'indirizzo multicast 224.0.0.1, così ricevono tutti.");
            }
        }
        StartScoreUpload();
        // Club Log: QSO in tempo reale in modalità DXpedition (o in tutti i contest, se scelto)
        if (_s.ClubLogEnabled)
        {
            _clublog = new ClubLogClient
            {
                Email = _s.ClubLogEmail, Password = _s.ClubLogPassword, ApiKey = _s.ClubLogApiKey, ProgramVersion = Version,
                Callsign = ClubLogCall(_w.Session),
            };
            if (!_clublog.Configured) _w.Toast("Club Log: mancano e-mail, password, nominativo o chiave API (Impostazioni › Rete)");
            _clCts = new CancellationTokenSource();
            var ct = _clCts.Token; var cl = _clublog;
            _ = Task.Run(() => ClubLogLoop(cl, ct));
        }
        StartLink();
        // QRZ.com: ricerca del nominativo (dati XML) e invio dei QSO al logbook QRZ
        if (_s.QrzLookup && _s.QrzUser.Length > 0)
        {
            _qrz = new QrzClient { Agent = "YA-CONTEST " + Version };
            _qrz.SetCredentials(_s.QrzUser, _s.QrzPassword);
        }
        if (_s.QrzLogbookUpload && _s.QrzLogbookKey.Length > 0)
        {
            _qrzLog = new QrzLogbookClient { ApiKey = _s.QrzLogbookKey };
            _clCts ??= new CancellationTokenSource();
            var ct2 = _clCts.Token; var ql = _qrzLog;
            _ = Task.Run(() => QrzLoop(ql, ct2));
        }
    }

    DateTime _wsjtxSeen;
    Mode? _wsjtxMode;
    bool WsjtxActive => (DateTime.UtcNow - _wsjtxSeen).TotalSeconds < 60;

    /// <summary>
    /// Modo letto dalla radio: in un contest solo FT8/FT4 (o con WSJT-X attivo) il modo DATA/USB della radio è FT8/FT4,
    /// non RTTY: si tiene quello di WSJT-X o del contest.
    /// </summary>
    Mode? RigModeForContest(Mode? rigMode)
    {
        if (rigMode == null) return null;
        if (_if12 != null && rigMode is Mode.AM or Mode.FM) return _if12Mode;   // in AM solo per la IF larga: si lavora in CW (o RTTY)
        var def = _w.Session?.Def;
        bool ftOnly = def != null && def.Modes.Count > 0 && def.Modes.All(x => x.ToUpperInvariant() is "FT8" or "FT4");
        bool dataish = rigMode is Mode.RTTY or Mode.DIGI or Mode.PSK or Mode.SSB or Mode.FT8 or Mode.FT4;
        if (!dataish) return rigMode;
        if (WsjtxActive && _wsjtxMode != null && rigMode is not Mode.SSB) return _wsjtxMode;
        if (ftOnly) return _wsjtxMode ?? (def!.Modes[0].ToUpperInvariant() == "FT4" ? Mode.FT4 : Mode.FT8);
        return rigMode;
    }

    void LogFromWsjtx(WsjtxQsoLogged m)
    {
        var s = _w.Session;
        if (s == null || m.DxCall.Length < 3 || _w.Refused()) return;
        var khz = WsjtxKHz(m.TxFrequencyHz / 1000.0);
        var q = WsjtxContest.Build(m, s.Engine, khz, _w.CurrentBand, _s.OperatorNow, s.NextSerial);
        if (_s.OwnCalls) q.Operator = _s.Station.Call;   // ognuno col suo nominativo: è di chi opera adesso qui
        // lo stesso QSO può arrivare due volte (QSOLogged e LoggedADIF, o dopo un riavvio)
        if (s.Log.Any(x => x.Call == q.Call && x.Band == q.Band && x.Mode == q.Mode && Math.Abs((x.TimeUtc - q.TimeUtc).TotalSeconds) < 90)) return;
        // il contest non prevede questo modo: nel log non entra, senza numero né doppio
        if (WsjtxContest.Refused(s.Engine, q, m.Mode) is { } why)
        {
            var text = WsjtxContest.RefusedText(q, m.Mode, m.Id, why);
            Diagnostics.Trace(LogTopic.Net | LogTopic.Contest, "WSJT-X", text);
            if (!_w.RefusedInRuleBar(q, m.Id)) _w.Toast(text);
            return;
        }
        var added = s.Add(q);
        OnQsoLogged(added);
        _w.Toast($"Registrato da {m.Id}: {q.Call}");
    }

    /// <summary>Self-spot: il proprio nominativo sulla frequenza attuale (AltGr+F3 / Ctrl+Alt+F3). Molti regolamenti lo vietano.</summary>
    public void SelfSpot()
    {
        if (_cluster == null) { _w.Toast("Cluster non collegato"); return; }
        var cmd = DxCommands.Self(_w.FreqKHz, SplitTxKHz, _s.Station.Call);
        if (YaContest.Core.Contest.SpotRules.SelfSpotForbidden(_w.Session?.Def.Rules, _w.CurrentMode)) { AskSelfSpot(cmd); return; }
        _ = SendCluster(cmd, "Self-spot inviato: " + cmd + " — controlla che il regolamento lo ammetta");
    }

    /// <summary>Manda il comando e dice «inviato» solo se è partito davvero (il cluster può essere caduto).</summary>
    async Task SendCluster(string cmd, string done)
    {
        bool ok = false;
        try { if (_cluster is { } c) ok = await c.SendAsync(cmd).ConfigureAwait(false); } catch (ObjectDisposedException) { }
        _w.Toast(ok ? done : "Cluster non collegato, non inviato: " + cmd);
    }

    /// <summary>Comando qualsiasi al cluster (Alt+T, come QARTest).</summary>
    public void ClusterCommand(string cmd)
    {
        if (string.IsNullOrWhiteSpace(cmd)) return;
        if (_cluster == null) { _w.Toast("Cluster non collegato"); return; }
        _ = SendCluster(cmd.Trim(), "Al cluster: " + cmd.Trim());
    }

    /// <summary>Spot di <paramref name="call"/> a <paramref name="khz"/>, o alla frequenza della radio.</summary>
    public void SpotCurrent(string call, double? khz = null)
    {
        call = call.Trim().ToUpperInvariant();
        if (call.Length < 3) { _w.Toast("Scrivi il nominativo da segnalare"); return; }
        if (_cluster == null) { _w.Toast("Cluster non collegato"); return; }
        var cmd = DxCommands.Spot(khz ?? _w.FreqKHz, call);
        _ = SendCluster(cmd, "Spot inviato: " + cmd);
    }

    // ================================================================== eventi dal log
    bool ClubLogActive => _clublog != null && _w.Session != null && (_w.Session.Def.Id == "DXPEDITION" || _w.Session.Def.IsStationLog || _s.ClubLogAllContests);

    /// <summary>Invia a Club Log i QSO in coda, uno per volta (realtime.php); se la rete manca riprova ogni minuto.</summary>
    async Task ClubLogLoop(ClubLogClient cl, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                if (cl.Blocked || !cl.Configured || !_clQueue.TryPeek(out var x)) { await Task.Delay(2000, ct); continue; }
                var to = x.Log ?? (_s.ClubLogCallsign.Length > 0 ? _s.ClubLogCallsign : x.Me.Call).ToUpperInvariant();   // il nominativo può cambiare da un contest all'altro
                var r = await cl.UploadQsoAsync(x.Q, x.Me, ct, to, sign: x.Log != null);
                if (r.Status == ClubLogStatus.Ok) { _clQueue.Remove(x); await Task.Delay(500, ct); continue; }
                if (r.Status == ClubLogStatus.Rejected) { Dispatcher.UIThread.Post(() => _w.Toast(r.Message)); continue; }
                Diagnostics.Write("Club Log", new Exception(r.Message));
                await Task.Delay(TimeSpan.FromMinutes(1), ct);
            }
            catch (OperationCanceledException) { return; }
            catch (Exception ex) { Diagnostics.Write("Club Log", ex); try { await Task.Delay(TimeSpan.FromMinutes(1), ct); } catch { return; } }
        }
    }

    // ================================================================== multi-operatore
    bool _linkWaits;

    void StartLink()
    {
        var session = _w.Session;
        if (!_s.MultiOpEnabled) return;
        if (session == null) { _linkWaits = true; return; }   // il log non si è aperto: si parte col prossimo
        // log in sola lettura: il collegamento lo tiene l'altra copia; riparte aprendo un log in cui si può scrivere
        _linkWaits = session.ReadOnly; _notJoined = "";
        if (_linkWaits) return;
        try
        {
            var station = (_s.MultiOpStation.Length > 0 ? _s.MultiOpStation : Environment.MachineName).ToUpperInvariant();
            var log = new YaContest.Core.MultiOp.PeerLog(station);
            _linkFile = session.FilePath + YaContest.Core.Data.LogBackup.ShareExt;
            Safe(() => log.Load(_linkFile));
            // primo collegamento con un log già pieno: i QSO esistenti partono con la prima sincronizzazione
            var share = new YaContest.Core.MultiOp.QsoShare(log, () => session.Log, q => session.FromNetwork(() => session.Add(q)), q => session.FromNetwork(() => session.Update(q)),
                id => session.FromNetwork(() => session.Delete(id)), session.ForgetUndo, () => ReferenceEquals(_w.Session, session) && ReferenceEquals(_link?.Log, log), session.WasDeleted);
            var rules = (_s.MultiOpRules == AutoRules ? null : YaContest.Core.MultiOp.InterlockPresets.ByName(_s.MultiOpRules))
                        ?? RulesForContest(session.Def, RulesCategory(session));
            _w.Toast("Multi-op: regole «" + rules.Name + "»");
            var link = _link = new YaContest.Core.MultiOp.PeerLink(new YaContest.Core.MultiOp.PeerLinkOptions
            {
                Station = station, Operator = _s.Station.Call, ContestId = session.Def.Id, Version = Version, Secret = _s.MultiOpSecret,
                IsMaster = _s.MultiOpMaster, MasterHost = _s.MultiOpHost, Port = _s.MultiOpPort, Rules = rules,
                SerialPerBand = session.SerialPerBand, UsesQtc = session.Def.Qtc?.Enabled == true,
                Discovery = true, DiscoveryPort = _s.MultiOpPort, LogCall = session.Header?.Call ?? _s.Station.Call,
            }, log);
            if (_s.MultiOpMaster) link.SerialFloor = b => session.NextSerial(b) - 1;
            // dove ognuno usa il suo nominativo: ogni QSO va in rete con scritto chi l'ha fatto, e quelli degli altri restano loro
            bool FromOther(long id) => log.GidOf(id) is { } g && log.Get(g) is { Origin.Length: > 0 } r && r.Origin != station;
            foreach (var q in session.SignForNetwork(FromOther)) if (log.GidOf(q.Id) != null) log.RecordLocal(YaContest.Core.MultiOp.PeerChangeKind.Updated, q, q.Id);
            if (share.Start() is { } notWritten) LinkNotWritten(notWritten);
            session.MeetRemote(FromOther);
            link.QsoChanged += c => Ui(() => ApplyRemote(link, session, share, c));
            link.CallsCorrected += to => Ui(() => { if (_link == link) _w.CorrectedElsewhere(session, to); });
            link.TransmitHoldersChanged += _ => Ui(UpdateTxBan);
            link.CqPreempted += who => Ui(() => PreemptCq(link, who));
            link.StatusReceived += st => Ui(() => OnPeerStatus(link, st));
            link.StateChanged += st => Ui(() => { _w.Toast("Multi-op: " + st); _w.DropSpareSerials(); _w.RefreshAll(); });   // una principale nuova o riaccesa può ridare gli stessi numeri
            link.ChatReceived += m => Ui(() => NetMessage(link, m));
            link.ClockSample += PeerClockSample;
            WatchNetwork(link);
            StartQtcShare(link, session);
            if (_linkFile != null) Safe(() => log.Save(_linkFile));
            link.Start();
            link.UpdateStatus(new YaContest.Core.MultiOp.StationStatus
            {
                Station = station, Operator = _s.Station.Call, Bands = _w.ChosenBands, Band = _w.CurrentBand, Mode = _w.CurrentMode, FreqKHz = _w.FreqKHz,
                Tx = _s.MultiOpTx, Role = _s.MultiOpTx == 2 ? YaContest.Core.MultiOp.TxRole.Mult : YaContest.Core.MultiOp.TxRole.Run,
            });
        }
        catch (Exception ex) { Diagnostics.Write("Multi-op", ex); _w.Toast("Multi-op non avviato: " + ex.Message); StopLink(); }
    }

    public const string AutoRules = "Automatica (dal contest e dalla categoria)";

    void StopLink()
    {
        StopQtcShare();
        Ui(() => { UpdateTxBan(); UpdateNetBar(); });
        var l = _link; _link = null;
        if (l == null) return;
        if (_linkFile != null) Safe(() => l.Log.Save(_linkFile));
        Safe(() => l.Dispose());
    }

    /// <summary>QSO arrivato da un'altra postazione: nel log locale, senza rimandarlo in rete.</summary>
    void ApplyRemote(YaContest.Core.MultiOp.PeerLink l, ContestSession s, YaContest.Core.MultiOp.QsoShare share, YaContest.Core.MultiOp.PeerQsoChange c)
    {
        try
        {
            if (!share.Remote(c.Gid)) return;   // nel frattempo si è aperto un altro log
            if (c.Kind == YaContest.Core.MultiOp.PeerChangeKind.Deleted && s.Log.Count == 0) { l.ResetSerials(); _w.DropSpareSerials(); }
            if (_linkFile != null) Safe(() => l.Log.Save(_linkFile));
        }
        catch (Exception ex) { Diagnostics.Write("Multi-op QSO", ex); }
    }

    public void OnQsoUpdated(Qso q)
    {
        if (_w.Session?.ReadOnly == true) return;
        try { _link?.PublishUpdate(q); } catch (Exception ex) { Diagnostics.Write("Multi-op", ex); }
        if (_router != null && _w.Session != null) Safe(() => _router.Updated(q, StationFor(_w.Session, q), ContestNameForUdp(), _w.Session.Engine.Group != null));
    }
    public void OnQsoDeleted(Qso q)
    {
        if (_w.Session?.ReadOnly == true) return;
        try { _link?.PublishDelete(q.Id); if (_w.Session?.Log.Count == 0) { _link?.ResetSerials(); _w.DropSpareSerials(); } } catch (Exception ex) { Diagnostics.Write("Multi-op", ex); }
        if (_router != null && _w.Session != null) Safe(() => _router.Deleted(q, StationFor(_w.Session, q), ContestNameForUdp()));
    }

    string ContestNameForUdp() => _w.Session == null || _w.Session.Def.IsStationLog ? "" : _w.Session.Def.Cabrillo.Length > 0 ? _w.Session.Def.Cabrillo : _w.Session.Def.Id;

    /// <summary>Più postazioni collegate: il progressivo si prenota dal master.</summary>
    public bool SharedSerials => _link != null;
    /// <summary>Prenota dal master il prossimo progressivo; null se il master non risponde.</summary>
    public Task<int?> ReserveSerialAsync(string band) => _link?.RequestSerialAsync(band) ?? Task.FromResult<int?>(null);

    /// <summary>Segmenti dei beacon (kHz, frequenza vera): si ascolta per collaudare la frequenza, ma non si trasmette.</summary>
    public static bool InBeaconSegment(double rfKHz) => YaContest.Core.Contest.BeaconSpots.InSegment(rfKHz);

    /// <summary>Interlock: chiede il permesso di trasmettere (multi-single, multi-two); senza multi-op sempre sì.</summary>
    /// <param name="tx">Il messaggio che aspetta il permesso: se è negato gli si dice perché.</param>
    async Task<bool> TxGate(TxAttempt? tx = null)
    {
        StopReplay();   // il riascolto di un QSO lascia il posto alla trasmissione
        if (!await TxGateCore(tx).ConfigureAwait(false)) return false;
        StopReplay();   // avviato mentre il messaggio aspettava il permesso
        try { if (await If12BeforeTxAsync().ConfigureAwait(false)) return true; }
        catch (Exception) { TxDone(); throw; }
        TxDone();   // la radio è rimasta in AM: non si trasmette
        tx?.Fail("la radio non ha cambiato modo");
        return false;
    }

    async Task<bool> TxGateCore(TxAttempt? tx)
    {
        // IC-9700: si trasmette dal MAIN, e la sua banda dev'essere certa (log, numero, amplificatore e antenna sono i suoi)
        if (await MainProblemAsync().ConfigureAwait(false) is { } main)
        {
            Ui(() => _w.Toast("Non trasmesso: " + main));
            tx?.Fail(main);
            return false;
        }
        var txKHz = SplitTxKHz ?? _w.FreqKHz;   // in split si trasmette sulla frequenza di TX
        if (_s.TxBlockBeacons && InBeaconSegment(txKHz))
        {
            Ui(() => _w.Toast($"Trasmissione bloccata: {txKHz / 1000:0.000} MHz è nel segmento dei beacon (si ascolta, non si trasmette)"));
            tx?.Fail("la frequenza è nel segmento dei beacon");
            return false;
        }
        if (_rig != null && BandTxProblem is { } xv)
        {
            Ui(() => _w.Toast("Trasmissione bloccata: " + xv + BandTableHint));
            tx?.Fail("la frequenza della radio col transverter è impossibile");
            return false;
        }
        ApplyPttTimes();
        // amplificatore: banda ammessa? (STBY confermato, blocco o avviso secondo le impostazioni)
        if (_ampGuard is { } g)
        {
            var (ok, msg) = await g.BeforeTransmitAsync(_w.FreqKHz).ConfigureAwait(false);
            if (msg.Length > 0) Ui(() => _w.Toast(msg));
            if (!ok) { tx?.Fail(msg.Length > 0 ? msg : "fermata dall'amplificatore"); return false; }
        }
        if (BandTell.Flush()) await Task.Delay(30).ConfigureAwait(false);   // relè di antenne e transverter
        await So2rBeforeTransmitAsync().ConfigureAwait(false);   // SO2R: TXn prima del PTT, mai durante
        _txHold.Enter(() => SetAmpTx(true));   // l'ampli non cambia banda mentre si trasmette
        _txLimit.Touch(DateTime.UtcNow);
        var l = _link;
        if (l == null) return true;
        bool? newMult = _w.LastEvaluation is { } ev ? ev.NewMults.Count > 0 : null;
        YaContest.Core.MultiOp.TxDecision d;
        try { d = await AskTxAsync(l, _s.MultiOpTx == 2 ? newMult : null).ConfigureAwait(false); }
        catch (Exception) { _txHold.Leave(() => SetAmpTx(false)); throw; }
        // trasmissione negata dal multi-op: l'ampli deve saperlo, altrimenti resta "in TX" e smette di seguire la banda
        if (!d.Allowed) { _txHold.Leave(() => SetAmpTx(false)); bool cq = TxIsCq == true; Ui(() => { if (!cq || !_w.CqDenied(d.By)) _w.Toast(d.Reason); }); tx?.Fail(d.Reason); return false; }
        if (TxIsCq == false) Ui(SendStatus);   // «in QSO» agli altri subito, non al prossimo secondo
        if (d.Warning.Length > 0) Ui(() => _w.Toast(d.Warning));
        return true;
    }

    void SetAmpTx(bool tx)
    {
        _txOn = tx;   // stato di trasmissione (RadioInfo UDP, band map ferma)
        try { if (_ampGuard != null) _ampGuard.SetTransmitting(tx); else _amp?.SetTransmitting(tx); } catch { }
        So2rSetTransmitting(tx);
    }

    // ------------------------------------------------------------------ eco del testo trasmesso
    object? _echoCw, _echoFsk;
    int _cwEchoCount;   // caratteri d'eco del keyer CW arrivati (sul thread dell'interfaccia)
    volatile bool _txEchoLive;

    /// <summary>Si aggancia una volta all'eco dei keyer (CW, FSK); vero se il keyer CW dice cosa esce carattere per carattere.</summary>
    bool HookEcho()
    {
        if (_cw is { } k && !ReferenceEquals(_echoCw, k))
        {
            _echoCw = k;
            k.Echo += c => { if (ReferenceEquals(_cw, k)) { _txEchoLive = true; Ui(() => { _cwEchoCount++; _w.Digital.TxChars(c.ToString()); }); } };
        }
        if (_fsk is { } f && !ReferenceEquals(_echoFsk, f))
        {
            _echoFsk = f;
            f.Echo += c => { if (ReferenceEquals(_fsk, f)) { _txEchoLive = true; Ui(() => _w.Digital.TxChars(c.ToString())); } };
        }
        return _cw != null && _cw is not RigCwKeyer;   // il CW via CAT non dice cosa esce
    }

    /// <summary>Eco a tempo (AFSK, TCI, audio LAN): primo carattere dopo <paramref name="leadMs"/>, poi uno ogni <paramref name="charSec"/>; si ferma con Esc.</summary>
    async Task EchoByTimeAsync(string text, int leadMs, double charSec, int gen)
    {
        try
        {
            await Task.Delay(Math.Max(0, leadMs)).ConfigureAwait(false);
            var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < text.Length; i++)
            {
                if (gen != Volatile.Read(ref _txGen)) return;
                var wait = TimeSpan.FromSeconds(i * charSec) - sw.Elapsed;
                if (wait > TimeSpan.Zero) await Task.Delay(wait).ConfigureAwait(false);
                if (gen != Volatile.Read(ref _txGen)) return;
                var c = text[i];
                Ui(() => _w.Digital.TxChars(c.ToString()));
            }
        }
        catch { }
    }

    // ------------------------------------------------------------------ tastiera CW (Ctrl+K / Alt+K)
    readonly HeldTx _kbd = new();
    bool _cwKbd => _kbd.On;
    Task<bool>? _cwKbdLast;

    /// <summary>Apre la trasmissione da tastiera: controllo multi-op e ampli, PTT chiuso finché la finestrella è aperta.</summary>
    public async Task<bool> CwKeyboardStartAsync()
    {
        if (_cw == null) { Ui(() => _w.Toast("Tastiera CW: nessun keyer CW (Impostazioni › Radio)")); return false; }
        if (_cwKbd) return true;
        if (_cw is SerialLineCwKeyer or AudioCwKeyer && NoPtt) { Ui(() => _w.Toast("Tastiera CW: il PTT non è pronto (Impostazioni › Radio)")); return false; }
        var ptt = _ptt;
        // chiusa mentre si apre (permesso del multi-op, radio lenta): PTT e permesso si lasciano appena arrivano
        try { if (!await _kbd.StartAsync(() => TxGate(), () => ptt?.OnAsync() ?? Task.CompletedTask, () => ptt?.OffAsync() ?? Task.CompletedTask, TxDone).ConfigureAwait(false)) return false; }
        catch (Exception ex) { Ui(() => _w.Toast("PTT: " + ErrorText.Of(ex))); return false; }
        HookEcho(); _txEchoLive = false;
        Ui(() => _w.Digital.BeginTx());
        return true;
    }

    /// <summary>Caratteri scritti nella finestrella: partono subito (il PTT resta chiuso fra uno e l'altro).</summary>
    public void CwKeyboardSend(string text)
    {
        if (!_cwKbd || _cw == null || text.Length == 0 || TypingBanned()) return;
        _txLimit.Touch(DateTime.UtcNow);
        var t = _cwKbdLast = _cw.SendAsync(text.ToUpperInvariant());
        _ = t.ContinueWith(x => { var ex = x.Exception!.GetBaseException(); Diagnostics.Write("Tastiera CW", ex); Ui(() => _w.Toast("CW: " + ErrorText.Of(ex))); }, TaskContinuationOptions.OnlyOnFaulted);
    }

    /// <summary>Chiude: aspetta i caratteri ancora in coda (abort = Esc: subito), poi PTT giù.</summary>
    public async Task CwKeyboardStopAsync(bool abort, string sent)
    {
        if (!_kbd.Stop()) return;
        try
        {
            if (abort) Safe(() => _cw?.Abort());
            else if (_cw is RigCwKeyer { ByWords: true } rk && _cwKbdLast != null) await Task.WhenAny(rk.SendAsync(" "), Task.Delay(30000)).ConfigureAwait(false);   // lo spazio fa partire l'ultima parola
            else if (_cwKbdLast is { } last) await Task.WhenAny(last, Task.Delay(30000)).ConfigureAwait(false);
        }
        finally
        {
            try { if (_ptt != null) { if (abort) _ptt.ForceOff(); else await _ptt.OffAsync().ConfigureAwait(false); } } catch { try { _ptt?.ForceOff(); } catch { } }
            TxDone();
            _cwKbdLast = null;
            bool live = _txEchoLive;
            Ui(() => { if (!live && sent.Trim().Length > 0) _w.Digital.TxChars(sent.Trim()); _w.Digital.EndTx(); });
        }
    }

    /// <summary>Fine di una trasmissione (macro CW/RTTY o messaggio vocale), sul thread dell'interfaccia: serve alla ripetizione del CQ.</summary>
    public event Action? TxFinished;
    void TxDone()
    {
        _txLimit.Touch(DateTime.UtcNow);   // il tempo massimo vale per messaggio
        // due macro in coda: la fine della prima non toglie il permesso né lo stato TX dell'ampli alla seconda, ancora in aria
        if (!_txHold.Leave(() => { try { _link?.ReleaseTransmit(); } catch { } SetAmpTx(false); })) return;
        If12AfterTx();
        Ui(() => TxFinished?.Invoke());
    }

    bool QrzLogActive => _qrzLog != null && _w.Session != null && (_w.Session.Def.Id == "DXPEDITION" || _w.Session.Def.IsStationLog || _s.QrzAllContests);

    async Task QrzLoop(QrzLogbookClient ql, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                if (!_qrzQueue.TryPeek(out var x)) { await Task.Delay(2000, ct); continue; }
                var q = x.Q;
                var r = await ql.InsertAsync(x.Me, q, false, ct);
                if (r.IsSuccess) { _qrzQueue.Remove(x); Ui(() => { if (_w.Session is { } ss && ss.Log.Contains(q)) ss.MarkSent("qrz", new[] { q }); }); await Task.Delay(500, ct); continue; }
                if (r.Status == QrzLogbookStatus.Auth)
                {
                    Dispatcher.UIThread.Post(() => _w.Toast("QRZ Logbook: chiave API rifiutata, invii fermati (" + r.Reason + ")"));
                    return;
                }
                if (r.Status == QrzLogbookStatus.Fail) { _qrzQueue.Remove(x); Diagnostics.Write("QRZ Logbook", new Exception(q.Call + ": " + r.Reason)); continue; }
                await Task.Delay(TimeSpan.FromMinutes(1), ct);
            }
            catch (OperationCanceledException) { return; }
            catch (Exception ex) { Diagnostics.Write("QRZ Logbook", ex); try { await Task.Delay(TimeSpan.FromMinutes(1), ct); } catch { return; } }
        }
    }

    /// <summary>Riga di informazioni da QRZ.com per il nominativo (nome, città, locatore, QSL); vuota se spento o non trovato.</summary>
    public async Task<string> QrzInfoAsync(string call, CancellationToken ct)
    {
        var q = _qrz;
        if (q == null || call.Length < 3) return "";
        if (_w.Session?.Def.NoCallDatabases == true) return "";   // WRTC e simili: niente banche dati di nominativi
        try
        {
            var r = await q.LookupAsync(call, ct);
            if (r == null) return "";
            var parts = new List<string>();
            if (r.DisplayName.Length > 0) parts.Add(r.DisplayName);
            if (r.Addr2.Length > 0) parts.Add(r.Addr2 + (r.State.Length > 0 ? " " + r.State : ""));
            if (r.Grid.Length > 0) parts.Add(r.Grid);
            if (r.QslManager.Length > 0 && !r.QslManager.Equals("NONE", StringComparison.OrdinalIgnoreCase)) parts.Add("QSL via " + r.QslManager);
            if (r.Lotw == true) parts.Add("LoTW");
            if (r.IsLimited) parts.Add("(dati ridotti: serve l'abbonamento XML di QRZ)");
            return "QRZ: " + string.Join(" · ", parts);
        }
        catch (OperationCanceledException) { throw; }
        catch (QrzException ex) { return "QRZ: " + ex.Message; }
        catch { return ""; }
    }

    /// <summary>Tutto il log su Club Log in un file (putlogs.php): primo invio o dopo una lunga assenza di rete.</summary>
    public async Task UploadLogToClubLogAsync()
    {
        var s = _w.Session;
        if (s == null || s.Log.Count == 0) { _w.Toast("Nessun QSO da inviare"); return; }
        var cl = _clublog ?? new ClubLogClient
        {
            Email = _s.ClubLogEmail, Password = _s.ClubLogPassword, ApiKey = _s.ClubLogApiKey, ProgramVersion = Version,
            Callsign = ClubLogCall(s),
        };
        if (!cl.Configured) { _w.Toast("Club Log: mancano e-mail, password, nominativo o chiave API (Impostazioni › Rete)"); return; }
        cl.Reset(); cl.Callsign = ClubLogCall(s);
        var valid = s.Log.Where(q => !q.IsDupe).OrderBy(q => q.TimeUtc).ToList();
        bool group = s.Engine.Group != null; var call = ClubLogCall(s);
        var share = YaContest.Core.Contest.OwnCalls.Share(s.Engine, valid, call); var log = share.Qsos;
        if (group && log.Count == 0) { _w.Toast($"Club Log: nessun QSO da inviare per {call}, il nominativo del log su Club Log. {share.Left}"); return; }
        _w.Toast($"Club Log: invio di {(group ? log.Count : s.Log.Count)} QSO…");
        var me = group ? StationOf(s, call) : _s.Station;
        var r = await Task.Run(() => cl.UploadLogAsync(log, me, default, call, sign: group));
        // dalla coda escono solo i QSO di questo file: possono essercene di un altro log, o registrati intanto
        if (r.Status == ClubLogStatus.Ok) { var sent = new HashSet<Qso>(log, ReferenceEqualityComparer.Instance); _clQueue.RemoveWhere(x => sent.Contains(x.Q)); }
        _w.Toast(r.Status == ClubLogStatus.Ok ? $"Club Log: {log.Count} QSO inviati" + (group ? $" per {call}. {share.Left}".TrimEnd() : "") : r.Message);
    }

    VhfLinkHello VhfHello()
    {
        var raz = RotorNow?.Azimuth; _vhfRotAz = raz ?? double.NaN;   // rotore appena riacceso: la prima lettura parte comunque
        _moonSent = "";
        RotorVhfHello();
        _vhfRigSent = "";   // modulo appena collegato: lo stato della radio parte al prossimo secondo
        var h = new VhfLinkHello { MyCall = _s.Station.Call, MyLoc = _s.Station.Locator, Band = _w.CurrentBand, FreqKHz = _w.FreqKHz, RotorAz = raz };
        var sess = _w.Session;
        if (sess != null)
        {
            h.Contest = sess.Def.Name; h.StationLog = sess.Def.IsStationLog; h.Bands = sess.Def.Bands.ToList();
            h.Session = Path.GetFileNameWithoutExtension(sess.FilePath ?? "");
        }
        h.Qsos = VhfQsos(); _vhfWorked.Reset(h.Qsos);
        return h;
    }

    static string VhfLoc(Qso q) => q.RcvdExch.FirstOrDefault(e => e != null && YaContest.Core.Geo.Locator.IsValid(e)) ?? "";

    void OnVhfCommand(string t, System.Text.Json.JsonElement e)
    {
        try
        {
            if (t == "call") CallFromVhf(e);
            else if (OnVhfRotorCommand(t, e)) { }      // giro d'ascolto, fascio per banda
            else if (OnVhfPanCommand(t, e)) { }        // panadapter nel modulo VHF: SDR, QSY, split, spot, skimmer
            else if (t == "kstfreq") AddKstSpot(e);   // frequenza annunciata nella chat ON4KST → panadapter
            else if (t == "sked") { if (VhfLinkMsg.Parse<VhfLinkSkedGo>(e) is { } g) GoToSked(g); }   // clic su uno sked: QSY, nominativo e rotore
            else if (t == "alerts") { if (VhfLinkMsg.Parse<VhfLinkAlerts>(e) is { } al) _w.ShowVhfAlerts(al.Items); }
            else if (t == "rotorstop") { if (HasRotor) StopRotor(); }
            else if (t == "rotorfree") { if (HasRotor && e.TryGetProperty("dir", out var fd) && fd.TryGetInt32(out var d1) && d1 is 1 or -1) RotateFree(d1); }
            else if (t == "rotorstep") { if (HasRotor && e.TryGetProperty("deg", out var sd) && sd.TryGetDouble(out var d2) && Math.Abs(d2) <= 45) RotateStep(d2); }
            else if (t == "moon") { if (e.TryGetProperty("on", out var mo)) SetMoon(mo.ValueKind == System.Text.Json.JsonValueKind.True); }
            else if (t == "aim") SetAim(e);
            else if (t == "rotor" && e.TryGetProperty("az", out var a) && a.TryGetDouble(out var az) && HasRotor)
            {
                bool Flag(string n) => e.TryGetProperty(n, out var v) && v.ValueKind == System.Text.Json.JsonValueKind.True;
                bool tour = Flag("tour"), step = tour || Flag("step") && _w.EntryCall.Length < 3;   // «Riprendi» con un nominativo nel campo: l'antenna non deve tornarci da sola
                if (!(tour && TourStepTooLate) && TurnRotor(az, step: step)) _w.Toast($"Rotore → {Bearing.Norm360(az):0}° (modulo VHF)"); else Safe(() => _vhf?.Send(new { t = "rotorno", az }));
            }
        }
        catch (Exception ex) { Diagnostics.Write("Collegamento VHF", ex); }
    }

    public void OnQsoLogged(Qso q)
    {
        if (_w.Session?.ReadOnly == true) return;
        Safe(() => RecordQso(q));
        if (_vhf != null && !q.IsDupe) Safe(() => { _vhfWorked.Sent(new VhfLinkQso { Call = q.Call, Loc = VhfLoc(q), Band = q.Band }); _vhf.SendQso(q.Call, VhfLoc(q), q.Band); });
        try { _link?.PublishAdd(q); } catch (Exception ex) { Diagnostics.Write("Multi-op", ex); }
        if (q.TxForbidden) _w.Toast($"⚠ {q.Call} registrato mentre la regola vietava di trasmettere: è fra i QSO da rivedere (File › Verifica del regolamento)");
        if (ClubLogActive && !q.IsDupe) EnqueueFor(_clQueue, _w.Session!, q, "Club Log", ClubLogCall(_w.Session));
        if (QrzLogActive && !q.IsDupe) EnqueueFor(_qrzQueue, _w.Session!, q, "QRZ", _w.Session!.Engine.Group?.Owner ?? "");
        QLogOnQsoLogged(q);
        // i QSO via UDP passano dalle vie d'invio (il messaggio N1MM del QSO compreso: niente doppioni)
        try
        {
            if (_router != null && _w.Session != null)
            {
                bool group = _w.Session.Engine.Group != null; var me = StationFor(_w.Session, q);
                _router.Logged(q, me, ContestNameForUdp(), QLogAdifOptions(), group);
                if (group && !q.IsDupe) foreach (var v in _router.NotFor(me)) LeftOut($"Via «{v.Name}»", me.Call, v.StationCall.Trim().ToUpperInvariant());
            }
        }
        catch (Exception ex) { Diagnostics.Write("Vie d'invio QSO", ex); }
        SayLeftOut();
        UpdateScoreXml();
    }

    public void OnContestChanged()
    {
        Safe(() => _vhf?.SendHello());
        _assistWarned.Clear();   // nuovo contest o categoria cambiata: l'avviso NON-ASSISTED può ripresentarsi
        if (_s.MultiOpEnabled && _w.Session != null && (_link?.Log != null || _linkWaits)) { StopLink(); StartLink(); }   // il log condiviso è per contest
        _ = Task.Run(() => { LoadHistoryForContest(); InvalidateSpotHints(); });
        InvalidateSpotHints();
        CheckIotaForContest();
        StartScoreUpload();   // acceso ora per questo contest (Dati e categoria)
        CheckVhfModule();
        UpdateScoreXml();
        UpdateRx(_w.CurrentMode);
        _w.SpotsPanel.Owner = _w;
    }

    /// <summary>Punteggio online: spento di serie; parte solo se l'utente l'ha acceso per un contest o per tutti.</summary>
    void StartScoreUpload()
    {
        var os = _s.OnlineScore ??= new OnlineScoreSettings();
        if (os.AnyEnabled && _upload == null)
        {
            try
            {
                _upload = new ScoreUploader { ProgramVersion = Version, Interval = TimeSpan.FromMinutes(os.Minutes) };
                _upload.Servers.AddRange(os.BuildServers());
                if (_upload.Servers.Count == 0) _w.Toast("Punteggio online acceso ma nessun server scelto (Impostazioni › Rete › Punteggio online)");
                else if (os.Cosb && os.CosbUser.Trim().Length == 0)
                    _w.Toast("Punteggio online: per contestonlinescore.com servono nominativo e password del profilo (Impostazioni › Rete)");
                _upload.StatusChanged += OnScoreStatus;
                _upload.Start(ScoreXmlFor);
            }
            catch (Exception ex) { Diagnostics.Write("Punteggio online", ex); }
        }
    }

    bool _scoreOutside;
    /// <param name="byHand">«Invia ora»: anche fuori gara.</param>
    void UpdateScoreXml(bool byHand = false)
    {
        var s = _w.Session;
        _scoreOutside = false;
        // niente XML (quindi niente invio) se il punteggio online non è acceso per questo contest
        if (s == null || s.Def.IsStationLog || _s.Station.Call.Length == 0 || _s.OnlineScore?.IsEnabledFor(s.Def.Id) != true) { _scoreXml = null; return; }
        try
        {
            // log riaperto dopo la gara (per correggerlo): da solo non parte più niente
            _scoreOutside = !ContestPeriod.AutoScore(s.Def, RulesCategory(s), s.Log, DateTime.UtcNow, s.StartOverrideUtc);
            if (_scoreOutside && !byHand) { _scoreXml = null; return; }
            var cat = Category();
            _scoreCategoryBand = cat.Band;
            _scoreXml = ScoreXml.Build(ScoreXmlInfo.From(_s.Station, s.Def.Cabrillo.Length > 0 ? s.Def.Cabrillo : s.Def.Id, cat, s.Def, Version), s.Score);
        }
        catch (Exception ex) { Diagnostics.Write("Punteggio XML", ex); }
    }

    volatile string _scoreCategoryBand = "";

    /// <summary>XML per un server: lo stesso per tutti, con il nome del contest usato da quel server.</summary>
    string? ScoreXmlFor(ScoreServer server) => ScoreXmlFor(server, _scoreXml);
    string? ScoreXmlFor(ScoreServer server, string? xml)
    {
        if (xml == null) return null;
        var cab = _w.Session?.Def is { } d ? (d.Cabrillo.Length > 0 ? d.Cabrillo : d.Id) : "";
        var id = server.ContestIdFor(cab, _scoreCategoryBand);
        return id.Length > 0 && id != cab ? ScoreXml.WithContest(xml, id) : xml;
    }

    string _lastScoreError = "";
    /// <summary>Stato del punteggio online, leggibile da Impostazioni › Rete.</summary>
    public string ScoreUploadStatus => _upload != null && _scoreOutside ? "Fuori gara: si manda solo con «Invia ora»" + (_upload.LastStatus.Length > 0 ? " — " + _upload.LastStatus : "") : _upload?.LastStatus ?? (_s.OnlineScore?.AnyEnabled == true ? "In avvio" : "Spento");

    void OnScoreStatus(string text, bool error)
    {
        Diagnostics.Trace(LogTopic.Net, "Punteggio online", (error ? "errore: " : "") + text);
        // un avviso solo quando l'errore cambia (non a ogni tentativo)
        var key = error ? System.Text.RegularExpressions.Regex.Replace(text, @"\d\d:\d\dZ", "") : "";
        if (key == _lastScoreError) return;
        _lastScoreError = key;
        Dispatcher.UIThread.Post(() => _w.Toast(error ? "Punteggio online — " + text : "Punteggio online inviato: " + text));
    }

    /// <summary>«Invia ora» dalle impostazioni: un invio subito, fuori dall'intervallo.</summary>
    public async Task<string> SendScoreNowAsync()
    {
        UpdateScoreXml(true);
        if (_upload == null) return "Punteggio online spento";
        if (_scoreXml is not { } xml) return "Niente da inviare: apri un contest con l'invio acceso e imposta il nominativo";
        UpdateScoreXml();   // fuori gara resta un invio solo
        await _upload.UploadAsync(sv => ScoreXmlFor(sv, xml)).ConfigureAwait(false);
        return _upload.LastStatus;
    }

    public void Tick()
    {
        _ticks++;
        MultiOpTick();
        RotorTick();
        if (_ticks % 15 == 0) _w.SpotsPanel.Render(_w.CurrentBand);
        PanFollowRig();
        SsbTick(); RecorderTick(); SelfSpotTick();
        if (_ticks % 2 == 0) { SdrFollow(); PanWatch(); UpdateSkimmer(); RefreshResolver(); }
        if (_vhf != null && _vhf.Clients > 0)
        {
            var b = _w.CurrentBand; if (b != _vhfBand) { _vhfBand = b; Safe(() => _vhf.SendBand(b, _w.FreqKHz)); }
            var dx = _w.Candidate().Call; if (dx != _vhfDx) { _vhfDx = dx; Safe(() => _vhf.SendDx(dx)); }
            if (RotorNow?.Azimuth is double raz && (double.IsNaN(_vhfRotAz) || Math.Abs(raz - _vhfRotAz) >= 1)) { _vhfRotAz = raz; Safe(() => _vhf.SendRotor(raz)); }
            else if (RotorNow?.Azimuth == null && !double.IsNaN(_vhfRotAz)) { _vhfRotAz = double.NaN; Safe(() => _vhf.SendRotorNone()); }   // altra banda senza rotore, o rotore tolto
            VhfPanTick();
            if (_ticks % 2 == 0) VhfLogTick();
            _w.RefreshVhfAlerts();
        }
        if (_ticks % 60 == 0) UpdateScoreXml();
        if (_ticks % 30 == 0) { OffTimeTick(); TestQsosTick(); }
        if (_ticks % 5 == 0 && _rtty != null)
        {
            try
            {
                var st = _rtty.Status;
                var e = _rtty;
                double afc = e != null ? AfcAudio(e, st) : 0, ctr = e != null ? (e.MarkHz + e.SpaceHz) / 2 + afc : 0;
                _w.Digital.SetStatus($"RTTY {_s.RttyShift} Hz · centro {ctr:0} Hz" + (Math.Abs(afc) >= 1 ? $" (AFC {afc:+0;-0} Hz)" : "") + $" · SNR {st.SnrDb:0} dB" + (st.Acquired && st.SnrDb >= 6 ? " · agganciato" : " · in ricerca") + (st.Reversed ? " · invertito" : "") + (e?.MutedTone is RttyTone.Mark ? " · mark escluso" : e?.MutedTone is RttyTone.Space ? " · space escluso" : ""));
            }
            catch { }
        }
        if (_ticks % 5 == 0 && _cwRx != null)
        {
            try { _w.Digital.SetStatus(CwStatus() + SdrStatus() + AudioSkimmerStatus); } catch { }
        }
        if (_ticks % 600 == 0) _w.BackupLog();
    }

    ContestCategory Category()
    {
        // "SINGLE-OP ALL HIGH" (operatore, banda, potenza) + modo/assistenza dal resto
        var c = ContestCategory.Parse(_s.Category);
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
            var log = s.Log.OrderBy(q => q.TimeUtc).ToList();
            var own = LogOwner(s);
            var name = LogNames.Export(own.Call, own.Locator, s.Def.Id, log.FirstOrDefault()?.TimeUtc ?? DateTime.UtcNow);
            switch (kind)
            {
                case "cabrillo" when s.Def.IsStationLog: _w.Toast("Il log di stazione non è un contest: esportalo in ADIF"); break;
                case "cabrillo": _w.ShowCabrillo(); break;   // controlli, categoria e punteggio prima del «Salva con nome»
                case "adif":
                    await SaveText($"{name}.adi", "ADIF", "*.adi", AdifWriter.Write(_s.Station, s.AdifOptions(Version), log));
                    break;
                case "csv":
                    await SaveText($"{name}.csv", "CSV", "*.csv", CsvWriter.Write(log, stationOf: s.Engine.Group == null ? null : s.Engine.OperatorOf));
                    break;
                case "qsl":
                    await SaveText($"{name}_QSL.csv", "Etichette QSL (CSV)", "*.csv", QslLabelWriter.WriteCsv(log, new QslLabelOptions { StationOf = s.Engine.Group == null ? null : s.Engine.OperatorOf }));
                    break;
                case "edi":
                {
                    var packs = BuildEdiPackages();
                    if (packs.Sum(p => p.Files.Count) == 0) { _w.Toast("Nessun QSO da esportare"); return; }
                    var folders = await _w.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Lang.T("Cartella per i file EDI (uno per banda)") });
                    var dir = folders.FirstOrDefault()?.TryGetLocalPath();
                    if (dir == null) return;
                    foreach (var p in packs) foreach (var (band, text) in p.Files) await WriteEdiAsync(dir, p.FileNames[band], text);
                    _w.Toast($"Scritti {packs.Sum(p => p.Files.Count)} file EDI{(packs.Count > 1 ? $" di {packs.Count} operatori" : "")} in {dir}");
                    break;
                }
                case "summary":
                    await SaveText($"{name}_riepilogo.txt", "Testo", "*.txt", Summary(s));
                    break;
            }
        }
        catch (Exception ex) { Diagnostics.Write("Esportazione", ex); _w.Toast("Esportazione non riuscita: " + ErrorText.Of(ex)); }
    }

    /// <summary>LOCATION del Cabrillo: stato/sezione per USA e Canada, «DX» per tutti gli altri (regole CQ e ARRL).</summary>
    string CabrilloLocation()
    {
        var id = _w.Session?.Def.Cabrillo ?? "";
        if (id is "ARI-SEZ" or "ARI-40-80") return _s.Station.AriAsc.Length > 0 ? _s.Station.AriAsc : "NM";   // regolamento ARI: codice ASC o NM
        var mp = _w.Cty?.Lookup(_s.Station.Call)?.Entity.MainPrefix ?? "";
        bool wve = mp is "K" or "VE" or "KL" or "KH6";
        if (id == "TA-WW-DX" && (mp is "TA" or "TA1")) return "TA";
        return wve ? _s.Station.Section : "DX";
    }

    internal static string Version => typeof(AppServices).Assembly.GetName().Version?.ToString(3) ?? "0.1";

    string Summary(ContestSession s)
    {
        var r = s.Score;
        var sb = new StringBuilder();
        sb.AppendLine($"{s.Def.Name} — {_s.Station.Call} — {_s.Station.Locator}");
        sb.AppendLine($"Categoria: {_s.Category}");
        sb.AppendLine();
        sb.AppendLine("Banda      QSO   Punti   Molt.");
        foreach (var b in r.ByBand) sb.AppendLine($"{b.Band,-8} {b.Qsos,5} {b.Points,7} {b.Mults.Values.Sum(),7}");
        sb.AppendLine();
        sb.AppendLine($"QSO validi {r.Qsos}  doppi {r.Dupes}  QTC {r.Qtcs}");
        sb.AppendLine($"Punti {r.Points:N0}  Moltiplicatori {r.Mults:0.#}");
        foreach (var (k, v) in r.MultsById) sb.AppendLine($"  {k}: {v}");
        if (YaContest.Core.Contest.OwnCalls.Share(s.Engine, s.Log, _s.Station.Call).Left is { Length: > 0 } left) sb.AppendLine(left);
        if (r.OdxKm > 0) sb.AppendLine($"ODX {r.OdxCall} {r.OdxKm} km");
        if (_s.CategoryCheck && !s.Def.IsStationLog && CategoryReportFor(s) is { Current.Outside: > 0 } cr)
        {
            sb.AppendLine($"Punteggio dichiarato ({cr.Current.Label}): {cr.Current.Score:N0}   {cr.Current.Qsos} QSO, punti {cr.Current.Points:N0}, moltiplicatori {cr.Current.Mults:0.#}");
            sb.AppendLine($"Tutto il log, con i QSO fuori categoria: {r.Score:N0}   ({r.Formula})");
        }
        else sb.AppendLine($"Punteggio dichiarato: {r.Score:N0}   ({r.Formula})");
        if (s.OverlayScore(RulesCategory(s)) is { } ov) sb.AppendLine(ov.Text());
        sb.AppendLine();
        sb.AppendLine($"Creato con YA-CONTEST {Version} — {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
        return sb.ToString();
    }

    /// <summary>
    /// File di diagnosi da mandare a chi sviluppa, solo se l'utente lo vuole: errori registrati, informazioni sul
    /// sistema e impostazioni senza password né chiavi. Niente parte da solo: lo zip si salva dove sceglie l'utente.
    /// </summary>
    public async Task CreateDiagnosticReportAsync()
    {
        var f = await _w.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = Lang.T("Salva il file di diagnosi"), SuggestedFileName = $"YA-CONTEST-diagnosi-{DateTime.UtcNow:yyyyMMdd-HHmm}.zip", ShowOverwritePrompt = true,
            FileTypeChoices = new[] { new FilePickerFileType("Zip") { Patterns = new[] { "*.zip" } } },
        });
        var path = f?.TryGetLocalPath();
        if (path == null) return;
        try
        {
            var info = new StringBuilder();
            void L(string k, Func<object?> v) { try { info.AppendLine($"{k}: {v()}"); } catch (Exception ex) { info.AppendLine($"{k}: ({ex.Message})"); } }
            L("YA-CONTEST", () => Version);
            L("Data (UTC)", () => DateTime.UtcNow.ToString("u"));
            L("Sistema", () => System.Runtime.InteropServices.RuntimeInformation.OSDescription);
            L("Architettura", () => System.Runtime.InteropServices.RuntimeInformation.OSArchitecture + " / processo " + System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture);
            L(".NET", () => System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription);
            L("Processori", () => Environment.ProcessorCount);
            L("AVX2", () => System.Runtime.Intrinsics.X86.Avx2.IsSupported);
            L("Memoria del processo (MB)", () => Environment.WorkingSet / 1048576);
            L("Disegno", () => _s.RenderMode);
            L("Audio", () => RttyEngine.AudioBackend);
            L("DeepRTTY", () => RttyEngine.DeepAvailable);
            L("DeepCW", () => CwAudioDecoder.DeepAvailable ? "sì" : CwAudioDecoder.DeepUnavailableReason);
            L("Contest", () => _w.Session?.Def.Id ?? "(nessuno)");
            L("QSO nel log", () => _w.Session?.Log.Count ?? 0);
            L("Banche dati", () => DataStatus);
            L("Radio", () => $"{_s.RigType} {RigName(_s.HamlibModel)} (modello Hamlib {_s.HamlibModel}) {_s.RigPort} {_s.RigBaud} baud, PTT {_s.PttMethod}, CW {_s.CwKeyer}");
            using var zip = System.IO.Compression.ZipFile.Open(path, System.IO.Compression.ZipArchiveMode.Create);
            void Add(string name, string text)
            {
                var e = zip.CreateEntry(name);
                using var w = new StreamWriter(e.Open(), new UTF8Encoding(false));
                w.Write(text);
            }
            Add("sistema.txt", info.ToString());
            foreach (var (name, text) in await Task.Run(() => Diagnostics.LogsForReport().ToList())) Add(name, text);
            // impostazioni senza segreti: password, chiavi API, e-mail
            var node = System.Text.Json.Nodes.JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(_s)) as System.Text.Json.Nodes.JsonObject;
            if (node != null)
            {
                Redact(node);
                Add("impostazioni-senza-password.json", Diagnostics.Detail.Scrub(node.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true })));
            }
            _w.Toast("File di diagnosi salvato: " + path);
        }
        catch (Exception ex) { Diagnostics.Write("Diagnosi", ex); _w.Toast("File di diagnosi non creato: " + ex.Message); }
    }

    /// <summary>Toglie da un JSON (anche annidato) password, chiavi, e-mail, utenti e indirizzi.</summary>
    public static void Redact(System.Text.Json.Nodes.JsonNode? n)
    {
        if (n is System.Text.Json.Nodes.JsonObject o)
        {
            foreach (var k in o.Select(kv => kv.Key).ToList())
            {
                if (YaContest.Core.Diag.DetailLog.IsPrivateName(k) || k.Contains("Address", StringComparison.OrdinalIgnoreCase))
                    o[k] = o[k] is null ? null : "(tolto)";
                else Redact(o[k]);
            }
        }
        else if (n is System.Text.Json.Nodes.JsonArray a) foreach (var x in a) Redact(x);
    }

    async Task<bool> SaveText(string suggested, string typeName, string patterns, string text, IStorageProvider? from = null)
    {
        var f = await (from ?? _w.StorageProvider).SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = Lang.T("Salva " + typeName), SuggestedFileName = suggested, ShowOverwritePrompt = true,
            FileTypeChoices = new[] { new FilePickerFileType(Lang.T(typeName)) { Patterns = patterns.Split(';') } },
        });
        var path = f?.TryGetLocalPath();
        if (path == null) return false;
        await File.WriteAllTextAsync(path, text, new UTF8Encoding(false));
        _w.Toast("Salvato " + path);
        return true;
    }

    // ================================================================== importazioni
    public async Task ImportAsync()
    {
        var s = _w.Session;
        if (s == null) return;
        var files = await _w.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = Lang.T("Importa log Cabrillo, ADIF o EDI nel contest aperto"), AllowMultiple = true,   // gli EDI sono uno per banda
            FileTypeFilter = new[] { new FilePickerFileType("Cabrillo / ADIF / EDI") { Patterns = new[] { "*.log", "*.cbr", "*.txt", "*.adi", "*.adif", "*.edi", "*.EDI" } } },
        });
        foreach (var f in files) if (f.TryGetLocalPath() is { } path) await ImportFileAsync(path);
    }

    /// <summary>Importa un log Cabrillo (QSO e, nel WAE, QTC) o ADIF nel contest aperto; quello che c'è già non si ripete.</summary>
    public async Task ImportFileAsync(string path)
    {
        var s = _w.Session;
        if (s == null || _w.Refused()) return;
        try
        {
            var text = await File.ReadAllTextAsync(path);
            if (YaContest.Core.Data.EdiImport.IsEdi(text)) { await ImportEdiAsync(s, await File.ReadAllTextAsync(path, Encoding.Latin1), Path.GetFileName(path)); return; }
            List<Qso> qsos; List<Qtc> qtcs = new(); var fileCall = "";
            if (path.EndsWith(".adi", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".adif", StringComparison.OrdinalIgnoreCase) || text.Contains("<EOR>", StringComparison.OrdinalIgnoreCase))
                qsos = AdifReader.Parse(text, s.Def.IsStationLog);
            else
            {
                var cab = CabrilloReader.Parse(text);
                qsos = cab.Qsos; qtcs = cab.Qtcs; fileCall = cab.Callsign;
                if (cab.Callsign.Length == 0) foreach (var t in qtcs) t.Sent = t.SenderCall.Equals(s.Me.Call, StringComparison.OrdinalIgnoreCase);
            }
            if (s.OwnCalls != null && !await SignImportAsync(s, qsos, fileCall, Path.GetFileName(path))) return;
            var add = YaContest.Core.Data.ImportMatch.NotYetIn(s.Log, qsos, s.OperatorKey());
            s.AddRange(add);
            // le altre postazioni li ricevono subito, come quelli registrati a mano
            foreach (var q in add) try { _link?.PublishAdd(q); } catch (Exception ex) { Diagnostics.Write("Multi-op", ex); break; }
            var msg = $"Importati {add.Count} QSO ({qsos.Count - add.Count} già presenti)";
            if (qtcs.Count > 0 && s.Def.Qtc?.Enabled == true)
            {
                var addT = YaContest.Core.Contest.QtcRules.NotYetIn(s.Qtcs, qtcs);
                s.AddQtcs(addT);
                msg += $" e {addT.Count} QTC ({qtcs.Count - addT.Count} già presenti)";
            }
            else if (qtcs.Count > 0) msg += $" · {qtcs.Count} QTC lasciati fuori: questo contest non ne ha";
            _w.Toast(msg);
        }
        catch (Exception ex) { Diagnostics.Write("Importazione", ex); _w.Toast("Importazione non riuscita: " + ErrorText.Of(ex)); }
    }

    /// <summary>Importa un file di macro N1MM (.mc): tasti F1–F12 delle sezioni RUN e S&amp;P, convertiti nelle nostre variabili.</summary>
    public async Task ImportMacrosAsync()
    {
        var files = await _w.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = Lang.T("Importa macro N1MM (.mc)"), AllowMultiple = true,
            FileTypeFilter = new[] { new FilePickerFileType("Macro N1MM") { Patterns = new[] { "*.mc" } } },
        });
        var done = new List<string>();
        foreach (var f in files)
        {
            var path = f.TryGetLocalPath();
            if (path == null) continue;
            try { done.Add(MacroImport.Apply(_s, path)); }
            catch (Exception ex) { Diagnostics.Write("Macro " + path, ex); _w.Toast("Macro non lette: " + ErrorText.Of(ex)); }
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
            Title = Lang.T("Importa definizione contest N1MM (.udc)"),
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
        catch (Exception ex) { Diagnostics.Write("Importazione UDC", ex); _w.Toast("UDC non letto: " + ErrorText.Of(ex)); }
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
    public int Weight { get; set; } = 50;
    public string Name => "CW audio";
    public int Wpm => _wpm;
    public bool IsSending { get; private set; }
    public double ToneHz { get; set; } = 700;
    public event Action<char>? Echo;
    public event Action<bool>? SendingChanged;

    public void SetSpeed(int wpm) => _wpm = Math.Clamp(wpm, 5, 60);

    /// <summary>Accordatura: nota continua al pitch del CW (la radio resta in SSB, dove passa l'audio).</summary>
    public async Task<bool> TuneAsync(TimeSpan duration, CancellationToken ct)
    {
        const int rate = 48000;
        var samples = AppServices.Tone(ToneHz, duration.TotalSeconds, rate);
        IsSending = true; SendingChanged?.Invoke(true);
        try
        {
            _ptt?.On();
            RttyEngine.Play(samples, rate, _device);
            await Task.Delay(80, CancellationToken.None).ConfigureAwait(false);
            while (RttyEngine.IsPlaying && !ct.IsCancellationRequested) await Task.Delay(20, CancellationToken.None).ConfigureAwait(false);
            if (ct.IsCancellationRequested) { try { RttyEngine.StopPlaying(); } catch { } }
            return true;
        }
        finally { try { _ptt?.Off(); } catch { try { _ptt?.ForceOff(); } catch { } } IsSending = false; SendingChanged?.Invoke(false); }
    }

    public async Task<bool> SendAsync(string text)
    {
        const int rate = 48000;
        var els = new CwTiming(_wpm, Weight).Build(text);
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
