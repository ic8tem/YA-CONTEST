// YA-CONTEST — GPL-3.0-or-later
// Punteggio degli overlay con un limite di ore (CQ WW e CQ WPX «Classic»: una radio, niente assistenza, al massimo 24
// delle 48 ore con pause di almeno 60 minuti; se il log ne ha di più «only the first 24 hours will be counted for the
// overlay score»). Si calcola solo se l'operatore dichiara l'overlay nella categoria; il Cabrillo resta com'è.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public sealed class OverlayScoreResult
{
    /// <summary>La categoria overlay del regolamento (es. OVL-CLASSIC).</summary>
    public CategoryRule Category { get; init; } = new();
    /// <summary>Nome dell'overlay come nel Cabrillo (es. CLASSIC).</summary>
    public string Overlay { get; init; } = "";
    public ScoreResult Score { get; init; } = new();
    public double MaxHours { get; init; }
    public int MinOffMinutes { get; init; }
    /// <summary>Minuti di attività di tutto il log (col metodo dei log checker).</summary>
    public int OnMinutes { get; init; }
    /// <summary>Fine delle ore che contano (fine del minuto in cui si arriva al limite); null = log entro il limite.</summary>
    public DateTime? CutoffUtc { get; init; }
    /// <summary>QSO del log (doppi compresi) dopo il limite, esclusi dal punteggio dell'overlay.</summary>
    public int ExcludedQsos { get; init; }

    /// <summary>"Classic (prime 24 h di attività): 123.456 — 30 QSO dopo le 14:32 UTC non contano".</summary>
    public string Text(IFormatProvider? fmt = null)
    {
        var name = Overlay.Length > 0 ? char.ToUpperInvariant(Overlay[0]) + Overlay[1..].ToLowerInvariant() : "Overlay";
        var s = $"{name} (prime {MaxHours:0.#} h di attività): {Score.Score.ToString("N0", fmt)}";
        if (CutoffUtc is DateTime c) s += $" — {ExcludedQsos} QSO dopo le {c:HH:mm} UTC del {c:dd/MM} non contano";
        else s += $" — {TimeReport.Hm(OnMinutes)} h di attività, entro il limite";
        return s;
    }
}

public static class OverlayScore
{
    /// <summary>Overlay dichiarato nella categoria (parola Cabrillo, es. CLASSIC) che nel regolamento ha un limite di ore; null se non c'è.</summary>
    public static CategoryRule? DeclaredHourOverlay(ContestDefinition def, string cabrilloCategory)
    {
        if (def.Rules?.Categories is not { Count: > 0 } cats || string.IsNullOrWhiteSpace(cabrilloCategory)) return null;
        var words = cabrilloCategory.ToUpperInvariant().Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries).ToHashSet();
        bool multi = words.Any(w => w.StartsWith("MULTI", StringComparison.Ordinal));   // gli overlay dei singoli operatori non valgono per i multi
        return cats.FirstOrDefault(c => !string.IsNullOrEmpty(c.Overlay) && c.MaxOperatingHours is > 0 && words.Contains(c.Overlay!.ToUpperInvariant())
            && !(multi && c.Operator?.StartsWith("SINGLE", StringComparison.OrdinalIgnoreCase) == true));
    }

    /// <summary>
    /// Punteggio dell'overlay dichiarato: le ore di attività si contano come nella finestra «Ore di attività e pause»
    /// (minuti con QSO, pause valide solo se lunghe almeno la pausa minima dell'overlay) e contano solo i QSO fino a quando
    /// si arriva al limite. Null se nella categoria non c'è un overlay con limite di ore. Il motore passato non cambia:
    /// il calcolo si fa su un gemello e su copie dei QSO.
    /// </summary>
    public static OverlayScoreResult? Compute(ScoringEngine engine, IReadOnlyList<Qso> log, string cabrilloCategory,
        IEnumerable<Qtc>? qtcs = null, DateTime? startOverrideUtc = null)
    {
        var def = engine.Def;
        var ovl = DeclaredHourOverlay(def, cabrilloCategory);
        if (ovl == null) return null;
        var lim = TimeLimits.For(def, cabrilloCategory);   // ore e pause sono già quelle dell'overlay
        lim.TenMinuteRule = false; lim.MaxBandChangesPerHour = null;
        var qtcList = qtcs?.ToList() ?? new List<Qtc>();
        // contest finito: l'ora attuale non conta, conta solo dove stanno i QSO
        var now = log.Count > 0 ? log.Max(q => q.TimeUtc).AddDays(30) : DateTime.UtcNow;
        var rep = OperatingTimeCalc.Compute(lim, log, qtcList.Select(t => t.TimeUtc), null, now, startOverrideUtc);
        var cut = rep.LimitReachedAtUtc is DateTime c && rep.QsosAfterLimit > 0 ? c : (DateTime?)null;
        var kept = log.Where(q => cut == null || q.TimeUtc < cut).Select(Copy).ToList();
        var score = engine.Twin().Score(kept, qtcList.Where(t => cut == null || t.TimeUtc < cut));
        return new OverlayScoreResult
        {
            Category = ovl, Overlay = ovl.Overlay ?? "", Score = score, MaxHours = ovl.MaxOperatingHours ?? 0, MinOffMinutes = lim.MinOffMinutes,
            OnMinutes = rep.OnMinutes, CutoffUtc = cut, ExcludedQsos = cut == null ? 0 : log.Count(q => q.TimeUtc >= cut),
        };
    }

    /// <summary>Copia dei dati del QSO (non dei campi calcolati): il punteggio dell'overlay non tocca il log.</summary>
    internal static Qso Copy(Qso q) => new()
    {
        Id = q.Id, TimeUtc = q.TimeUtc, FreqKHz = q.FreqKHz, Band = q.Band, Mode = q.Mode, Call = q.Call, SentRst = q.SentRst, SentExch = q.SentExch,
        RcvdRst = q.RcvdRst, RcvdExch = q.RcvdExch, RcvdAs = q.RcvdAs, MyRefs = q.MyRefs, SentNr = q.SentNr, Operator = q.Operator, Radio = q.Radio, IsRun = q.IsRun, Comment = q.Comment, Station = q.Station, XQso = q.XQso,
    };
}
