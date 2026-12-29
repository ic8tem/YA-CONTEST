// YA-CONTEST — GPL-3.0-or-later
// Nominativi dal testo del decodificatore CW anche quando arriva sporco: «CQCQW3RJ», «W3R J», «CQW3RJ».
using System.Text;
using YaContest.Core.Data;

namespace YaContest.Rtty.Cw;

/// <summary>
/// Nominativo riconosciuto nel testo decodificato. Why = perché vale: «CQ», «TEST», «DE», «QRZ» (chiamato dopo una di
/// queste parole) oppure «ripetuto» (ricevuto più volte); Count = quante volte nella finestra; Known = nei database
/// (MASTER.SCP, call history, log), null se non c'è un database. Con la decodifica guidata (<see cref="CwCallPicker.Resolve"/>):
/// Decoded = testo del decodificatore se il nominativo proposto è diverso («letto DL1A8C»), Confidence 0..1 e Uncertain
/// (da mostrare con «?»: stazione in nessun elenco, correzione poco sicura).
/// </summary>
public sealed record PickedCall(string Call, string Why, int Count, bool? Known, string Decoded = "", double Confidence = 1, bool Uncertain = false);

/// <summary>
/// Dal testo del decodificatore CW (una stazione, al pitch) ai nominativi, come <see cref="SkimmerCalls"/> ma robusto
/// al testo «impastato» dei segnali veri: le parole incollate a CQ/TEST/DE/QRZ si staccano («CQCQW3RJ» → CQ + W3RJ),
/// un pezzo corto si attacca a quello prima («W3R J» → W3RJ), ogni forma conta una volta per posizione e vince quella
/// ripetuta di più (W3R dentro W3RJ non si segnala). Un nominativo vale se: è nei database (<see cref="Known"/>) ed è
/// arrivato due volte o dopo CQ/TEST/DE/QRZ; senza database, alle stesse condizioni; se i database ci sono e non lo
/// conoscono servono tutte e due (ripetuto e dopo CQ…) oppure tre ripetizioni.
/// Ogni nominativo si segnala una volta finché non si chiama <see cref="Reset"/> (QSY).
/// </summary>
public sealed class CwCallPicker
{
    /// <summary>Parole ricordate (la finestra).</summary>
    public int Window { get; set; } = 30;
    /// <summary>Il nominativo è nei database? null = nessun database.</summary>
    public Func<string, bool?>? Known { get; set; }
    /// <summary>
    /// Decodifica guidata (MASTER.SCP, call history, log, band map): dalle copie decodificate al nominativo più probabile.
    /// null = spenta (si usa il testo così com'è). Le copie che portano allo stesso nominativo («DL1A8C», «DLIABC»)
    /// contano insieme come ripetizioni.
    /// </summary>
    public Func<IReadOnlyList<string>, CallResolution?>? Resolve { get; set; }
    readonly Dictionary<string, CallResolution?> _resCache = new(StringComparer.Ordinal);

    static readonly string[] Prefixes = { "CQ", "TEST", "QRZ", "DE" };
    readonly List<string> _words = new();
    readonly StringBuilder _cur = new();
    readonly HashSet<string> _reported = new(StringComparer.Ordinal);

    /// <summary>Nominativi riconosciuti finora (dall'ultimo <see cref="Reset"/>), il più recente per ultimo.</summary>
    public IReadOnlyList<string> Recognized => _order;
    readonly List<string> _order = new();

    public void Reset() { _words.Clear(); _cur.Clear(); _reported.Clear(); _order.Clear(); _resCache.Clear(); }

    /// <summary>Testo del decodificatore così come arriva (caratteri, « » tra le parole, «*», «&lt;SK&gt;»…).</summary>
    public List<PickedCall> AddText(string text)
    {
        var res = new List<PickedCall>();
        foreach (var ch in text ?? "")
        {
            if (char.IsWhiteSpace(ch) || ch == '<' || ch == '>')
            {
                if (_cur.Length > 0) { res.AddRange(AddWord(_cur.ToString())); _cur.Clear(); }
                if (ch == '<') _cur.Append('<');   // i prosegni (<SK>, <AR>) non si attaccano ai nominativi
                continue;
            }
            if (_cur.Length > 0 && _cur[0] == '<') continue;
            _cur.Append(char.ToUpperInvariant(ch));
            if (_cur.Length > 24) _cur.Remove(0, _cur.Length - 24);
        }
        return res;
    }

