// YA-CONTEST — GPL-3.0-or-later
// Elenco IOTA ufficiale (groups.json e dxcc_matches_one_iota.json di iota-world.org, messi dall'utente nella cartella delle
// banche dati: uso personale non commerciale, non inclusi), numeri DXCC, valori dello scambio già noti per un nominativo
// (log, call history, spot del cluster) usati nella riga di inserimento e nella band map.
using System.Runtime.CompilerServices;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class AppServices
{
    public const string IotaDownloadPage = "https://www.iota-world.org/islands-on-the-air/downloads.html";

    volatile Iota? _iota;
    DateTime _iotaStamp;
    bool _iotaWarned;
    IotaAdvisor? _iotaAdvisor;

    /// <summary>Elenco IOTA caricato (null se groups.json non c'è nella cartella delle banche dati).</summary>
    public Iota? IotaDb => _iota;

    /// <summary>Carica (o ricarica, se è cambiato) groups.json dalla cartella delle banche dati.</summary>
    void LoadIota(List<string>? notes = null)
    {
        try
        {
            var g = FindDataFile("groups.json");
            if (g == null) { _iota = null; _iotaAdvisor = null; return; }
            var stamp = File.GetLastWriteTimeUtc(g);
            var d = FindDataFile("dxcc_matches_one_iota.json");
            if (d != null && File.GetLastWriteTimeUtc(d) > stamp) stamp = File.GetLastWriteTimeUtc(d);
            if (_iota == null || stamp != _iotaStamp)
            {
                _iota = Iota.Parse(File.ReadAllText(g), d != null ? File.ReadAllText(d) : null);
                _iotaStamp = stamp; _iotaAdvisor = null;
            }
            notes?.Add($"IOTA ({_iota.Count} gruppi)");
        }
        catch (Exception ex) { _iota = null; _iotaAdvisor = null; Diagnostics.Write("Elenco IOTA", ex); }
    }

    /// <summary>Rilegge le banche dati della cartella dell'utente (dopo averci messo groups.json, un Master.dta nuovo...).</summary>
    public void ReloadDatabases() => _ = Task.Run(() =>
    {
        LoadDatabases();
        Ui(() => { _w.Toast(_iota != null ? $"{DataStatus}" : DataStatus + " — elenco IOTA assente (groups.json)"); _w.SpotsPanel.Render(); });
    });

    static string? FindDataFile(string name)
    {
        if (!Directory.Exists(DataDir)) return null;
        return Directory.EnumerateFiles(DataDir).FirstOrDefault(f => string.Equals(Path.GetFileName(f), name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Il contest aperto ha un campo IOTA nello scambio ricevuto?</summary>
    public bool ContestUsesIota => _w.Session?.Def.Rcvd.Values.Any(l => l.Any(f => f.Kind == "iota")) == true;

    /// <summary>All'apertura di un contest IOTA: se l'elenco manca, lo si dice una volta sola (dove scaricarlo e dove metterlo).</summary>
    void CheckIotaForContest()
    {
        if (!ContestUsesIota) return;
        LoadIota();
        if (_iota != null || _iotaWarned) return;
        _iotaWarned = true;
        // dopo qualche secondo: all'avvio i messaggi del collegamento a radio e cluster lo coprirebbero subito
        _ = Task.Delay(TimeSpan.FromSeconds(6)).ContinueWith(_ => Ui(() =>
        {
            if (ContestUsesIota && _iota == null)
                _w.Toast($"Elenco IOTA assente: scarica groups.json e dxcc_matches_one_iota.json da iota-world.org (Downloads) e mettili in {DataDir} — Impostazioni › Banche dati");
        }));
    }

    /// <summary>Numero DXCC (ADIF) del nominativo da cty.dat e data/lists/dxcc_adif.csv, 0 se non si sa.</summary>
    public int DxccNumber(string call)
    {
        try
        {
            var m = _w.Cty?.Lookup(call);
            if (m == null) return 0;
            var e = _w.Lists.Get("dxcc_adif", m.Entity.MainPrefix);
            return e != null && e.Extra.Count > 0 && int.TryParse(e.Extra[0], out var n) ? n : 0;
        }
        catch { return 0; }
    }

    Dictionary<int, string>? _dxccNames;
    string DxccName(int n)
    {
        _dxccNames ??= _w.Lists.Codes("dxcc_adif").Select(c => _w.Lists.Get("dxcc_adif", c)!)
            .Where(e => e.Extra.Count > 0 && int.TryParse(e.Extra[0], out _))
            .GroupBy(e => int.Parse(e.Extra[0])).ToDictionary(g => g.Key, g => g.OrderBy(e => e.Code.Length).First().Name);
        return _dxccNames.GetValueOrDefault(n, "");
    }

    public IotaAdvisor Iotas => _iotaAdvisor ??= new IotaAdvisor(_iota, DxccNumber, DxccName);

    // ------------------------------------------------------------------ valori già noti di un nominativo

    /// <summary>Ultimo valore ricevuto da questo nominativo nel log del contest per un campo del tipo indicato, o null.</summary>
    public string? LogValue(string call, string kind)
    {
        var s = _w.Session;
        if (s == null) return null;
        RefreshLogIndex(s);
        return _logIndex.TryGetValue(call.Trim().ToUpperInvariant() + "|" + kind, out var v) ? v : null;
    }

    readonly Dictionary<string, string> _logIndex = new(StringComparer.OrdinalIgnoreCase);
    object? _logIndexOf; int _logIndexCount = -1; long _logIndexGen = -1, _logGen;

    void RefreshLogIndex(ContestSession s)
    {
        int n; lock (s.Log) n = s.Log.Count;
        if (ReferenceEquals(_logIndexOf, s) && n == _logIndexCount && _logIndexGen == _logGen) return;
        _logIndex.Clear(); _logIndexOf = s; _logIndexCount = n; _logIndexGen = _logGen;
        List<Qso> log; lock (s.Log) log = s.Log.ToList();
        foreach (var q in log)
        {
            if (!q.Counts) continue;
            IList<ExchangeField> f;
            try { f = s.Engine.FieldsFor(q.Call, q.RcvdExch); } catch { continue; }
            for (int i = 0; i < f.Count && i < q.RcvdExch.Length; i++)
            {
                var v = (q.RcvdExch[i] ?? "").Trim().ToUpperInvariant();
                if (v.Length == 0 || f[i].Kind is "rst" or "serial") continue;
                if (f[i].Kind == "iota") { v = Iota.Normalize(v) ?? ""; if (v.Length == 0) continue; }
                _logIndex[q.Call.ToUpperInvariant() + "|" + f[i].Kind] = v;
                _logIndex[q.Call.ToUpperInvariant() + "|id:" + f[i].Id] = v;
            }
        }
    }

    /// <summary>Riferimento IOTA dalla call history (colonne IOTA, Exch1 o Misc se contengono un riferimento valido), o null.</summary>
    public string? HistoryIota(string call)
    {
        if (HistoryFor(call) is not { } h) return null;
        foreach (var k in new[] { "iota", "IOTA", "Exch1", "Misc", "UserText" })
            if (h.TryGetValue(k, out var v) && Iota.Normalize(v) is { } r) return r;
        return null;
    }

    /// <summary>Riferimento IOTA atteso per il nominativo (log, call history, paese DXCC con un solo gruppo).</summary>
    public IotaExpectation? ExpectedIota(string call)
    {
        if (call.Length < 3) return null;
        try { return Iotas.Expected(call, LogValue(call, "iota"), NoDb ? null : HistoryIota(call), LearnedValue(call, "iota")); } catch { return null; }
    }

    // ------------------------------------------------------------------ valori dello scambio per gli spot

    sealed class SpotExch { public string Def = ""; public long Gen; public int LogCount; public string[] Values = Array.Empty<string>(); }
    readonly ConditionalWeakTable<SpotItem, SpotExch> _spotExch = new();
    /// <summary>Valori letti nei commenti degli spot precedenti, per nominativo e tipo di campo (uno spot RBN senza
    /// commento non fa dimenticare il riferimento IOTA detto da uno spot di prima).</summary>
    readonly Dictionary<string, Dictionary<string, string>> _learned = new(StringComparer.OrdinalIgnoreCase);
    string _learnedDef = "";
    long _hintGen;

    /// <summary>Da chiamare quando cambia qualcosa da cui dipendono i valori (contest, banche dati).</summary>
    void InvalidateSpotHints() { _hintGen++; _logGen++; _iotaAdvisor = null; }

    /// <summary>
    /// Scambio presunto di uno spot, allineato ai campi del contest: dal commento dello spot, dagli spot precedenti della
    /// stessa stazione, dal log, dalla call history, dal paese (IOTA con un solo gruppo) e dal locatore noto.
    /// </summary>
    public string[] SpotExchange(SpotItem s)
    {
        var session = _w.Session;
        if (session == null || s.IsBeacon) return Array.Empty<string>();
        var defId = session.Def.Id;
        int n; lock (session.Log) n = session.Log.Count;
        if (_spotExch.TryGetValue(s, out var c) && c.Def == defId && c.Gen == _hintGen && c.LogCount == n) return c.Values;
        string[] vals;
        try { vals = ComputeSpotExchange(s, session); } catch (Exception ex) { Diagnostics.Write("Spot " + s.Call, ex); vals = Array.Empty<string>(); }
        _spotExch.AddOrUpdate(s, new SpotExch { Def = defId, Gen = _hintGen, LogCount = n, Values = vals });
        return vals;
    }

    string[] ComputeSpotExchange(SpotItem s, ContestSession session)
    {
        var eng = session.Engine;
        var call = s.Call.ToUpperInvariant();
        Func<string, bool>? spotterLoc = null;
        if (s.Spotter.Length >= 3 && !s.Spotter.StartsWith("RBN") && !s.Spotter.StartsWith("ON4KST"))
        {
            var sp = s.Spotter.TrimEnd('-', '#').Split('-')[0];
            spotterLoc = l => KnownLocator(sp) is { Length: >= 4 } k && k.StartsWith(l.Length > 6 ? l[..6] : l, StringComparison.OrdinalIgnoreCase);
        }
        var fields = eng.FieldsFor(call);
        var fromComment = SpotHints.Extract(s.Comment, call, fields, _w.Lists, _iota, spotterLoc);
        // i tipi della stazione possono dipendere dallo scambio (IOTA: "ISLAND" se c'è il riferimento)
        var f2 = eng.FieldsFor(call, fromComment);
        if (!ReferenceEquals(f2, fields)) { fields = f2; fromComment = SpotHints.Extract(s.Comment, call, fields, _w.Lists, _iota, spotterLoc); }
        Learn(session.Def.Id, call, fields, fromComment);
        var known = new string[fields.Count];
        for (int i = 0; i < fields.Count; i++) known[i] = KnownValue(session.Def.Id, call, fields[i]) ?? "";
        var res = SpotHints.Merge(fromComment, known);
        var f3 = eng.FieldsFor(call, res);
        return ReferenceEquals(f3, fields) ? res : SpotHints.Merge(SpotHints.Extract(s.Comment, call, f3, _w.Lists, _iota, spotterLoc), KnownAll(session.Def.Id, call, f3));
    }

    string[] KnownAll(string defId, string call, IList<ExchangeField> fields)
    {
        var r = new string[fields.Count];
        for (int i = 0; i < fields.Count; i++) r[i] = KnownValue(defId, call, fields[i]) ?? "";
        return r;
    }

    /// <summary>Valore letto nei commenti degli spot di questa stazione (nel contest aperto), o null.</summary>
    public string? LearnedValue(string call, string kind) =>
        _w.Session?.Def.Id == _learnedDef && _learned.TryGetValue(call.Trim(), out var d) && d.TryGetValue(kind, out var v) ? v : null;

    void Learn(string defId, string call, IList<ExchangeField> fields, string[] vals)
    {
        if (_learnedDef != defId) { _learned.Clear(); _learnedDef = defId; }
        for (int i = 0; i < fields.Count && i < vals.Length; i++)
        {
            if (string.IsNullOrEmpty(vals[i])) continue;
            if (!_learned.TryGetValue(call, out var d)) _learned[call] = d = new(StringComparer.OrdinalIgnoreCase);
            if (d.TryGetValue(fields[i].Kind, out var old) && old == vals[i]) continue;
            d[fields[i].Kind] = vals[i];
            _hintGen++;   // gli altri spot della stazione si rileggono col valore nuovo
        }
        if (_learned.Count > 5000) _learned.Clear();
    }

    /// <summary>Valore già noto di un campo per il nominativo (spot precedenti, log, call history, IOTA dal paese, locatore), o null.</summary>
    string? KnownValue(string defId, string call, ExchangeField f)
    {
        if (f.Kind is "rst" or "serial" or "number" or "power") return null;
        if (_learnedDef == defId && _learned.TryGetValue(call, out var d) && d.TryGetValue(f.Kind, out var lv)) return lv;
        if (LogValue(call, f.Kind) is { } fromLog) return fromLog;
        if (f.Kind == "iota") return ExpectedIota(call)?.Ref;
        if (f.Kind is "cqzone" or "ituzone") return null;   // dal paese ci pensa già il motore
        if (f.Kind is "locator" or "locator4")
        {
            var loc = NoDb ? null : KnownLocator(call);
            return loc == null || loc.Length < 4 ? null : f.Kind == "locator4" ? loc[..4] : loc.Length >= 6 ? loc[..6] : null;
        }
        if (!NoDb && HistoryFor(call) is { } h && (h.TryGetValue(f.Kind, out var hv) || h.TryGetValue(f.Id, out hv)) && hv.Length > 0)
            return f.List == null || _w.Lists.IsValid(f.List, hv) || _w.Lists.IsValid(f.List, f.Canonical(hv)) ? hv.ToUpperInvariant() : null;
        return null;
    }

    // ------------------------------------------------------------------ moltiplicatore nell'altro modo

    /// <summary>
    /// Modi in cui manca il moltiplicatore dello spot (per i moltiplicatori che contano per modo), quando nel modo dello spot
    /// è già lavorato: es. ["SSB"] per EU-005 lavorata in CW su 20 m e spottata in CW. Vuoto se non c'è niente da dire.
    /// </summary>
    public List<OtherModeMult> SpotOtherMode(SpotItem s)
    {
        var session = _w.Session;
        var band = Band.FromKHz(s.FreqKHz);
        if (session == null || band == null || s.IsBeacon) return new();
        try
        {
            var mode = ModeForEvaluation(SpotMode(s), _w.CurrentMode);
            var q = new Qso { TimeUtc = DateTime.UtcNow, FreqKHz = s.FreqKHz, Band = band.Name, Mode = mode, Call = s.Call, RcvdExch = SpotExchange(s) };
            var own = session.Engine.ModeGroups.Count > 0 ? GroupOf(mode) : "";
            List<OtherModeMult> res;
            lock (session.Log) res = session.Engine.OtherModeMults(q, session.Log);
            return res.Where(o => o.WorkedModes.Contains(own)).ToList();
        }
        catch { return new(); }
    }

    static string GroupOf(Mode m) => m switch { Mode.CW => "CW", Mode.SSB or Mode.FM or Mode.AM => "PH", _ => "DIG" };

    /// <summary>Etichetta breve per la band map: "EU-005 →SSB" (riferimento letto e modo in cui manca), "" se niente.</summary>
    public string SpotExtra(SpotItem s)
    {
        var session = _w.Session;
        if (session == null || s.IsBeacon) return "";
        var parts = new List<string>();
        var vals = SpotExchange(s);
        var fields = session.Engine.FieldsFor(s.Call, vals);
        for (int i = 0; i < fields.Count && i < vals.Length; i++)
            if (fields[i].Kind == "iota" && vals[i].Length > 0) parts.Add(vals[i]);
        var om = SpotOtherMode(s);
        if (om.Count > 0) parts.Add("→" + string.Join("/", om.SelectMany(o => o.MissingModes).Distinct().Select(ScoringEngine.ModeGroupName)));
        return string.Join(" ", parts);
    }

    readonly Dictionary<string, DateTime> _otherModeToasted = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Nuovo spot con un moltiplicatore che manca nell'altro modo: breve avviso (una volta ogni 15 minuti per stazione e valore).</summary>
    void ToastOtherMode(SpotItem s)
    {
        var om = SpotOtherMode(s);
        if (om.Count == 0) return;
        var o = om[0];
        var key = $"{s.Call}|{o.Value}|{o.Band}";
        if (_otherModeToasted.TryGetValue(key, out var t) && (DateTime.UtcNow - t).TotalMinutes < 15) return;
        _otherModeToasted[key] = DateTime.UtcNow;
        _w.Toast($"Spot {s.Call} {s.FreqKHz:0.0}: {o.Message}");
    }
}
