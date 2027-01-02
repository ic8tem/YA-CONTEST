// YA-CONTEST — GPL-3.0-or-later
// Bandmap: spot dal cluster filtrati per i modi del contest, stato (doppio / molt. / nuovo) sempre ricalcolato sul log attuale.
using YaContest.Core.Contest;
using YaContest.Core.Diag;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.App;

public sealed partial class AppServices
{
    /// <summary>Vero se il cluster è collegato (per distinguere "nessuno spot" da "cluster non collegato").</summary>
    public bool ClusterConnected => _cluster?.IsConnected == true;
    public bool ClusterConfigured => _cluster != null;

    readonly HashSet<string> _assistWarned = new();

    /// <summary>
    /// Categoria NON-ASSISTED ma arrivano spot (cluster, RBN, skimmer): solo un avviso, una volta per fonte e per contest.
    /// Il regolamento di quasi tutti i contest considera «assistito» chi usa cluster, RBN o skimmer.
    /// </summary>
    void NoteAssistance(string source)
    {
        if (!string.Equals(YaContest.Core.Export.ContestCategory.Parse(_s.Category).Assisted, "NON-ASSISTED", StringComparison.OrdinalIgnoreCase)) return;
        if (_w.Session?.Def.Rules?.AssistanceFree == true) return;
        var key = (_w.Session?.Def.Id ?? "") + "|" + source;
        if (!_assistWarned.Add(key)) return;
        Ui(() => _w.Toast($"⚠ Categoria NON-ASSISTED ma {source} è attivo: per il regolamento è ASSISTED. Cambia la categoria (Impostazioni › Dati e categoria di questo contest) o spegni {source}."));
    }

    void AddSpot(Spot s)
    {
        NoteAssistance(s.IsRbn ? "l'RBN" : "il cluster");
        NoteSelfSpot(s); NoteHeard(s);
        var session = _w.Session;
        var band = Band.FromKHz(s.FreqKHz);
        if (DropFt8 && Ft8Spots.Is(s.FreqKHz, s.Mode, s.Comment))
        {
            _ft8Dropped++;
            if (Diagnostics.On(LogTopic.Spots)) Diagnostics.Trace(LogTopic.Spots, "Band map", $"{s.Call} {s.FreqKHz:0.0}: scartato, FT8/FT4 ({_ft8Dropped} in tutto)");
            return;
        }
        NoteOpening(s);
        bool beacon = BeaconSpots.Is(s.FreqKHz, s.Call, s.Comment, s.RbnType);
        // modulo VHF: spot da 50 MHz in su, con il locatore del commento («chi è nel mio fascio»); i beacon non si lavorano
        if (_vhf != null && !beacon && s.FreqKHz >= 50000 && _vhf.Clients > 0 && !SpotTooFar(new SpotItem(s.FreqKHz, s.Call, s.Spotter, s.Comment, s.TimeUtc, ""))) Safe(() => _vhf.SendSpot(s.Call, KstFreq.Locator(s.Comment), s.FreqKHz, s.TimeUtc));
        if (session != null && band != null && session.Def.Bands.Count > 0 && !session.Def.Bands.Contains(band.Name))
        {   // bande fuori dal contest
            if (Diagnostics.On(LogTopic.Spots)) Diagnostics.Trace(LogTopic.Spots, "Band map", $"{s.Call} {s.FreqKHz:0.0}: scartato, banda fuori dal contest");
            return;
        }
        var who = s.IsRbn ? $"RBN {s.Snr} dB {s.Wpm} wpm" : s.Spotter;
        var mode = ExplicitSpotMode(s);
        var item = new SpotItem(s.FreqKHz, s.Call, who, s.Comment, s.TimeUtc, mode, beacon ? SpotItem.ClusterBeacon : "");
        _splitHints.Note(s.Call, s.FreqKHz, s.Comment, SpotMode(item) == "PH", DateTime.UtcNow);
        if (session != null)
        {
            SpotExchange(item);   // legge subito il commento (IOTA, locatore, zona...): resta noto anche se uno spot dopo non lo ripete
            if (SpotAllowed(item)) { if (!beacon && !_w.BandHidden(band?.Name ?? "")) ToastOtherMode(item); }
            else if (Diagnostics.On(LogTopic.Spots)) Diagnostics.Trace(LogTopic.Spots, "Band map", $"{s.Call} {s.FreqKHz:0.0}: nascosto, modo {SpotMode(item)} fuori dal contest");
        }
        _w.SpotsPanel.Add(item);
    }