    /// <summary>Una parola intera; restituisce i nominativi riconosciuti adesso (di solito nessuno).</summary>
    public List<PickedCall> AddWord(string word)
    {
        var res = new List<PickedCall>();
        var w = (word ?? "").Trim().ToUpperInvariant();
        if (w.Length == 0) return res;
        // carattere non riconosciuto o prosegno: separatore (con la decodifica guidata una parola con «*» resta: il
        // resolver può riconoscerla, es. «W*WP» → W0WP)
        if (w.StartsWith('<') || w.Contains('*') && (Resolve == null || w.Length < 3 || w.Trim('*').Length < 2)) w = "?";
        else if (w.Length > 1) { w = w.Trim('?', '.', ',', '='); if (w.Length == 0) w = "?"; }   // «QRZ?», «TU.»
        _words.Add(w);
        while (_words.Count > Window) _words.RemoveAt(0);
        foreach (var p in Evaluate())
        {
            if (!_reported.Add(p.Call)) continue;
            _order.Add(p.Call);
            res.Add(p);
        }
        return res;
    }

    /// <summary>La parola è solo CQ/TEST/DE/QRZ (anche ripetuti e incollati: «CQCQ», «CQTEST»).</summary>
    public static bool IsContextWord(string w)
    {
        if (w.Length < 2) return false;
        var rest = w;
        while (rest.Length > 0)
        {
            var p = Prefixes.FirstOrDefault(x => rest.StartsWith(x, StringComparison.Ordinal));
            if (p == null) return false;
            rest = rest[p.Length..];
        }
        return true;
    }

    /// <summary>
    /// Stacca CQ/TEST/QRZ/DE incollati davanti a un nominativo («CQCQW3RJ» → «W3RJ», contesto «CQ»). Si stacca solo se
    /// quel che resta ha la forma di un nominativo (CQ7ABC, portoghese, resta intero).
    /// </summary>
    public static (string Core, string Ctx) StripContext(string w)
    {
        string ctx = "";
        var rest = w;
        for (int guard = 0; guard < 6; guard++)
        {
            var p = Prefixes.FirstOrDefault(x => rest.Length > x.Length + 2 && rest.StartsWith(x, StringComparison.Ordinal));
            if (p == null) break;
            var r = rest[p.Length..];
            if (!SkimmerCalls.IsCall(r) && !Prefixes.Any(x => r.StartsWith(x, StringComparison.Ordinal))) break;
            if (ctx.Length == 0) ctx = p;
            rest = r;
        }
        return SkimmerCalls.IsCall(rest) ? (rest, ctx) : (w, "");
    }

    sealed class Cand
    {
        public readonly HashSet<int> Pos = new(); public string Ctx = "";
        public readonly List<string> Raw = new();   // copie decodificate (con la decodifica guidata)
        public CallResolution? Res;
    }

    CallResolution? SafeResolve(IReadOnlyList<string> copies)
    {
        if (Resolve == null) return null;
        var key = string.Join(" ", copies);
        if (_resCache.TryGetValue(key, out var r)) return r;
        try { r = Resolve(copies); } catch { r = null; }
        if (_resCache.Count > 500) _resCache.Clear();
        _resCache[key] = r;
        return r;
    }

    /// <summary>
    /// Testo che non ha la forma di un nominativo ma che il resolver può provare a correggere: almeno 4 caratteri, cifre e
    /// lettere, e non uno scambio («5NN», «599», «1TN» in numeri abbreviati: lettere solo tra A, N, T, E, O).
    /// </summary>
    static bool Resolvable(string w) => w.Length >= 4 && w.Length <= 14 && w.Any(char.IsDigit)
                                        && w.Any(c => char.IsLetter(c) && "ANTEO".IndexOf(c) < 0);

    /// <summary>
    /// Decodifica guidata: ogni forma decodificata va al nominativo proposto dal resolver (se la correzione è sicura);
    /// le forme che portano allo stesso nominativo si sommano e si risolvono di nuovo insieme (errori in punti diversi).
    /// </summary>
    Dictionary<string, Cand> Merge(Dictionary<string, Cand> cands)
    {
        if (Resolve == null) return cands;
        var res = new Dictionary<string, Cand>(StringComparer.Ordinal);
        foreach (var (raw, c) in cands)
        {
            var r = SafeResolve(new[] { raw });
            bool sure = r != null && r.Changed && !r.Uncertain;
            if (!sure && !SkimmerCalls.IsCall(raw)) continue;   // testo che non è un nominativo e non si corregge con sicurezza
            var target = sure ? r!.Call : raw;
            if (!res.TryGetValue(target, out var m)) res[target] = m = new Cand();
            m.Pos.UnionWith(c.Pos);
            if (m.Ctx.Length == 0) m.Ctx = c.Ctx;
            for (int i = 0; i < c.Pos.Count; i++) m.Raw.Add(raw);
        }
        foreach (var (target, m) in res)
        {
            m.Raw.Sort(StringComparer.Ordinal);
            m.Res = SafeResolve(m.Raw);
        }
        return res;
    }

