// YA-CONTEST — GPL-3.0-or-later
// Decodifica guidata dei nominativi (CW e RTTY, Impostazioni › Radio, keyer e audio): i nominativi del decodificatore e
// degli skimmer passano dal CallsignResolver (MASTER.SCP, call history, log del contest, band map, errori tipici del
// modo). Una correzione sicura si propone con il testo letto accanto; un nominativo incerto si segna con «?». Il testo
// ricevuto non si riscrive mai. In RTTY i nominativi chiamati dopo CQ/TEST/DE/QRZ (o ripetuti) si riconoscono come in
// CW (stesso CwCallPicker): evidenziati nel testo e proposti sotto il campo, senza riempire il campo da soli.
using YaContest.Core.Data;
using YaContest.Rtty.Cw;

namespace YaContest.App;

public sealed partial class AppServices
{
    readonly CallsignResolver _resolver = new();
    CallHistory? _resolverHistFor;
    int _resolverLogCount = -1;
    CwCallPicker? _rttyPick;
    double _rttyPickKHz;
    /// <summary>Spot dello skimmer incerti: nominativo → alternativa più probabile (per il «?» della band map).</summary>
    readonly Dictionary<string, string> _skimUnsure = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Aggiorna gli elenchi del resolver (thread dell'interfaccia, ogni 2 s e quando cambiano le banche dati): MASTER.SCP,
    /// call history (se il contest non le vieta), nominativi del log e della band map. Gli skimmer leggono da altri thread
    /// le istantanee, che si sostituiscono intere.
    /// </summary>
    void RefreshResolver()
    {
        var r = _resolver;
        r.Scp = NoDb ? null : _scp;
        var h = NoDb ? null : _history;
        if (!ReferenceEquals(h, _resolverHistFor))
        {
            _resolverHistFor = h;
            if (h == null) r.History = null;
            else { var db = new ScpDatabase(); db.AddRange(h.Calls); r.History = db; }
        }
        r.PrefixValid ??= PrefixExists;
        var s = _w.Session;
        int n = s?.Log.Count ?? 0;
        if (n != _resolverLogCount)
        {
            _resolverLogCount = n;
            HashSet<string> log = new(StringComparer.OrdinalIgnoreCase);
            if (s != null) lock (s.Log) foreach (var q in s.Log) if (q.Call.Length >= 3) log.Add(q.Call.ToUpperInvariant());
            r.LogCalls = log;
        }
        if (!NoDb)
        {
            var now = DateTime.UtcNow;
            r.SpotCalls = _w.SpotsPanel.Spots.Where(x => !x.IsBeacon && (!x.IsSkimmer || _verify.IsVerified(x.Call)) && (now - x.Time).TotalMinutes < 30 && x.Call.Length >= 3)
                .Select(x => x.Call.ToUpperInvariant()).ToHashSet(StringComparer.Ordinal);
        }
        else r.SpotCalls = null;
    }

    /// <summary>Copie decodificate → nominativo proposto; null se la decodifica guidata è spenta. Thread-safe.</summary>
    CallResolution? ResolveCalls(IReadOnlyList<string> copies, ConfusionMode mode)
    {
        if (!_s.CallResolverOn) return null;
        try { return _resolver.Resolve(copies, mode); }
        catch (Exception ex) { Diagnostics.Write("Decodifica guidata", ex); return null; }
    }

    /// <summary>Perché il nominativo è proposto, con il testo letto se il resolver l'ha corretto («CQ · letto DL1A8C»).</summary>
    static string WhyWithNote(string why, string decoded) => decoded.Length > 0 ? $"{why} · letto {decoded}" : why;

    /// <summary>Nota per lo spot di uno skimmer: testo letto se corretto, «?» se incerto.</summary>
    static string SpotNote(string decoded, bool uncertain) => (decoded.Length > 0 ? $" letto {decoded}" : "") + (uncertain ? " ?" : "");

    /// <summary>Lo spot di uno skimmer è incerto: nella band map il nominativo prende il «?» con l'alternativa più probabile.</summary>
    void NoteSkimUncertain(string call, bool uncertain, CallResolution? r)
    {
        if (!uncertain) { if (_skimUnsure.TryGetValue(call, out var a) && a.Length > 0) _skimUnsure.Remove(call); return; }
        var alt = r?.Alternatives.FirstOrDefault(a => !a.Call.Equals(call, StringComparison.OrdinalIgnoreCase))?.Call;
        if (alt != null) { if (_skimUnsure.Count > 500) _skimUnsure.Clear(); _skimUnsure[call] = alt; }
    }

    // ------------------------------------------------------------------ RTTY: nominativi nel testo ricevuto

    /// <summary>Testo RTTY appena mostrato (thread dell'interfaccia): nominativi che chiamano CQ/TEST/DE/QRZ o ripetuti.</summary>
    void OnRttyDecodedText(string text)
    {
        double f = _w.FreqKHz;
        if (_rttyPick != null && Math.Abs(f - _rttyPickKHz) > 0.15) { _rttyPick.Reset(); _w.Digital.ClearMarkedCalls(); }
        _rttyPickKHz = f;
        _rttyPick ??= new CwCallPicker { Known = KnownForPicker };
        _rttyPick.Resolve = _s.CallResolverOn ? c => ResolveCalls(c, ConfusionMode.RTTY) : null;
        // le parole del Repeat Match {…} contano come un'altra copia
        var clean = text.Replace('{', ' ').Replace('}', ' ');
        foreach (var p in _rttyPick.AddText(clean))
        {
            if (!PrefixExists(p.Call) || p.Call.Equals(_s.Station.Call, StringComparison.OrdinalIgnoreCase)) continue;
            // evidenziato nel testo così com'è arrivato (il testo non si riscrive)
            _w.Digital.MarkCall(p.Decoded.Length > 0 ? p.Decoded : p.Call);
            // in RTTY il campo non si riempie da solo: si propone sotto il campo (clic = nel campo)
            _w.OfferDecodedCall(p.Call, WhyWithNote(p.Why, p.Decoded), p.Uncertain, allowAuto: false);
        }
    }
}
