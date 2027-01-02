// YA-CONTEST — GPL-3.0-or-later
// Skimmer CW e RTTY sull'I/Q del panadapter (SDRplay, IC-7610, TCI, ExtIO), in HF e in VHF: i nominativi vanno nella band
// map come spot «SKM». Quelli che finiscono in /B e quelli nei segmenti dei beacon sono beacon: si possono andare ad
// ascoltare, non si lavorano. Sperimentale: skimmer CW dalle righe dello scopio della radio, senza I/Q.
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Panadapter;
using YaContest.Rtty.Cw;

namespace YaContest.App;

public sealed partial class AppServices
{
    readonly SkimmerSet _skimmers = new();
    ScopeCwSkimmer? _scopeSkim;
    bool _skimHooked, _scopeDeep;
    int _skimDecodes, _skimRtty, _skimScope;

    /// <summary>Contest VHF (tutte le bande da 50 MHz in su) e radio su una banda VHF.</summary>
    bool VhfContestActive
    {
        get
        {
            if (!ContestPicker.VhfBands.Contains(_w.CurrentBand)) return false;
            var d = _w.Session?.Def;
            return d == null || d.Bands.Count == 0 || d.Bands.All(b => ContestPicker.VhfBands.Contains(b));
        }
    }

    /// <summary>Il contest (se ce n'è uno aperto) ha questo modo: se no lo skimmer di quel modo non serve.</summary>
    bool ContestHasMode(string mode) => _w.Session?.Def is not { } d || d.Modes.Count == 0 || d.Modes.Any(m => m.Contains(mode, StringComparison.OrdinalIgnoreCase));

    /// <summary>Lo spettro del panadapter è lo scopio della radio (niente I/Q).</summary>
    public bool PanIsScope => PanFromRig;

    /// <summary>Riga di stato del panadapter: canali aperti e nominativi trovati.</summary>
    public string SkimmerStatus => _scopeSkim is { } sc
        ? $"{(sc.Deep ? "DeepCW" : "beta")}: {sc.Channels().Count} canali, {_skimScope} spot · {sc.LinesPerSecond:0} righe/s = CW fino a {sc.MaxWpm:0} WPM"
        : _skimmers.Status(_skimDecodes, _skimRtty);

    /// <summary>Accende, spegne o aggiorna gli skimmer secondo la sorgente, il contest e gli interruttori (ogni 2 s e quando la sorgente si apre).</summary>
    public void UpdateSkimmer()
    {
        if (!_skimHooked) { _skimHooked = true; _skimmers.Spot += (sp, mode, center) => Ui(() => AddSkimmerSpot(sp, mode, center)); }
        UpdateSsb();
        // IC-7610 senza transverter sopra i 50 MHz: frequenze false, niente skimmer
        var dev = PanDevice; bool ok = dev != null && PanScaleWarning == null;
        var xv = PanXvtr;
        try
        {
            _skimmers.Update(dev?.SampleRate ?? 0, new SkimmerWant(ok && _s.SkimmerOn && ContestHasMode("CW"), ok && _s.RttySkimmerOn && ContestHasMode("RTTY"),
                _s.SkimmerMaxChannels, _s.SkimmerMinSnrDb, Inverted: xv.Enabled && xv.Inverted));
        }
        catch (Exception ex) { Diagnostics.Write("Skimmer", ex); }
        bool scope = _s.ScopeSkimmerOn && _pan != null && PanFromRig && ContestHasMode("CW");
        if (!scope || _scopeSkim != null && _scopeDeep != _s.CwDeep) { _scopeSkim?.Dispose(); _scopeSkim = null; }
        if (!scope) return;
        if (_scopeSkim == null)
        {
            _scopeDeep = _s.CwDeep; var sk = ScopeCwSkimmer.Create(_scopeDeep); _skimScope = 0;
            sk.Spot += sp => Ui(() =>
            {
                if (_scopeSkim != sk) return;
                _skimScope++;
                AddSkimmerSpotRf(sp.Call, sp.Locator, sp.Beacon, sp.Repeated, sp.Wpm, sp.SnrDb, Math.Round(RigToRf(sp.OffsetHz / 1000), 2), sp.Calling, sp.Weak);
            });
            _scopeSkim = sk;
        }
    }

    /// <summary>Nominativo già nel log, in band map (cluster, chat ON4KST) o nell'archivio dei locatori VHF: lo si riconosce anche senza MASTER.SCP.</summary>
    bool InLogOrSpots(string call) => DatabaseLocator(call) is { Length: > 0 } || KstSpots.Any(x => x.Call == call) || _w.Session?.Log.Any(q => q.Call == call) == true || _w.SpotsPanel.Spots.Any(x => x.Call == call && !x.IsSkimmer);