    /// <summary>Candidati della finestra che superano la prova, il più ripetuto per primo.</summary>
    List<PickedCall> Evaluate()
    {
        var cands = new Dictionary<string, Cand>(StringComparer.Ordinal);
        void Add(string call, int pos, string ctx)
        {
            if (!cands.TryGetValue(call, out var c)) cands[call] = c = new Cand();
            c.Pos.Add(pos);
            if (c.Ctx.Length == 0 && ctx.Length > 0) c.Ctx = ctx;
        }
        for (int i = 0; i < _words.Count; i++)
        {
            var t = _words[i];
            if (t == "?" || IsContextWord(t)) continue;
            var (core, glued) = StripContext(t);
            string ctx = glued;
            if (ctx.Length == 0 && i > 0 && IsContextWord(_words[i - 1])) ctx = ContextName(_words[i - 1]);
            if (ctx.Length == 0 && i > 1 && _words[i - 2] == "CQ" && _words[i - 1] is "DX" or "EU" or "CONTEST" or "IOTA") ctx = "CQ";
            if (SkimmerCalls.IsCall(core)) Add(core, i, ctx);
            // con la decodifica guidata anche un testo che non è un nominativo («TDL1ABC», «W*WP», «DL1ABCTEST»): vale
            // solo se il resolver lo porta con sicurezza a un nominativo (vedi Merge)
            else if (Resolve != null && Resolvable(core)) Add(core, i, ctx);
            // un pezzo spezzato da una pausa troppo lunga: «W3R J», «W3 RJ», «IZ0 JNY»
            if (i + 1 < _words.Count)
            {
                var next = _words[i + 1];
                if (next != "?" && !IsContextWord(next) && next.Length <= 3 && (next.Length <= 2 || core.Length <= 3))
                {
                    var j = core + next;
                    if (j.Length <= 10 && SkimmerCalls.IsCall(j)) Add(j, i, ctx);
                }
            }
        }
        cands = Merge(cands);
        var known = new Dictionary<string, bool?>(StringComparer.Ordinal);
        bool? K(string c) { if (!known.TryGetValue(c, out var k)) known[c] = k = SafeKnown(c); return k; }
        var ok = new List<(string Call, Cand C)>();
        foreach (var (call, c) in cands)
        {
            int n = c.Pos.Count;
            bool ctx = c.Ctx.Length > 0;
            var k = K(call);
            bool pass = k == false ? (n >= 2 && ctx) || n >= 3 : n >= 2 || ctx;
            if (pass) ok.Add((call, c));
        }
        // un pezzo di un nominativo più lungo ripetuto almeno altrettanto (W3R dentro W3RJ) non vale
        ok.RemoveAll(a => cands.Any(b => b.Key.Length > a.Call.Length && b.Key.Contains(a.Call, StringComparison.Ordinal)
                                         && (b.Value.Pos.Count >= a.C.Pos.Count || K(b.Key) == true && K(a.Call) != true)
                                         && (b.Value.Pos.Count >= 2 || b.Value.Ctx.Length > 0)));
        return ok.OrderByDescending(x => x.C.Pos.Count).Select(x =>
        {
            var why = x.C.Ctx.Length > 0 ? x.C.Ctx : "ripetuto";
            if (x.C.Res is not { } r) return (PickedCall?)new PickedCall(x.Call, why, x.C.Pos.Count, K(x.Call));
            // arrivato solo come testo non valido e la prova sulle copie insieme non è sicura: niente
            if (r.Uncertain && x.C.Raw.All(t => !SkimmerCalls.IsCall(t))) return null;
            // il resolver (sulle copie insieme) può ancora preferire un altro nominativo solo se è sicuro; il testo
            // decodificato resta in Decoded
            var call = r.Changed && !r.Uncertain && r.Call.Length > 0 ? r.Call : x.Call;
            var dec = x.C.Raw.GroupBy(t => t).OrderByDescending(g => g.Count()).First().Key;
            bool unsure = call == r.Call ? r.Uncertain : true;
            return new PickedCall(call, why, x.C.Pos.Count, K(call), dec != call ? dec : "", call == r.Call ? r.Confidence : 0.5, unsure);
        }).Where(p => p != null).Select(p => p!).ToList();
    }

    bool? SafeKnown(string c)
    {
        try { return Known?.Invoke(c); } catch { return null; }
    }

    static string ContextName(string w) => w.StartsWith("TEST", StringComparison.Ordinal) || w.Contains("TEST") ? "TEST"
        : w.StartsWith("QRZ", StringComparison.Ordinal) ? "QRZ" : w.StartsWith("DE", StringComparison.Ordinal) ? "DE" : "CQ";
}