    /// <summary>Fonte di un segno messo da questo programma: stazione trovata girando il VFO e non ancora chiamata.</summary>
    internal const string LeftMark = "left";

    /// <summary>
    /// Segno tenue nella band map per una stazione lasciata senza chiamarla: non va al cluster; alle altre postazioni sì (<see cref="ShareSpot"/>).
    /// Falso se lì c'è già il suo spot (che resta com'è).
    /// </summary>
    public bool MarkLeft(string call, double khz, Mode mode)
    {
        if (Band.FromKHz(khz) is not { } band) return false;
        var now = DateTime.UtcNow;
        if (_w.SpotsPanel.Spots.Any(x => x.Source != LeftMark && x.Call == call && Math.Abs(x.FreqKHz - khz) < 1 && SpotFresh(x, now))) return false;
        _w.SpotsPanel.Remove(x => x.Source == LeftMark && x.Call == call && Band.FromKHz(x.FreqKHz)?.Name == band.Name);
        _w.SpotsPanel.Add(new SpotItem(Math.Round(khz, 2), call, "", "", now, NormalizeSpotMode(mode.ToString()), LeftMark));
        ShareSpot(call, Math.Round(khz, 2), NormalizeSpotMode(mode.ToString()), false);
        return true;
    }

    /// <summary>Modo dichiarato dallo spot (campo modo, commento, RBN = CW se non dice altro), "" se non si sa.</summary>
    static string ExplicitSpotMode(Spot s)
    {
        var m = NormalizeSpotMode(s.Mode);
        if (m.Length > 0) return m;
        if (Ft8Spots.ModeIn(s.Comment) is { Length: > 0 } ft) return ft;   // parola intera: FT8WW è un nominativo
        var c = " " + s.Comment.ToUpperInvariant() + " ";
        foreach (var (word, mode) in new[] { ("RTTY", "RTTY"), ("PSK", "PSK"), (" CW ", "CW"), ("SSB", "PH"), ("USB", "PH"), ("LSB", "PH"), (" FM ", "PH") })
            if (c.Contains(word)) return mode;
        return s.IsRbn ? "CW" : "";
    }

    static string NormalizeSpotMode(string m)
    {
        m = (m ?? "").Trim().ToUpperInvariant();
        if (m.Length == 0) return "";
        if (m.StartsWith("PSK")) return "PSK";
        return m switch
        {
            "CW" => "CW", "RTTY" or "RY" => "RTTY", "FT8" => "FT8", "FT4" => "FT4",
            "SSB" or "USB" or "LSB" or "AM" or "FM" or "PH" => "PH",
            _ => "DIGI",
        };
    }

    /// <summary>
    /// Modo dello spot: quello dichiarato, altrimenti dedotto dalla frequenza: "FT8" sulle frequenze standard, poi i limiti di
    /// <see cref="BandPlan"/>: "CW", "PH", "DG" (CW o digitali) in mezzo, "" se non si sa (VHF e oltre).
    /// </summary>
    public string SpotMode(SpotItem s)
    {
        if (s.Mode.Length > 0) return s.Mode;
        if (Ft8Spots.FrequencySaysFt8(s.FreqKHz)) return "FT8";
        var (cw, phone, digital) = PlanModes();
        return BandPlan.ModeAt(s.FreqKHz, cw, phone, digital);
    }

    ContestDefinition? _planDef;
    (bool Cw, bool Phone, bool Digital) _planModes = (true, true, true);

    /// <summary>CW, fonia e RTTY/digitali del contest aperto (tutti, senza contest).</summary>
    (bool Cw, bool Phone, bool Digital) PlanModes()
    {
        var def = _w.Session?.Def;
        if (ReferenceEquals(def, _planDef)) return _planModes;
        _planDef = def;
        if (def == null || def.Modes.Count == 0) return _planModes = (true, true, true);
        var m = def.Modes.Select(NormalizeSpotMode).ToHashSet();
        return _planModes = (m.Contains("CW"), m.Contains("PH"), m.Overlaps(new[] { "RTTY", "PSK", "DIGI" }));
    }