    readonly CallVerifier _verify = new();

    /// <summary>
    /// Verifica un nominativo trovato da uno skimmer (<see cref="CallVerifier"/>): false = da scartare; se è da verificare
    /// la nota prende «?» e la band map lo dice. Le copie sbagliate della stessa stazione già mostrate si tolgono.
    /// </summary>
    bool VerifySkimCall(string call, string mode, double rf, bool repeated, bool calling, ref string note)
    {
        bool? known = InLogOrSpots(call) || HistoryFor(call) != null ? true : KnowsCall(call);
        _verify.HitsToVerify = ContestPicker.VhfBands.Contains(Band.FromKHz(rf)?.Name ?? "") ? 2 : 3;   // in VHF i segnali deboli si sentono poche volte
        var v = _verify.Check(call, mode, rf, known, PrefixExists(call), repeated, calling, DateTime.UtcNow, out var wrong);
        if (v == CallVerdict.Rejected) return false;
        if (wrong.Count > 0) _w.SpotsPanel.Remove(x => x.Source == SpotItem.Skimmer && x.Mode == mode && Math.Abs(x.FreqKHz - rf) < 0.35 && wrong.Contains(x.Call));
        if (v == CallVerdict.Verified) { if (_skimUnsure.TryGetValue(call, out var a) && a.Length == 0) _skimUnsure.Remove(call); }
        else
        {
            _skimUnsure.TryAdd(call, "");   // "" = da verificare, senza un'alternativa migliore
            if (!note.Contains('?')) note += " ?";
        }
        return true;
    }

    readonly YaContest.Core.Contest.PileupCallers _callers = new();

    /// <summary>In RUN e in split (HF): si trasmette su una frequenza e chi chiama sta sulle altre.</summary>
    public bool PileupActive => _w.IsRunMode && SplitTxKHz != null && !ContestPicker.VhfBands.Contains(_w.CurrentBand);

    /// <summary>Chi sta chiamando in split: prima i moltiplicatori e i nuovi, dai più forti; in fondo i già lavorati.</summary>
    public List<(YaContest.Core.Contest.PileupCaller Caller, string Status)> PileupList()
    {
        if (SplitTxKHz is not { } tx) return new();
        var st = new Dictionary<string, string>();
        string Status(YaContest.Core.Contest.PileupCaller c) => st.TryGetValue(c.Call, out var s) ? s : st[c.Call] = SpotStatus(new SpotItem(c.FreqKHz, c.Call, "SKM", "", c.HeardUtc, c.Mode, SpotItem.Skimmer));
        return _callers.List(tx, DateTime.UtcNow, c => Status(c) switch { "molt.2" => 0, "molt." => 1, "doppio" or YaContest.Core.Contest.BandGaps.NotWorkable => 9, _ => 2 }).Select(c => (c, Status(c))).ToList();
    }

    /// <summary>Clic su chi chiama: l'ascolto va lì e il nominativo nel campo; si resta in RUN e la trasmissione non si sposta.</summary>
    public void ListenToCaller(YaContest.Core.Contest.PileupCaller c)
    {
        if (QsyBlockedByTx()) return;
        if (!YaContest.Core.Contest.EntryLine.SameStation(c.Call, _w.EntryCall) && !_w.MayLeaveQso(c.Call)) return;   // QSO completo da registrare: prima l'avviso, l'ascolto resta dov'è
        if (!SetFrequency(Math.Round(c.FreqKHz + (c.Mode == "RTTY" ? RttyDialOffsetKHz : 0), 2))) return;
        _w.PutText(c.Call, asked: true);
    }

    void StopSkimmer() { _skimmers.Dispose(); _scopeSkim?.Dispose(); _scopeSkim = null; }

    /// <summary>Menu Filtri › «Skimmer: anche chi è in QSO», separato per HF e VHF.</summary>
    bool SkimmerShown(double rf, bool calling, bool beacon) =>
        SpotFilter.SkimmerShows(calling, beacon, rf >= 50000, _s.SkimmerInQsoHf, _s.SkimmerInQsoVhf);

    /// <summary>Un nominativo dallo skimmer (thread dell'interfaccia): spot nella band map alla frequenza vera della portante.</summary>
    void AddSkimmerSpot(SkimmerSpot sp, string mode, double centerHz)
    {
        if (!_skimmers.Running || PanScaleWarning != null) return;   // IC-7610 sopra i 50 MHz senza transverter: frequenze false
        AddSkimmerSpotRf(sp.Call, sp.Locator, sp.Beacon, sp.Repeated, sp.Wpm, sp.SnrDb, Math.Round(SdrIfToRfKHz(centerHz + sp.OffsetHz), 2), sp.Calling, sp.Weak, mode);
    }

