// YA-CONTEST — GPL-3.0-or-later
// Incrocio dei log di un contest: ogni QSO si cerca nel log del corrispondente e si confrontano nominativo e scambio.
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.Core.LogCheck;

public enum QsoVerdict
{
    /// <summary>Trovato nell'altro log, tutto uguale.</summary>
    Good,
    /// <summary>L'altra stazione non ha mandato il log: non si può controllare, il QSO vale.</summary>
    Unverified,
    /// <summary>Nominativo copiato male: il QSO è nel log di una stazione dal nominativo quasi uguale.</summary>
    BadCall,
    /// <summary>Scambio ricevuto diverso da quello trasmesso.</summary>
    BadExchange,
    /// <summary>L'altra stazione ha mandato il log ma il QSO non c'è.</summary>
    NotInLog,
    /// <summary>Le due stazioni l'hanno scritto su bande diverse.</summary>
    BandMismatch,
    /// <summary>C'è, ma con un'ora troppo diversa: vale, con un avviso.</summary>
    TimeOff,
    /// <summary>Fuori dall'orario del contest o non ammesso dal regolamento.</summary>
    NotAllowed,
    Dupe,
}

public sealed record CheckedQso(Qso Qso, QsoVerdict Verdict, string Detail)
{
    /// <summary>Parole copiate male (nominativo o campi dello scambio): trasmesso e scritto.</summary>
    public IReadOnlyList<(string Sent, string Got)> Miscopied { get; init; } = Array.Empty<(string, string)>();
    /// <summary>Il QSO si toglie dal punteggio.</summary>
    public bool Removed => Verdict is QsoVerdict.BadCall or QsoVerdict.BadExchange or QsoVerdict.NotInLog or QsoVerdict.BandMismatch or QsoVerdict.NotAllowed;
}

public sealed class CheckOptions
{
    /// <summary>Differenza d'orario ammessa fra i due log.</summary>
    public int ToleranceMinutes { get; set; } = 10;
    /// <summary>Punti tolti in più per ogni QSO annullato, in multipli dei punti di quel QSO (0 = si perde solo il QSO).</summary>
    public double Penalty { get; set; }
    public DateTime? StartUtc { get; set; }
    public DateTime? EndUtc { get; set; }
}