    /// <summary>Lo spot ha un modo del contest? (spot CW nascosti in un contest solo RTTY, ecc.)</summary>
    public bool SpotAllowed(SpotItem s)
    {
        if (DropFt8 && IsFt8(s)) return false;
        var def = _w.Session?.Def;
        if (def == null || def.Modes.Count == 0) return true;
        var modes = def.Modes.Select(m => NormalizeSpotMode(m)).ToHashSet();
        if (def.Modes.Any(m => m.Equals("DIGI", StringComparison.OrdinalIgnoreCase))) modes.UnionWith(new[] { "RTTY", "PSK", "DIGI" });
        bool digital = modes.Overlaps(new[] { "RTTY", "PSK", "DIGI" });
        return SpotMode(s) switch
        {
            "" => true,
            "DG" => modes.Contains("CW") || digital,
            "RTTY" or "PSK" or "DIGI" => digital,
            var m => modes.Contains(m),
        };
    }

    static Mode ModeForEvaluation(string spotMode, Mode current) => spotMode switch
    {
        "CW" => Mode.CW, "PH" => Mode.SSB, "RTTY" => Mode.RTTY, "PSK" => Mode.PSK, "FT8" => Mode.FT8, "FT4" => Mode.FT4,
        "DG" => current is Mode.SSB or Mode.FM or Mode.AM ? Mode.CW : current,
        _ => current,
    };

    /// <summary>Stato dello spot rispetto al log di adesso: "doppio", "molt." (un moltiplicatore nuovo), "molt.2" (due o più
    /// moltiplicatori diversi, es. paese e zona), "non collegabile" (vietato dal regolamento, in grigio), "nuovo" (o "" senza contest).</summary>
    public string SpotStatus(SpotItem s) => SpotStatus(s, out _);

    /// <summary>Come <see cref="SpotStatus(SpotItem)"/>, più il peso del moltiplicatore nuovo su quella banda («+4 molt.» nel
    /// WAE sugli 80 m; "" nei contest senza pesi per banda).</summary>
    public string SpotStatus(SpotItem s, out string weight) => SpotStatus(s, out weight, out _);

    // stato e scritte già calcolati: con l'RBN in banda ci sono centinaia di spot, e ogni calcolo guarda tutto il log
    readonly record struct LookState(ContestSession? Session, int Log, long Hints, Mode Mode);
    readonly SpotMemo<SpotItem, LookState, (string Status, string Weight, int? Points)> _spotStatus = new();
    readonly SpotMemo<SpotItem, LookState, (string? Bust, string Extra)> _spotTexts = new();
    ContestSession? _lookSession;
    int _lookLog;

    LookState Looks()
    {
        if (!ReferenceEquals(_lookSession, _w.Session))
        {
            _spotStatus.Clear(); _spotTexts.Clear();
            if ((_lookSession = _w.Session) is { } session) session.Changed += () => Interlocked.Increment(ref _lookLog);
        }
        return new(_lookSession, Volatile.Read(ref _lookLog), _hintGen, _w.CurrentMode);
    }

    /// <summary>
    /// Spot che passano i filtri. Rivalutare tutta la banda dopo un QSO può voler dire centinaia di calcoli: ogni volta se ne fanno per
    /// 40 ms al massimo, per gli altri vale l'ultimo stato noto (<paramref name="more"/>: c'è ancora da fare, si ridisegna fra poco).
    /// </summary>
    internal List<SpotItem> FilterSpots(List<SpotItem> spots, out bool more)
    {
        var visible = SpotVisibility(); var state = Looks(); var now = DateTime.UtcNow;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var res = new List<SpotItem>(); more = false;
        foreach (var s in spots)
        {
            bool known = _spotStatus.TryLast(s, state, now, out var v, out var fresh);
            if (!fresh && sw.ElapsedMilliseconds < 40) { v.Status = SpotStatus(s, out _, out v.Points); known = true; }
            else if (!fresh) more = true;
            if (known && visible(s, v.Status, v.Points)) res.Add(s);
        }
        return res;
    }

