// YA-CONTEST — GPL-3.0-or-later
// Lato modulo del collegamento locale con YA-CONTEST (vedi YaContest.Core.Net.VhfLink): riceve log, banda e
// nominativo cercato; manda "metti nel campo", "gira il rotore", le frequenze annunciate nella chat ON4KST e gli avvisi.
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using YaContest.Core.Net;

namespace YaContest.Vhf;

public sealed class MainLink : IDisposable
{
    readonly int _port;
    TcpClient? _tcp; StreamWriter? _w;
    readonly CancellationTokenSource _cts = new();
    readonly object _lock = new();
    // nominativo → bande lavorate (senza i doppi)
    readonly Dictionary<string, HashSet<string>> _worked = new(StringComparer.OrdinalIgnoreCase);
    // banda → quadrati (4 caratteri) già collegati
    readonly Dictionary<string, HashSet<string>> _squares = new(StringComparer.OrdinalIgnoreCase);
    // spot del cluster da 50 MHz in su (ultima ora), per nominativo
    readonly Dictionary<string, LinkSpot> _spots = new(StringComparer.OrdinalIgnoreCase);

    public VhfLinkHello Hello { get; private set; } = new();
    public string Band { get; private set; } = "";
    public string DxCall { get; private set; } = "";
    /// <summary>Azimut del rotore detto da YA-CONTEST (null = nessun rotore o principale più vecchio).</summary>
    public double? RotorAz { get; private set; }
    /// <summary>Cambio dell'azimut del rotore.</summary>
    public event Action<double>? RotorChanged;
    /// <summary>L'operatore ha comandato o fermato il rotore dal principale, o il rotore si è fermato per sicurezza.</summary>
    public event Action? RotorHand;
    public bool Connected => _tcp?.Connected == true;
    public event Action? Changed;
    public event Action? Lost;
    /// <summary>YA-CONTEST si aggiorna e chiede di chiudersi al modulo che ha aperto lui.</summary>
    public event Action? Quit;
    /// <summary>YA-CONTEST chiede la procedura guidata: nome della pagina, vuoto = da dov'era rimasta.</summary>
    public event Action<string>? GuideAsked;
    /// <summary>QSO registrato nel principale (nominativo, banda): chiude gli sked con quella stazione.</summary>
    public event Action<string, string>? QsoLogged;
    /// <summary>Log cambiato in altro modo (correzioni, cancellazioni, altre postazioni): coppie nominativo e banda aggiunte e tolte.</summary>
    public event Action<List<(string Call, string Band)>, List<(string Call, string Band)>>? LogChanged;
    /// <summary>Risposta data nel principale a un avviso.</summary>
    public event Action<VhfLinkAlertDone>? AlertDone;
    /// <summary>Perché un comando non è stato eseguito (si trasmette, QSO non registrato).</summary>
    public event Action<string>? Notice;

    // ---- panadapter nel modulo (vedi YaContest.Core.Net/VhfLinkPan.cs); eventi sul thread di rete ----
    /// <summary>Ultimo stato della radio dal principale (null finché non arriva: principale vecchio).</summary>
    public VhfLinkRig? Rig { get; private set; }
    /// <summary>Etichette del panadapter (cluster, chat ON4KST, skimmer) con lo stato sul log.</summary>
    public VhfLinkPanSpots PanSpots { get; private set; } = new();
    public event Action<VhfLinkRig>? RigChanged;
    public event Action<VhfLinkSdrGrant>? SdrGrant;
    public event Action<string>? SdrRevoke;
    public event Action? PanSpotsChanged;
    /// <summary>Messaggi letti altrove (tipo, riga), sul thread di rete.</summary>
    public event Action<string, string>? Other;

    public MainLink(int port = 0) { Lost += () => VhfLog.Write(YaContest.Core.Diag.LogTopic.Net, "Programma principale", "collegamento perso"); _port = port > 0 ? port : VhfLinkServer.Port; }

    /// <summary>True se YA-CONTEST risponde sulla porta del collegamento (cioè è avviato).</summary>
    public static async Task<bool> MainRunningAsync(int port = 0, int timeoutMs = 1500)
    {
        if (port <= 0) port = VhfLinkServer.Port;
        try { using var c = new TcpClient(); using var cts = new CancellationTokenSource(timeoutMs); await c.ConnectAsync("127.0.0.1", port, cts.Token); return true; }
        catch { return false; }
    }