/// <summary>Esito di una stazione.</summary>
public sealed class StationResult
{
    public StationLog Log { get; init; } = new();
    public ScoringEngine Engine { get; init; } = null!;
    public List<CheckedQso> Qsos { get; init; } = new();
    /// <summary>Punteggio ricalcolato su tutto il log, prima del controllo.</summary>
    public ScoreResult Raw { get; init; } = new();
    /// <summary>Punteggio coi soli QSO buoni.</summary>
    public ScoreResult Final { get; init; } = new();
    public long FinalScore { get; init; }
    public int Removed => Qsos.Count(q => q.Removed);
    public int Verified => Qsos.Count(q => q.Verdict is not (QsoVerdict.Unverified or QsoVerdict.Dupe or QsoVerdict.NotAllowed));
    /// <summary>QSO annullati sul totale, in percento.</summary>
    public double ErrorPct => Qsos.Count == 0 ? 0 : 100.0 * Removed / Qsos.Count;
    /// <summary>Stazioni che hanno copiato male questo nominativo: nominativo scritto → quante volte.</summary>
    public Dictionary<string, int> MiscopiedAs { get; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class CrossCheck
{
    readonly ContestDefinition _def; readonly CtyDat? _cty; readonly CheckOptions _o;
    readonly List<StationLog> _logs;
    readonly Dictionary<string, StationLog> _byCall = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<StationLog, ILookup<string, Qso>> _worked = new();
    readonly Dictionary<Qso, StationLog> _owner = new(ReferenceEqualityComparer.Instance);
    readonly Dictionary<Qso, Qso> _pair = new(ReferenceEqualityComparer.Instance);
    readonly Dictionary<StationLog, ScoringEngine> _eng = new();
    ILookup<string, Qso> _whoWorked = null!;

    CrossCheck(ContestDefinition def, CtyDat? cty, List<StationLog> logs, CheckOptions o) { _def = def; _cty = cty; _logs = logs; _o = o; }

    /// <summary>Controlla tutti i log. Con un log solo non c'è niente da incrociare: resta il punteggio ricalcolato.</summary>
    public static List<StationResult> Run(ContestDefinition def, CtyDat? cty, IReadOnlyList<StationLog> logs, CheckOptions? o = null)
    {
        var x = new CrossCheck(def, cty, logs.ToList(), o ?? new CheckOptions());
        return x.Go();
    }

    static string Up(string s) => s.Trim().ToUpperInvariant();
    static string Group(Mode m) => RateStats.ModeKey(m) is var k && k is "PSK" or "DIGI" ? "DIGI" : RateStats.ModeKey(m);

    List<StationResult> Go()
    {
        foreach (var l in _logs)
        {
            LogFolder.FillFromSent(l, _def, _cty);
            _byCall[l.Call] = l; _eng[l] = new ScoringEngine(_def, l.Me, _cty) { BestClockHours = RulesChecker.BestClockHours(_def, l.Category), Hours = CountedHours.For(_def, l.Category) };
            foreach (var q in l.Qsos) { q.Call = Up(q.Call); _owner[q] = l; }
            _worked[l] = l.Qsos.ToLookup(q => q.Call, StringComparer.OrdinalIgnoreCase);
        }
        _whoWorked = _logs.SelectMany(l => l.Qsos).ToLookup(q => q.Call, StringComparer.OrdinalIgnoreCase);
        var tol = TimeSpan.FromMinutes(_o.ToleranceMinutes);

        // 1) coppie sicure: ciascuno ha l'altro, stessa banda e modo, dal più vicino in orario
        var cand = new List<(TimeSpan D, Qso A, Qso B)>();
        foreach (var a in _logs)
            foreach (var q in a.Qsos)
                if (_byCall.TryGetValue(q.Call, out var b) && string.CompareOrdinal(a.Call, b.Call) < 0)
                    foreach (var p in _worked[b][a.Call])
                        if (p.Band == q.Band && Group(p.Mode) == Group(q.Mode) && (p.TimeUtc - q.TimeUtc).Duration() is var d && d <= tol) cand.Add((d, q, p));
        foreach (var (_, q, p) in cand.OrderBy(c => c.D).ThenBy(c => c.A.TimeUtc))
            if (!_pair.ContainsKey(q) && !_pair.ContainsKey(p)) { _pair[q] = p; _pair[p] = q; }

        var res = new List<StationResult>();
        var miscopied = new List<(StationLog Who, string As)>();
        foreach (var l in _logs)
        {
            var eng = _eng[l];
            var raw = eng.Score(l.Qsos, l.Qtcs);
            var dupes = l.Qsos.Where(q => q.IsDupe).ToHashSet<Qso>(ReferenceEqualityComparer.Instance);
            var pts = l.Qsos.ToDictionary(q => q, q => q.Points, ReferenceEqualityComparer.Instance);
            var chk = l.Qsos.Select(q => Judge(l, q, tol, dupes.Contains(q), miscopied)).ToList();
            // un doppio di un QSO annullato torna buono: il motore rifà il conto sui QSO rimasti
            var keep = chk.Where(c => !c.Removed && !c.Qso.XQso).Select(c => c.Qso).ToList();
            var fin = chk.Any(c => c.Removed) ? eng.Score(keep, l.Qtcs) : raw;
            long pen = (long)Math.Round(_o.Penalty * chk.Where(c => c.Removed && c.Verdict != QsoVerdict.NotAllowed).Sum(c => pts[c.Qso]));
            long score = fin.Points > 0 ? (long)Math.Round(fin.Score * Math.Max(0, fin.Points - pen) / (double)fin.Points) : fin.Score;
            res.Add(new StationResult { Log = l, Engine = eng, Qsos = chk, Raw = raw, Final = fin, FinalScore = score });
        }
        foreach (var (who, bad) in miscopied)
            if (res.FirstOrDefault(r => r.Log == who) is { } r) r.MiscopiedAs[bad] = r.MiscopiedAs.GetValueOrDefault(bad) + 1;
        return res.OrderByDescending(r => r.FinalScore).ThenBy(r => r.Log.Call, StringComparer.Ordinal).ToList();
    }

    CheckedQso Judge(StationLog l, Qso q, TimeSpan tol, bool dupe, List<(StationLog, string)> miscopied)
    {
        if (q.XQso && q.Call is "ERROR" or "") return new(q, QsoVerdict.Unverified, Lang.T("segnato ERROR da chi l'ha mandato: non conta"));
        if (_o.StartUtc is DateTime s && q.TimeUtc < s.AddMinutes(-1) || _o.EndUtc is DateTime e && q.TimeUtc > e.AddMinutes(1)) return new(q, QsoVerdict.NotAllowed, Lang.T("fuori dall'orario del contest"));
        if (_def.Bands.Count > 0 && !_def.Bands.Contains(q.Band)) return new(q, QsoVerdict.NotAllowed, Lang.T("banda non prevista dal contest"));
        if (_eng[l].ForbiddenReason(q) is { Length: > 0 } why) return new(q, QsoVerdict.NotAllowed, Lang.T(why));
        if (_pair.TryGetValue(q, out var p))
        {
            if (dupe) return new(q, QsoVerdict.Dupe, "");
            var diff = CompareExchange(l, q, _owner[p], p, out var wrong);
            return diff.Length > 0 ? new(q, QsoVerdict.BadExchange, diff) { Miscopied = wrong } : new(q, QsoVerdict.Good, "");
        }
        // il QSO c'è nel log di una stazione dal nominativo quasi uguale, che non l'ha già abbinato ad altri
        Qso? near = null; int best = 3;
        foreach (var x in _whoWorked[l.Call])
        {
            var o = _owner[x];
            if (o == l || _pair.ContainsKey(x) || x.Band != q.Band || Group(x.Mode) != Group(q.Mode) || (x.TimeUtc - q.TimeUtc).Duration() > tol) continue;
            int d = CallDistance.Of(o.Call, q.Call);
            if (d > 0 && d < best) { best = d; near = x; }
        }
        if (near != null)
        {
            _pair[near] = q; _pair[q] = near;
            miscopied.Add((_owner[near], q.Call));
            return new(q, QsoVerdict.BadCall, _owner[near].Call) { Miscopied = new[] { (_owner[near].Call, q.Call) } };
        }
        if (dupe) return new(q, QsoVerdict.Dupe, "");
        if (!_byCall.TryGetValue(q.Call, out var b)) return new(q, QsoVerdict.Unverified, "");
        if (b == l) return new(q, QsoVerdict.NotAllowed, Lang.T("QSO col proprio nominativo"));
        // l'altro mi ha copiato male: il mio QSO è buono
        foreach (var x in b.Qsos)
            if (x.Band == q.Band && !_pair.ContainsKey(x) && !_byCall.ContainsKey(x.Call) && Group(x.Mode) == Group(q.Mode) && (x.TimeUtc - q.TimeUtc).Duration() <= tol && CallDistance.Of(x.Call, l.Call) is 1 or 2)
            {
                var diff = CompareExchange(l, q, b, x, out var wrong);
                return diff.Length > 0 ? new(q, QsoVerdict.BadExchange, diff) { Miscopied = wrong } : new(q, QsoVerdict.Good, "");
            }
        var other = _worked[b][l.Call].Where(x => !_pair.ContainsKey(x)).OrderBy(x => (x.TimeUtc - q.TimeUtc).Duration()).ToList();
        if (other.FirstOrDefault(x => x.Band != q.Band && (x.TimeUtc - q.TimeUtc).Duration() <= tol) is { } elsewhere) return new(q, QsoVerdict.BandMismatch, elsewhere.Band);
        if (other.FirstOrDefault(x => x.Band == q.Band && Group(x.Mode) == Group(q.Mode) && (x.TimeUtc - q.TimeUtc).Duration() <= TimeSpan.FromMinutes(70)) is { } late)
        {
            _pair[q] = late; _pair[late] = q;
            var diff = CompareExchange(l, q, b, late, out var wrong);
            return diff.Length > 0 ? new(q, QsoVerdict.BadExchange, diff) { Miscopied = wrong } : new(q, QsoVerdict.TimeOff, late.TimeUtc.ToString("HH:mm"));
        }
        return new(q, QsoVerdict.NotInLog, "");
    }

    /// <summary>Differenze fra lo scambio che ho scritto e quello che l'altro ha trasmesso: «progressivo: scritto 012, trasmesso 013»; "" se uguali. L'RST non conta.</summary>
    string CompareExchange(StationLog a, Qso q, StationLog b, Qso p, out List<(string Sent, string Got)> wrong)
    {
        wrong = new();
        var fields = _eng[a].FieldsFor(q.Call, q.RcvdExch);
        var got = q.RcvdExch.Select(Up).ToArray();
        var sent = p.SentExch.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Up).ToArray();
        if (sent.Length == 0) return "";
        var bad = new List<string>();
        for (int i = 0; i < fields.Count && i < got.Length; i++)
        {
            var f = fields[i];
            if (f.Kind == "rst" || got[i].Length == 0 && f.Optional) continue;
            // stesso posto, oppure ovunque nello scambio (campi facoltativi saltati)
            // (sigle equivalenti nel contest, es. NF e NL: la stessa cosa)
            var mine = f.Canonical(got[i]);
            if (i < sent.Length && Same(f.Kind, mine, f.Canonical(sent[i])) || sent.Any(x => Same(f.Kind, mine, f.Canonical(x)))) continue;
            var tx = fields.Count == sent.Length ? sent[i] : string.Join(" ", sent.Skip(1));
            // gli zeri davanti ai numeri non sono caratteri copiati male
            if (fields.Count == sent.Length) wrong.Add((Bare(sent[i]), Bare(got[i])));
            bad.Add(Lang.T($"{(f.Label.Length > 0 ? f.Label : f.Id)}: scritto {(got[i].Length > 0 ? got[i] : "—")}, trasmesso {tx}"));
        }
        return string.Join("; ", bad);
    }

    static string Bare(string s) => s.Length > 0 && s.All(char.IsDigit) && s.TrimStart('0') is { Length: > 0 } n ? n : s;

    static bool Same(string kind, string a, string b)
    {
        if (a == b) return true;
        if (a.Length == 0 || b.Length == 0) return false;
        switch (kind)
        {
            case "serial" or "cqzone" or "ituzone" or "number" or "year":
                return int.TryParse(ScoringEngine.CutNumbers(a), out var x) && int.TryParse(ScoringEngine.CutNumbers(b), out var y) && x == y;
            case "locator" or "locator4":
                int n = Math.Min(a.Length, b.Length); return n >= 4 && a[..n] == b[..n];
            case "iota": return Data.Iota.Normalize(a) is { } i && i == Data.Iota.Normalize(b);
            case "power": return ScoringEngine.CutNumbers(a.Replace("K", "000").Replace("W", "")) == ScoringEngine.CutNumbers(b.Replace("K", "000").Replace("W", ""));
            default: return int.TryParse(a, out var p) && int.TryParse(b, out var q) && p == q;
        }
    }

    /// <summary>Nome dell'esito per rapporti e pagine.</summary>
    public static string NameOf(QsoVerdict v) => v switch
    {
        QsoVerdict.Good => "confermato", QsoVerdict.Unverified => "non verificabile", QsoVerdict.BadCall => "nominativo errato", QsoVerdict.BadExchange => "scambio errato",
        QsoVerdict.NotInLog => "non nell'altro log", QsoVerdict.BandMismatch => "banda diversa", QsoVerdict.TimeOff => "orario diverso", QsoVerdict.NotAllowed => "non ammesso", _ => "doppio",
    };

    /// <summary>Rapporto privato da mandare alla sola stazione interessata.</summary>
    public static string Report(StationResult r, string contest)
    {
        var sb = new System.Text.StringBuilder(); void L(string s = "") => sb.Append(s).Append("\r\n");
        L(Lang.T($"{r.Log.Call} — {contest}: rapporto del controllo")); L();
        L(Lang.T($"QSO nel log: {r.Qsos.Count}")); L(Lang.T($"Punteggio dichiarato: {r.Log.Claimed?.ToString() ?? "—"}"));
        L(Lang.T($"Punteggio ricalcolato: {r.Raw.Score}")); L(Lang.T($"Punteggio dopo il controllo: {r.FinalScore}")); L(Lang.T($"QSO annullati: {r.Removed} ({r.ErrorPct:0.0} %)")); L();
        foreach (var g in r.Qsos.GroupBy(q => q.Verdict).OrderBy(g => g.Key)) L($"{Lang.T(NameOf(g.Key)),-28} {g.Count(),6}");
        foreach (var g in r.Qsos.Where(q => q.Removed || q.Verdict == QsoVerdict.TimeOff).GroupBy(q => q.Verdict).OrderBy(g => g.Key))
        {
            L(); L("== " + Lang.T(NameOf(g.Key)));
            foreach (var c in g.OrderBy(x => x.Qso.TimeUtc))
                L($"{c.Qso.TimeUtc:yyyy-MM-dd HH:mm}  {c.Qso.Band,-5} {c.Qso.Mode,-5} {c.Qso.Call,-12} {string.Join(" ", c.Qso.RcvdExch),-20} {(c.Verdict == QsoVerdict.BadCall ? "→ " : "")}{c.Detail}".TrimEnd());
        }
        if (r.MiscopiedAs.Count > 0)
        {
            L(); L("== " + Lang.T("Il tuo nominativo copiato male da altri"));
            foreach (var kv in r.MiscopiedAs.OrderByDescending(k => k.Value)) L($"{kv.Key,-12} {kv.Value}");
        }
        var cw = CopyErrors.Count(r.Qsos);
        if (cw.Count > 0)
        {
            L(); L("== " + Lang.T("Caratteri CW copiati male (trasmesso → scritto)"));
            foreach (var (e, n) in cw.Take(20)) L($"{CopyErrors.Show(e.Sent),-9} → {CopyErrors.Show(e.Got),-9} {n,4}");
        }
        if (r.Log.Errors.Count > 0) { L(); L("== " + Lang.T("Righe del log non lette")); foreach (var e in r.Log.Errors.Take(200)) L(Lang.T(e)); }
        return sb.ToString();
    }
}