    /// <summary>È arrivato uno spot: si rivalutano quelli della stessa stazione, e se è già collegata la band map la segue.</summary>
    internal void NewSpot(SpotItem s)
    {
        _spotStatus.Forget(x => x.Call == s.Call); _spotTexts.Forget(x => x.Call == s.Call);
        NoteWorkedSpot(s);
    }

    /// <summary>Scritte dello spot per la band map: stato, nominativo probabile («forse …»), riferimento, peso e «UP 2».</summary>
    internal (string Status, string? Bust, string Extra) SpotText(SpotItem s)
    {
        if (s.IsPresence) return ("", null, s.Maybe.Length > 0 ? MaybeMark + s.Maybe + " · " + s.Comment : s.Comment);
        var st = SpotStatus(s, out var ex, out _);   // WAE: «+4 molt.» al posto di «molt.»
        var (bust, extra) = _spotTexts.Get(s, Looks(), DateTime.UtcNow, x => (BustedHint(x), SpotExtra(x)));
        if (extra.Length > 0) ex = ex.Length > 0 ? ex + " · " + extra : extra;
        if (SplitHintOf(s) is { } up) ex = ex.Length > 0 ? ex + " · " + up.Label : up.Label;   // «UP 2»: dove chiamarla
        return (st, st == "doppio" ? null : bust, ex);
    }

    // il segno di una stazione lasciata senza chiamarla resta mezz'ora, qualunque sia la scelta per gli spot
    TimeSpan SpotKeep(SpotItem s) => s.Source == LeftMark ? TimeSpan.FromMinutes(30) : SpotAge.Keep(s.IsSkimmer ? SpotSource.Skimmer : SourceOf(s), _s.SpotMinutesPeople, _s.SpotMinutesAuto);

    /// <summary>Lo spot non è ancora scaduto (Impostazioni › Rete › Band map).</summary>
    public bool SpotFresh(SpotItem s, DateTime now) => now - s.Time < SpotKeep(s);

    /// <summary>Quanto tenerlo in memoria: in VHF almeno un'ora, per l'elenco laterale del panadapter.</summary>
    internal TimeSpan SpotStays(SpotItem s) => SpotKeep(s) is var k && s.FreqKHz >= 50000 && k < TimeSpan.FromHours(1) ? TimeSpan.FromHours(1) : k;

    /// <summary>Come sopra, più i punti che varrebbe il QSO (null se non si sa: beacon, non collegabile, niente contest).</summary>
    public string SpotStatus(SpotItem s, out string weight, out int? points)
    {
        (var status, weight, points) = _spotStatus.Get(s, Looks(), DateTime.UtcNow, x => (EvaluateSpot(x, out var w, out var p), w, p));
        return status;
    }

    string EvaluateSpot(SpotItem s, out string weight, out int? points)
    {
        weight = ""; points = null;
        if (s.IsPresence) return "";
        if (s.IsBeacon) return "beacon";   // si ascolta, non si lavora: né nuovo né moltiplicatore
        var session = _w.Session;
        var band = Band.FromKHz(s.FreqKHz);
        if (session == null || band == null) return "";
        try
        {
            // scambio presunto: dal commento dello spot ("IOTA EU-123", locatore, zona...) e da quanto già si sa della stazione
            var q = new Qso { TimeUtc = DateTime.UtcNow, FreqKHz = s.FreqKHz, Band = band.Name, Mode = ModeForEvaluation(SpotMode(s), _w.CurrentMode), Call = s.Call, RcvdExch = SpotExchange(s) };
            // stazione che il regolamento non lascia collegare (ARRL DX da fuori W/VE: solo W/VE): in grigio, ma resta nella
            // band map e occupa la frequenza nel calcolo degli spazi liberi per il CQ
            if (session.Engine.ForbiddenReason(q) != null) return YaContest.Core.Contest.BandGaps.NotWorkable;
            var ev = session.Engine.Evaluate(q, session.Log);
            if (s.Source == LeftMark) return ev.IsDupe ? "doppio" : "";   // segno tenue: non si accende come moltiplicatore
            weight = session.Engine.MultWeightLabel(ev);
            points = ev.Points;
            return ev.IsDupe ? "doppio" : MainWindow.MultCount(ev) >= 2 ? "molt.2" : MainWindow.MultCount(ev) == 1 ? "molt." : "nuovo";
        }
        catch { return ""; }
    }

