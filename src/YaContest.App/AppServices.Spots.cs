// YA-CONTEST — GPL-3.0-or-later
// Bandmap: spot dal cluster filtrati per i modi del contest, stato (doppio / molt. / nuovo) sempre ricalcolato sul log attuale.
using YaContest.Core.Contest;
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
        if (!string.Equals(ParseCategory(_s.Category).Assisted, "NON-ASSISTED", StringComparison.OrdinalIgnoreCase)) return;
        var key = (_w.Session?.Def.Id ?? "") + "|" + source;
        if (!_assistWarned.Add(key)) return;
        Ui(() => _w.Toast($"⚠ Categoria NON-ASSISTED ma {source} è attivo: per il regolamento è ASSISTED. Cambia la categoria (Impostazioni › Dati e categoria di questo contest) o spegni {source}."));
    }

    void AddSpot(Spot s)
    {
        NoteAssistance(s.IsRbn ? "l'RBN" : "il cluster");
        var session = _w.Session;
        var band = Band.FromKHz(s.FreqKHz);
        // modulo VHF: spot da 50 MHz in su, con il locatore del commento («chi è nel mio fascio»)
        if (_vhf != null && s.FreqKHz >= 50000 && _vhf.Clients > 0) Safe(() => _vhf.SendSpot(s.Call, KstFreq.Locator(s.Comment), s.FreqKHz, s.TimeUtc));
        if (session != null && band != null && session.Def.Bands.Count > 0 && !session.Def.Bands.Contains(band.Name)) return;   // bande fuori dal contest
        var who = s.IsRbn ? $"RBN {s.Snr} dB {s.Wpm} wpm" : s.Spotter;
        var mode = ExplicitSpotMode(s);
        var item = new SpotItem(s.FreqKHz, s.Call, who, s.Comment, s.TimeUtc, mode);
        if (session != null)
        {
            SpotExchange(item);   // legge subito il commento (IOTA, locatore, zona...): resta noto anche se uno spot dopo non lo ripete
            if (SpotAllowed(item)) ToastOtherMode(item);
        }
        _w.SpotsPanel.Add(item);
    }

    /// <summary>Modo dichiarato dallo spot (campo modo, commento, RBN = CW se non dice altro), "" se non si sa.</summary>
    static string ExplicitSpotMode(Spot s)
    {
        var m = NormalizeSpotMode(s.Mode);
        if (m.Length > 0) return m;
        var c = " " + s.Comment.ToUpperInvariant() + " ";
        foreach (var (word, mode) in new[] { ("RTTY", "RTTY"), ("FT8", "FT8"), ("FT4", "FT4"), ("PSK", "PSK"), (" CW ", "CW"), ("SSB", "PH"), ("USB", "PH"), ("LSB", "PH"), (" FM ", "PH") })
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

    // HF: fino a +25 kHz dal bordo è CW di sicuro; da qui in su è voce; in mezzo CW o digitali.
    static readonly Dictionary<string, double> PhoneFrom = new()
    {
        ["160"] = 1843, ["80"] = 3600, ["40"] = 7060, ["20"] = 14150, ["17"] = 18110, ["15"] = 21150, ["12"] = 24930, ["10"] = 28300, ["6"] = 50100,
    };
    static readonly double[] Ft8Freqs = { 1840, 3573, 7074, 10136, 14074, 18100, 21074, 24915, 28074, 50313, 144174, 432174 };

    /// <summary>
    /// Modo dello spot: quello dichiarato, altrimenti dedotto dalla frequenza: "FT8" sulle frequenze standard,
    /// "CW" in fondo alla banda, "PH" nel tratto fonia, "DG" (CW o digitali) in mezzo, "" se non si sa (VHF e oltre).
    /// </summary>
    public static string SpotMode(SpotItem s)
    {
        if (s.Mode.Length > 0) return s.Mode;
        if (Ft8Freqs.Any(f => Math.Abs(s.FreqKHz - f) <= 3)) return "FT8";
        var b = Band.FromKHz(s.FreqKHz);
        if (b == null || b.LowKHz >= 70000) return "";
        if (s.FreqKHz < b.LowKHz + 25) return "CW";
        if (PhoneFrom.TryGetValue(b.Name, out var ph) && s.FreqKHz >= ph) return "PH";
        return b.Name is "30" ? "CW" : "DG";
    }

    /// <summary>Lo spot ha un modo del contest? (spot CW nascosti in un contest solo RTTY, ecc.)</summary>
    public bool SpotAllowed(SpotItem s)
    {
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

    /// <summary>Come sopra, più i punti che varrebbe il QSO (null se non si sa: beacon, non collegabile, niente contest).</summary>
    public string SpotStatus(SpotItem s, out string weight, out int? points)
    {
        weight = ""; points = null;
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
        if (s.IsBeacon) return null;
        // spot di uno skimmer segnato incerto dalla decodifica guidata: «?» con l'alternativa più probabile
        if (s.IsSkimmer && _s.CallResolverOn && _skimUnsure.TryGetValue(s.Call, out var alt)) return alt;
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

    /// <summary>Ctrl+Su/Giù: spot precedente o successivo sulla banda, saltando doppi e modi fuori contest.</summary>
    public void NextSpot(int dir)
    {
        if (QsyBlockedByTx()) return;
        var band = _w.CurrentBand;
        var list = _w.SpotsPanel.Spots.Where(x => Band.FromKHz(x.FreqKHz)?.Name == band && (DateTime.UtcNow - x.Time).TotalMinutes < 30 && SpotAllowed(x))
            .OrderBy(x => x.FreqKHz).ToList();
        if (list.Count == 0) { _w.Toast(ClusterConnected || list.Count < _w.SpotsPanel.Spots.Count ? "Nessuno spot su questa banda" : "Cluster non collegato (Impostazioni › Rete)"); return; }
        var f = _w.FreqKHz;
        var cand = dir > 0 ? list.Where(x => x.FreqKHz > f + 0.2) : list.Where(x => x.FreqKHz < f - 0.2).Reverse();
        var visible = SpotVisibility();   // i filtri della band map valgono anche qui
        var next = cand.FirstOrDefault(x => SpotStatus(x, out _, out var pts) is var st && st is not ("doppio" or "beacon" or YaContest.Core.Contest.BandGaps.NotWorkable) && visible(x, st, pts));
        if (next != null) GoToSpot(next);
        else _w.Toast(dir > 0 ? "Nessuno spot da lavorare più in alto" : "Nessuno spot da lavorare più in basso");
    }

    // ------------------------------------------------------------------ filtri della band map

    /// <summary>Filtri scelti nel menu «Filtri» della band map (salvati nelle impostazioni).</summary>
    public SpotFilter BandmapFilter() => new SpotFilter
    {
        HideDupes = _s.BandmapHideDupes, HideWorked = _s.BandmapHideWorked, OnlyMults = _s.BandmapOnlyMults, MinPoints = Math.Max(0, _s.BandmapMinPoints),
    }.WithSources(SpotFilter.ParseSources(_s.BandmapHiddenSources));

    /// <summary>Fonte dello spot: skimmer di questo PC, RBN/skimmer del cluster, chat ON4KST o cluster.</summary>
    public static SpotSource SourceOf(SpotItem s) =>
        s.IsSkimmer ? SpotSource.Skimmer
        : s.Spotter.StartsWith("RBN", StringComparison.OrdinalIgnoreCase) ? SpotSource.Rbn
        : s.Spotter.StartsWith("ON4KST", StringComparison.OrdinalIgnoreCase) ? SpotSource.Kst
        : SpotSource.Cluster;

    static int ModeGroup(Mode m) => m switch { Mode.CW => 0, Mode.SSB or Mode.AM or Mode.FM => 1, _ => 2 };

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
                worked = session.Log.Select(q => q.Call.ToUpperInvariant() + "|" + q.Band + "|" + ModeGroup(q.Mode)).ToHashSet();
        var cur = _w.CurrentMode;
        return (s, status, points) =>
        {
            bool w = worked != null && Band.FromKHz(s.FreqKHz) is { } b
                     && worked.Contains(s.Call.ToUpperInvariant() + "|" + b.Name + "|" + ModeGroup(ModeForEvaluation(SpotMode(s), cur)));
            return f.Passes(new SpotFacts(SourceOf(s), status == "doppio", w, status.StartsWith("molt"), points, s.IsBeacon));
        };
    }

    /// <summary>Clic su uno spot (o Ctrl+Su/Giù): QSY, nominativo nel campo e S&amp;P, come N1MM.</summary>
    /// <summary>
    /// Lo skimmer RTTY dà la frequenza del mark. In FSK la radio mostra quella; in AFSK mostra la portante soppressa, che
    /// in LSB sta sopra il mark di quanto è alto il tono (2125 Hz).
    /// </summary>
    double RttyDialOffsetKHz => _rig?.RawMode is "LSB" or "PKTLSB" ? _s.RttyMark / 1000.0 : 0;

    public void GoToSpot(SpotItem s)
    {
        if (QsyBlockedByTx()) return;   // durante la trasmissione niente selezione di spot né QSY
        if (s.IsBeacon)
        {
            // beacon: si va solo ad ascoltare (il nominativo non va nel campo, la trasmissione lì resta bloccata)
            SetFrequency(s.FreqKHz);
            _w.Toast($"Beacon {s.Call} su {s.FreqKHz:0.00} kHz: in ascolto");
            return;
        }
        SetFrequency(Math.Round(s.FreqKHz + (s.IsSkimmer && s.Mode == "RTTY" ? RttyDialOffsetKHz : 0), 2));
        _w.SetRunMode(false);
        _w.PutText(s.Call);
    }
}