    /// <summary>
    /// Nominativo dello skimmer (di questo programma o del modulo VHF) alla frequenza vera <paramref name="rf"/>: filtri
    /// (banda del contest, nominativi sconosciuti decodificati una volta sola, prefissi inesistenti) e spot «SKM».
    /// In VHF non serve che chiami CQ: anche chi è dentro un collegamento si può lavorare girando l'antenna; in HF chi risponde a
    /// un altro non entra (menu Filtri), ma resta fra chi ci chiama in split. Se è stato letto una volta sola (<paramref name="weak"/>) deve però essere un nominativo conosciuto.
    /// </summary>
    void AddSkimmerSpotRf(string call, string locator, bool beaconCall, bool repeated, double wpm, double snrDb, double rf, bool calling = false, bool weak = false, string mode = "CW")
    {
        if (call.Equals(_s.Station.Call, StringComparison.OrdinalIgnoreCase)) return;   // la propria eco, o qualcuno che ci chiama: lo si sente già
        var band = Band.FromKHz(rf);
        var session = _w.Session;
        if (band == null || session != null && session.Def.Bands.Count > 0 && !session.Def.Bands.Contains(band.Name)) return;
        bool rtty = mode == "RTTY", beacon = !rtty && (beaconCall || InBeaconSegment(rf));
        string note = "";
        if (!beacon && ResolveCalls(new[] { call }, rtty ? YaContest.Core.Data.ConfusionMode.RTTY : YaContest.Core.Data.ConfusionMode.CW) is { } res)
        {
            // decodifica guidata: una correzione sicura prende il posto del testo letto (che resta nel commento)
            // letto una volta sola: niente correzioni verso nominativi che non sono già nel log o in band map
            if (weak && res.Changed && !res.Uncertain && res.Source is not ("log" or "spot")) return;
            if (res.Changed && !res.Uncertain) { note = SpotNote(call, false); call = res.Call; repeated |= res.Source is "log" or "spot"; }
            else if (res.Uncertain) note = SpotNote("", true);
            NoteSkimUncertain(call, res.Uncertain, res);
        }
        if (!beacon)
        {
            // MASTER.SCP è quasi tutto HF: in VHF contano anche gli archivi dei locatori, il log e la chat
            if (!VerifySkimCall(call, mode, rf, repeated, calling && !weak, ref note)) return;
        }
        if (!beacon) _callers.Heard(new(call, rf, snrDb, note.Contains('?'), mode, DateTime.UtcNow), calling);
        var spotter = "SKM" + (locator.Length > 0 ? " " + locator : "");
        var comment = (rtty ? "RTTY" : $"{wpm:0} WPM") + $" {snrDb:0} dB" + (beacon ? " beacon" : calling ? " CQ" : " " + SpotItem.InQso) + note;
        var now = DateTime.UtcNow;
        // la stessa stazione su un'altra frequenza della banda (portante scivolata, immagine dell'SDR): vale l'ultima
        var old = _w.SpotsPanel.Spots.Where(x => x.Source is SpotItem.Skimmer or SpotItem.Beacon && x.Call == call && x.Mode == mode && Band.FromKHz(x.FreqKHz)?.Name == band.Name).ToList();
        // chi chiamava CQ e ora risponde a qualcuno resta «CQ» per qualche minuto: è ancora lui il padrone della frequenza
        if (!beacon && !calling && old.Any(x => Math.Abs(x.FreqKHz - rf) < 0.3 && (now - x.Time).TotalMinutes < 5 && x.Comment.Contains(" dB CQ", StringComparison.Ordinal)))
        { calling = true; comment = comment.Replace(" " + SpotItem.InQso, " CQ"); }
        if (!beacon) NoteAssistance("lo skimmer");
        if (!SkimmerShown(rf, calling, beacon)) return;
        // già in band map da meno di un minuto, alla stessa frequenza e con lo stesso locatore: niente da ridisegnare
        if (old.Any(x => Math.Abs(x.FreqKHz - rf) < 0.3 && (now - x.Time).TotalSeconds < 60 && (locator.Length == 0 || x.Spotter == spotter) && (!calling || !x.HeardInQso))) return;
        _w.SpotsPanel.Remove(x => old.Contains(x));
        if (rtty) _skimRtty++; else _skimDecodes++;
        _w.SpotsPanel.Add(new SpotItem(rf, call, spotter, comment, now, mode, beacon ? SpotItem.Beacon : SpotItem.Skimmer));
        if (!beacon) ShareSpot(call, rf, mode, true, comment);
    }
}