    readonly Dictionary<string, string?> _bustCache = new(StringComparer.OrdinalIgnoreCase);
    int _bustScpCount = -1;

    /// <summary>
    /// Spot probabilmente sbagliato ("busted", come N1MM): il nominativo non è nel MASTER.SCP né nel log, mentre uno
    /// a un carattere di distanza c'è. Si preferisce il candidato già nel log o spottato vicino (±1 kHz, 15 minuti);
    /// altrimenti solo se è uno. Restituisce il nominativo probabile, o null.
    /// </summary>
    public string? BustedHint(SpotItem s)
    {
        if (s.IsBeacon || s.Source == LeftMark) return null;
        // spot di uno skimmer segnato incerto dalla decodifica guidata: «?» con l'alternativa più probabile
        if (s.IsSkimmer && _skimUnsure.TryGetValue(s.Call, out var alt)) return alt;
        if (KnowsCall(s.Call) != false) return null;
        var session = _w.Session;
        if (session != null) lock (session.Log) if (session.Log.Any(q => string.Equals(q.Call, s.Call, StringComparison.OrdinalIgnoreCase))) return null;
        if (_bustScpCount != _scp.Count) { _bustCache.Clear(); _bustScpCount = _scp.Count; }
        List<string> cands;
        try { cands = _scp.NPlusOne(s.Call, SpotMode(s) is "PH" or "SSB" or "USB" or "LSB" or "FM" or "AM" ? "SSB" : "CW", 6).Select(c => c.Call).ToList(); } catch { return null; }
        if (cands.Count == 0) return null;
        var near = _w.SpotsPanel.Spots.Where(x => Math.Abs(x.FreqKHz - s.FreqKHz) <= 1 && (DateTime.UtcNow - x.Time).TotalMinutes < 15).Select(x => x.Call).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var inLog = session == null ? new HashSet<string>() : session.Log.Select(q => q.Call).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var best = cands.FirstOrDefault(c => near.Contains(c)) ?? cands.FirstOrDefault(c => inLog.Contains(c));
        if (best == null && _bustCache.TryGetValue(s.Call, out var cached)) return cached;
        best ??= cands.Count == 1 ? cands[0] : null;
        _bustCache[s.Call] = best;
        return best;
    }

    /// <summary>Lo spot per <see cref="OneSpot"/>; il segno di una stazione lasciata non sposta gli spot né viene spostato.</summary>
    internal SpotPlace SpotPlaceOf(SpotItem s) => new(s.FreqKHz, SpotMode(s), s.Time, s.IsSkimmer ? SpotSource.Skimmer : SourceOf(s), s.IsBeacon || s.Source == LeftMark, s.IsSkimmer && _skimUnsure.ContainsKey(s.Call));

    /// <summary>«forse PY2ABC»: il nominativo spottato è quasi di sicuro sbagliato.</summary>
    bool Suspect(SpotItem s) => _s.BandmapOneSpot && BustedHint(s) is { Length: > 0 };

    /// <summary>Ctrl+Su/Giù: spot precedente o successivo sulla banda, saltando doppi, spot «forse…» e modi fuori contest.</summary>
    public void NextSpot(int dir)
    {
        if (QsyBlockedByTx()) return;
        var band = _w.CurrentBand;
        var list = WithWorked(_w.SpotsPanel.Spots.Where(x => Band.FromKHz(x.FreqKHz)?.Name == band && SpotFresh(x, DateTime.UtcNow) && SpotAllowed(x) && x.Source != LeftMark), f => Band.FromKHz(f)?.Name == band)
            .Concat(SsbItems(band)).OrderBy(x => x.FreqKHz).ToList();
        if (list.Count == 0) { _w.Toast(ClusterConnected || list.Count < _w.SpotsPanel.Spots.Count ? "Nessuno spot su questa banda" : "Cluster non collegato (Impostazioni › Rete)"); return; }
        var f = _w.FreqKHz;
        var cand = dir > 0 ? list.Where(x => x.FreqKHz > f + 0.2) : list.Where(x => x.FreqKHz < f - 0.2).Reverse();
        var visible = SpotVisibility();   // i filtri della band map valgono anche qui
        var next = cand.FirstOrDefault(x => x.IsPresence ? x.Maybe.Length == 0 : SpotStatus(x, out _, out var pts) is var st && st is not ("doppio" or "beacon" or YaContest.Core.Contest.BandGaps.NotWorkable) && visible(x, st, pts) && !Suspect(x));
        if (next != null) GoToSpot(next);
        else _w.Toast(dir > 0 ? "Nessuno spot da lavorare più in alto" : "Nessuno spot da lavorare più in basso");
    }