    public async Task<bool> ConnectAsync()
    {
        try
        {
            try { _tcp?.Dispose(); } catch { }   // ricollegamento
            _tcp = new TcpClient();
            using (var cts = new CancellationTokenSource(3000)) await _tcp.ConnectAsync("127.0.0.1", _port, cts.Token);
            _w = new StreamWriter(_tcp.GetStream(), new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" };
            _ = ReadLoop(new StreamReader(_tcp.GetStream(), Encoding.UTF8));
            return true;
        }
        catch { return false; }
    }

    async Task ReadLoop(StreamReader r)
    {
        try
        {
            while (!_cts.IsCancellationRequested)
            {
                var line = await r.ReadLineAsync().WaitAsync(_cts.Token);
                if (line == null) break;
                try { Handle(line); } catch (JsonException) { }
            }
        }
        catch { }
        if (!_cts.IsCancellationRequested) Lost?.Invoke();
    }

    internal void Handle(string line)
    {
        using var doc = JsonDocument.Parse(line);
        var e = doc.RootElement;
        var t = e.TryGetProperty("t", out var tt) ? tt.GetString() : null;
        string S(string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
        switch (t)
        {
            case "hello":
                var h = JsonSerializer.Deserialize<VhfLinkHello>(line) ?? new();
                lock (_lock)
                {
                    Hello = h; Band = h.Band;
                    RotorAz = h.RotorAz;
                    Rebuild(h.Qsos);
                }
                break;
            case "qsos" when VhfLinkMsg.Parse<VhfLinkQsos>(line) is { } all:
                List<(string, string)> was, now;
                lock (_lock) { was = Pairs(); Rebuild(all.Qsos); now = Pairs(); }
                LogChanged?.Invoke(now.Except(was).ToList(), was.Except(now).ToList());
                break;
            case "alert": if (VhfLinkMsg.Parse<VhfLinkAlertDone>(line) is { } done) AlertDone?.Invoke(done); return;
            case "notice": Notice?.Invoke(S("text")); return;
            case "qso": lock (_lock) Add(S("call"), S("band"), S("loc")); QsoLogged?.Invoke(S("call"), S("band")); break;
            case "rotaz" when e.TryGetProperty("az", out var az) && az.TryGetDouble(out var a): RotorAz = a; RotorChanged?.Invoke(a); return;
            case "rotaznone": RotorAz = null; RotorChanged?.Invoke(double.NaN); return;
            case "rotorhand": RotorHand?.Invoke(); return;
            case "quit": Quit?.Invoke(); return;
            case "guide": GuideAsked?.Invoke(S("page")); return;
            case "moon": MoonOn = e.TryGetProperty("on", out var mo) && mo.ValueKind == JsonValueKind.True; MoonWaiting = e.TryGetProperty("waiting", out var mw) && mw.ValueKind == JsonValueKind.True; MoonChanged?.Invoke(); return;
            case "spot":
                var sp = new LinkSpot(S("call").ToUpperInvariant(), S("loc").ToUpperInvariant(), e.TryGetProperty("freqKHz", out var fk) && fk.TryGetDouble(out var f) ? f : 0,
                    e.TryGetProperty("time", out var tm) && tm.TryGetDateTime(out var dt) ? dt.ToUniversalTime() : DateTime.UtcNow);
                if (sp.Call.Length < 3) return;
                lock (_lock)
                {
                    // un locatore già noto da uno spot precedente resta anche se il nuovo commento non lo ripete
                    if (sp.Loc.Length == 0 && _spots.TryGetValue(sp.Call, out var old)) sp = sp with { Loc = old.Loc };
                    _spots[sp.Call] = sp;
                    foreach (var k in _spots.Where(kv => DateTime.UtcNow - kv.Value.TimeUtc > TimeSpan.FromMinutes(60)).Select(kv => kv.Key).ToList()) _spots.Remove(k);
                }
                return;
            case "band": Band = S("band"); break;
            case "dx": DxCall = S("call"); break;
            case "rig": if (VhfLinkMsg.Parse<VhfLinkRig>(line) is { } rig) { Rig = rig; RigChanged?.Invoke(rig); } return;
            case "sdrgrant": if (VhfLinkMsg.Parse<VhfLinkSdrGrant>(line) is { } g) SdrGrant?.Invoke(g); return;
            case "sdrrevoke": SdrRevoke?.Invoke(S("reason")); return;
            case "panspots": if (VhfLinkMsg.Parse<VhfLinkPanSpots>(line) is { } ps) { PanSpots = ps; PanSpotsChanged?.Invoke(); } return;
            default: if (t != null) Other?.Invoke(t, line); return;   // rotore e CQ: Tools/RotorLink.cs
        }
        Changed?.Invoke();
    }

    void Rebuild(List<VhfLinkQso> qsos)
    {
        _worked.Clear(); _squares.Clear();
        foreach (var q in qsos) Add(q.Call, q.Band, q.Loc);
    }

    List<(string Call, string Band)> Pairs() => _worked.SelectMany(kv => kv.Value.Select(b => (kv.Key, b))).ToList();

    void Add(string call, string band, string loc = "")
    {
        if (call.Length == 0) return;
        if (loc.Length >= 4 && YaContest.Core.Geo.Locator.IsValid(loc))
        {
            if (!_squares.TryGetValue(band, out var sq)) _squares[band] = sq = new(StringComparer.OrdinalIgnoreCase);
            sq.Add(loc[..4].ToUpperInvariant());
        }
        var key = Base(call);
        if (!_worked.TryGetValue(key, out var s)) _worked[key] = s = new(StringComparer.OrdinalIgnoreCase);
        s.Add(band);
    }

    /// <summary>Nominativo senza /P, /M e simili, per confrontare l'utente della chat con il log.</summary>
    public static string Base(string call)
    {
        var parts = call.ToUpperInvariant().Split('/');
        return parts.OrderByDescending(p => p.Length).First();
    }

    /// <summary>Già collegato sulla banda indicata (o su quella attuale).</summary>
    public bool Worked(string call, string? band = null)
    {
        lock (_lock) return _worked.TryGetValue(Base(call), out var s) && s.Contains(band ?? Band);
    }

    public IReadOnlyCollection<string> WorkedBands(string call)
    {
        lock (_lock) return _worked.TryGetValue(Base(call), out var s) ? s.ToList() : Array.Empty<string>();
    }

    /// <summary>Quadrati (4 caratteri) già collegati sulla banda.</summary>
    public HashSet<string> WorkedSquares(string band)
    {
        lock (_lock) return _squares.TryGetValue(band, out var s) ? new HashSet<string>(s, StringComparer.OrdinalIgnoreCase) : new(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Spot del cluster dell'ultima ora (da 50 MHz in su).</summary>
    public List<LinkSpot> Spots { get { lock (_lock) return _spots.Values.ToList(); } }

    internal void Send(object o) { try { lock (_lock) _w?.WriteLine(JsonSerializer.Serialize(o, o.GetType())); } catch { } }
    public void PutCall(string call, string loc) => Send(new { t = "call", call, loc });
    /// <param name="tour">Tappa del giro d'ascolto, non un clic: YA-CONTEST la lascia cadere se intanto l'antenna è stata fermata.</param>
    /// <param name="step">Tappa chiesta con un clic (Avvia, Riprendi, Salta): si esegue sempre, ma non ferma la rotazione automatica come un comando a mano.</param>
    public void Rotor(double az, bool tour = false, bool step = false) => Send(new { t = "rotor", az, tour, step });
    /// <summary>Passo di pochi gradi: + orario, − antiorario.</summary>
    public void RotorStep(int deg) => Send(new { t = "rotorstep", deg });
    public void Moon(bool on) => Send(new { t = "moon", on });
    public bool MoonOn { get; private set; }
    public bool MoonWaiting { get; private set; }
    public event Action? MoonChanged;
    public void RotorStop() => Send(new { t = "rotorstop" });
    /// <summary>Giro libero: +1 orario, −1 antiorario, fino allo STOP.</summary>
    public void RotorFree(int dir) => Send(new { t = "rotorfree", dir });
    /// <summary>Direzione consigliata, per il pannello dei rotori del principale (null = nessun consiglio).</summary>
    public void Advice(int? az, int count) => Send(new { t = "aim", az = az ?? -1, count });
    /// <summary>Frequenza annunciata nella chat (per il panadapter del principale).</summary>
    public void KstFreq(VhfLinkKstSpot s) => Send(s);
    /// <summary>Vai allo sked: QSY, modo, nominativo e locatore nel campo, rotore.</summary>
    public void SkedGo(VhfLinkSkedGo g) => Send(g);
    /// <summary>Avvisi aperti, da mostrare anche nel principale.</summary>
    public void Alerts(VhfLinkAlerts a) => Send(a);
    /// <summary>Il panadapter del modulo vuole l'SDR (il principale chiude il suo e risponde sdrgrant).</summary>
    public void ClaimSdr(string source) => Send(new VhfLinkSdrClaim { Source = source });
    public void ReleaseSdr() => Send(new { t = "sdrrelease" });
    public void Qsy(double rfKHz) => Send(new VhfLinkFreq { T = "qsy", FreqKHz = rfKHz });
    public void SplitTx(double rfKHz) => Send(new VhfLinkFreq { T = "splittx", FreqKHz = rfKHz });
    public void SplitOff() => Send(new { t = "splitoff" });
    public void GoSpot(string call, double rfKHz, string source) => Send(new VhfLinkGoSpot { Call = call, FreqKHz = rfKHz, Source = source });
    public void SkimSpot(VhfLinkSkimSpot s) => Send(s);
    public void SsbHeard(VhfLinkSsb s) => Send(s);
    public void OpenSettings(string page) => Send(new VhfLinkOpenSettings { Page = page });

    public void Dispose() { _cts.Cancel(); try { _tcp?.Dispose(); } catch { } }
}

/// <summary>Spot del cluster ricevuto da YA-CONTEST.</summary>
public sealed record LinkSpot(string Call, string Loc, double FreqKHz, DateTime TimeUtc);
