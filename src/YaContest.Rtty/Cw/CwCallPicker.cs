// YA-CONTEST — GPL-3.0-or-later
// Nominativi dal testo del decodificatore CW anche quando arriva sporco: «CQCQW3RJ», «W3R J», «CQW3RJ».
using System.Text;

namespace YaContest.Rtty.Cw;

/// <summary>
/// Nominativo riconosciuto nel testo decodificato. Why = perché vale: «CQ», «TEST», «DE», «QRZ» (chiamato dopo una di
/// queste parole) oppure «ripetuto» (ricevuto più volte); Count = quante volte nella finestra; Known = nei database
/// (MASTER.SCP, call history, log), null se non c'è un database.
/// </summary>
public sealed record PickedCall(string Call, string Why, int Count, bool? Known);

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

    static readonly string[] Prefixes = { "CQ", "TEST", "QRZ", "DE" };
    readonly List<string> _words = new();
    readonly StringBuilder _cur = new();
    readonly HashSet<string> _reported = new(StringComparer.Ordinal);

    /// <summary>Nominativi riconosciuti finora (dall'ultimo <see cref="Reset"/>), il più recente per ultimo.</summary>
    public IReadOnlyList<string> Recognized => _order;
    readonly List<string> _order = new();

    public void Reset() { _words.Clear(); _cur.Clear(); _reported.Clear(); _order.Clear(); }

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
        if (w.Contains('*') || w.StartsWith('<')) w = "?";   // carattere non riconosciuto o prosegno: separatore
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

    sealed class Cand { public readonly HashSet<int> Pos = new(); public string Ctx = ""; }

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
        return ok.OrderByDescending(x => x.C.Pos.Count)
                 .Select(x => new PickedCall(x.Call, x.C.Ctx.Length > 0 ? x.C.Ctx : "ripetuto", x.C.Pos.Count, K(x.Call))).ToList();
    }

    bool? SafeKnown(string c)
    {
        try { return Known?.Invoke(c); } catch { return null; }
    }

    static string ContextName(string w) => w.StartsWith("TEST", StringComparison.Ordinal) || w.Contains("TEST") ? "TEST"
        : w.StartsWith("QRZ", StringComparison.Ordinal) ? "QRZ" : w.StartsWith("DE", StringComparison.Ordinal) ? "DE" : "CQ";
}