    // ------------------------------------------------------------------ filtri della band map

    /// <summary>Filtri scelti nel menu «Filtri» della band map (salvati nelle impostazioni).</summary>
    public SpotFilter BandmapFilter() => new SpotFilter
    {
        HideDupes = _s.BandmapHideDupes, HideWorked = _s.BandmapHideWorked, OnlyMults = _s.BandmapOnlyMults, MinPoints = Math.Max(0, _s.BandmapMinPoints),
        MaxKm = _s.BandmapHideFar ? Math.Max(1, _s.BandmapFarKm) : 0,
    }.WithSources(SpotFilter.ParseSources(_s.BandmapHiddenSources));

    /// <summary>Fonte dello spot: altra postazione, skimmer di questo PC, RBN/skimmer del cluster, chat ON4KST o cluster.</summary>
    public static SpotSource SourceOf(SpotItem s) =>
        s.Source == SpotItem.Worked ? SpotSource.Log
        : s.IsFromNet ? SpotSource.Net
        : s.IsSkimmer ? SpotSource.Skimmer
        : s.Spotter.StartsWith("RBN", StringComparison.OrdinalIgnoreCase) ? SpotSource.Rbn
        : s.Spotter.StartsWith("ON4KST", StringComparison.OrdinalIgnoreCase) ? SpotSource.Kst
        : SpotSource.Cluster;

    static int ModeGroup(Mode m) => WorkedPositions.ModeGroup(m);

    // ------------------------------------------------------------------ stazioni collegate sulla loro frequenza

    readonly WorkedPositions _worked = new();
    string _workedLog = "";

    /// <summary>Le posizioni spostate dagli spot valgono per il log aperto: con un altro log si riparte.</summary>
    IReadOnlyList<Qso>? WorkedLog()
    {
        var session = _w.Session;
        if (session == null) return null;
        var id = session.FilePath;
        if (id != _workedLog) { _workedLog = id; _worked.Clear(); }
        lock (session.Log) return session.Mine.ToList();
    }

    /// <summary>
    /// Spot appena arrivato (cluster, RBN, skimmer): se la stazione è nel log e si è spostata, la band map la segue subito.
    /// Non contano i beacon, chi lo skimmer ha sentito rispondere a un altro e i nominativi letti con incertezza.
    /// </summary>
    internal void NoteWorkedSpot(SpotItem s)
    {
        if (s.IsBeacon || s.Source == LeftMark || s.HeardInQso || s.IsSkimmer && _skimUnsure.ContainsKey(s.Call) || !SpotAllowed(s)) return;
        MoveWorked(s);
    }

    void MoveWorked(SpotItem s)
    {
        var log = WorkedLog();
        if (log == null) return;
        var sm = SpotMode(s);
        // modo non dichiarato né deducibile: vale quello dell'ultimo QSO con la stazione in banda
        var last = log.Where(q => string.Equals(q.Call, s.Call, StringComparison.OrdinalIgnoreCase) && q.Band == Band.FromKHz(s.FreqKHz)?.Name).MaxBy(q => q.TimeUtc);
        if (last == null) return;
        var mode = ModeForEvaluation(sm, last.Mode);
        double off = mode == Mode.RTTY ? RttyDialOffsetKHz : 0;
        if (_worked.Spotted(log, s.Call, mode, Math.Round(s.FreqKHz + (s.IsSkimmer ? off : 0), 2), s.Time, s.IsSkimmer ? 0 : off))
            Diagnostics.Trace(LogTopic.Spots, "Band map", $"{s.Call} già collegata: spostata a {s.FreqKHz:0.0} kHz ({s.Spotter})");
    }

    List<WorkedPosition> WorkedNow() => WorkedLog() is { } log
        ? _worked.Current(log, _s.BandmapWorkedMinutes > 0 ? DateTime.UtcNow.AddMinutes(-_s.BandmapWorkedMinutes) : DateTime.MinValue) : new();

    static SpotItem WorkedItem(WorkedPosition p) => new(p.FreqKHz, p.Call, "log", "", p.Time, NormalizeSpotMode(p.Mode.ToString()), SpotItem.Worked);

    /// <summary>
    /// Spot con le stazioni collegate al loro posto: una sola etichetta per stazione, banda e modo, alla frequenza del QSO
    /// o dell'ultimo spot (spariscono gli spot delle frequenze lasciate). Con l'opzione spenta gli spot restano come sono.
    /// </summary>
    internal List<SpotItem> WithWorked(IEnumerable<SpotItem> spots, Func<double, bool> inRange)
    {
        var list = spots.ToList();
        if (!_s.BandmapShowWorked) return list;
        var worked = WorkedNow();
        if (worked.Count == 0) return list;
        var byCall = worked.ToLookup(p => p.Call + "|" + p.Band);
        list.RemoveAll(s => !s.IsBeacon && Band.FromKHz(s.FreqKHz) is { } b
            && byCall[s.Call.ToUpperInvariant() + "|" + b.Name].Any(p => ModeGroup(ModeForEvaluation(SpotMode(s), p.Mode)) == ModeGroup(p.Mode)));
        list.AddRange(worked.Where(p => inRange(p.FreqKHz)).Select(WorkedItem));
        return list;
    }

    /// <summary>«Togli…» dal menu del tasto destro: vale anche per le stazioni collegate (tornano con un QSO o uno spot nuovo).</summary>
    internal void HideWorked(Predicate<SpotItem> match)
    {
        _ssbMarks.Remove(m => match(SsbItem(m)));
        if (!_s.BandmapShowWorked) return;
        foreach (var p in WorkedNow().Where(p => match(WorkedItem(p)))) _worked.Hide(p);
    }

    /// <summary>
    /// Funzione (spot, stato, punti) → si vede? con i filtri di adesso; l'elenco dei già collegati (banda e modo) si legge
    /// dal log una volta sola. Senza filtri attivi lascia passare tutto. Gli spazi liberi per il CQ non la usano mai.
    /// </summary>
    public Func<SpotItem, string, int?, bool> SpotVisibility()
    {
        var f = BandmapFilter();
        if (!f.IsActive) return (_, _, _) => true;
        HashSet<string>? worked = null;
        var session = _w.Session;
        if (f.HideWorked && session != null)
            lock (session.Log)
                worked = session.Mine.Select(q => q.Call.ToUpperInvariant() + "|" + q.Band + "|" + ModeGroup(q.Mode)).ToHashSet();
        var cur = _w.CurrentMode;
        return (s, status, points) =>
        {
            if (s.Source == LeftMark) return true;   // l'ha lasciato l'operatore: i filtri sono per gli spot ricevuti
            bool w = worked != null && Band.FromKHz(s.FreqKHz) is { } b
                     && worked.Contains(s.Call.ToUpperInvariant() + "|" + b.Name + "|" + ModeGroup(ModeForEvaluation(SpotMode(s), cur)));
            return f.Passes(new SpotFacts(SourceOf(s), status == "doppio", w, status.StartsWith("molt"), points, s.IsBeacon, f.MaxKm > 0 ? SpotKm(s) : null));
        };
    }

    readonly Dictionary<string, (string Loc, DateTime At)> _farLoc = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Chilometri della stazione spottata da 50 MHz in su; null se non si sa, o se mi ha scritto in chat o ha uno sked (non si nasconde).</summary>
    double? SpotKm(SpotItem s)
    {
        if (s.FreqKHz < 50000 || s.Keep) return null;
        lock (_kstSpots) if (_kstSpots.Any(k => k.Keep && EntryLine.SameStation(k.Call, s.Call))) return null;
        var now = DateTime.UtcNow;
        if (!_farLoc.TryGetValue(s.Call, out var c) || now - c.At > TimeSpan.FromMinutes(5))
        {
            if (_farLoc.Count > 2000) _farLoc.Clear();
            _farLoc[s.Call] = c = (KnownLocator(s.Call) ?? "", now);
        }
        var kst = s.Spotter.StartsWith("ON4KST ", StringComparison.Ordinal) ? s.Spotter[7..] : "";   // locatore dell'elenco utenti della chat
        return SpotDistance.Km(s.FreqKHz, _s.Station.Locator, kst.Length > 0 ? kst : c.Loc, s.Comment);
    }

    /// <summary>Nascosto da «Nascondi oltre N km» (anche dagli elenchi che gli altri filtri non toccano).</summary>
    bool SpotTooFar(SpotItem s) => _s.BandmapHideFar && BandmapFilter().TooFar(SourceOf(s), SpotKm(s));

    /// <summary>
    /// Lo skimmer RTTY dà la frequenza del mark. In FSK la radio mostra quella; in AFSK mostra la portante soppressa, che
    /// in LSB sta sopra il mark di quanto è alto il tono (2125 Hz).
    /// </summary>
    double RttyDialOffsetKHz => _rig?.RawMode is "LSB" or "PKTLSB" ? _s.RttyMark / 1000.0 : 0;

    /// <summary>Modo in cui mettere la radio per questo spot; null = resta com'è (non è chiaro, o il contest non lo prevede).</summary>
    Mode? SpotRadioMode(SpotItem s) => !_s.SpotSetsMode ? null
        : BandPlan.RadioMode(s.Mode, s.FreqKHz, _w.Session == null ? null : _w.ContestModes(), _w.CurrentMode);

    /// <summary>
    /// Split e RIT spenti, poi frequenza e, se serve, modo insieme: doppio, moltiplicatore e rapporto (599/59) si calcolano già nel modo nuovo. Alla radio va
    /// prima la frequenza: da lì dipende la banda laterale.
    /// </summary>
    /// <returns>Falso: la radio non ci può andare. Non è cambiato niente, e chi chiama si ferma lì.</returns>
    bool TuneSpot(double khz, Mode? mode)
    {
        if (!FreqPossible(khz)) return false;
        SplitRitOff();
        if (mode is { } m) { Remember(_w.FreqKHz); _w.SetRadio(khz, m); }
        SetFrequency(khz, splitDone: true);
        if (mode is { } m2) SetMode(m2);
        return true;
    }

    /// <summary>Clic su uno spot (o Ctrl+Su/Giù): QSY, modo dello spot se è chiaro, nominativo nel campo e S&amp;P, come N1MM.</summary>
    public void GoToSpot(SpotItem s)
    {
        if (_w.PaperBlocks() || QsyBlockedByTx()) return;   // durante la trasmissione niente selezione di spot né QSY
        if (s.IsBeacon)
        {
            // beacon: si va solo ad ascoltare (il nominativo non va nel campo, la trasmissione lì resta bloccata)
            if (TuneSpot(s.FreqKHz, SpotRadioMode(s))) _w.Toast($"Beacon {s.Call} su {s.FreqKHz:0.00} kHz: in ascolto");
            return;
        }
        Diagnostics.Trace(LogTopic.Spots, "Band map", $"scelto {s.Call} a {s.FreqKHz:0.0} kHz");
        if (s.IsPresence)
        {   // una voce senza nominativo: si va ad ascoltare, il campo resta com'è
            if (TuneSpot(s.FreqKHz, SpotRadioMode(s))) _w.SetRunMode(false);
            return;
        }
        if (!s.Call.Equals(_w.EntryCall, StringComparison.OrdinalIgnoreCase) && !_w.MayLeaveQso(s.Call + "@" + Math.Round(s.FreqKHz))) return;
        if (SplitClick(s)) return;   // dopo: anche questo clic può mettere un altro nominativo nel campo
        var mode = SpotRadioMode(s);
        // passando in RTTY da un altro modo la radio non è ancora in LSB: conta come ci andrà
        double off = !(s.IsSkimmer && s.Mode == "RTTY") ? 0 : mode == Mode.RTTY ? (ModeOptions().RttyAsAfsk ? _s.RttyMark / 1000.0 : 0) : RttyDialOffsetKHz;
        double dial = Math.Round(s.FreqKHz + off, 2);
        if (!TuneSpot(dial, mode)) return;
        _w.SetRunMode(false);
        _w.PutText(s.Call, spot: true);
        OfferSplit(s, dial);
    }
}
