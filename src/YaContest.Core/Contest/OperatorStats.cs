// YA-CONTEST — GPL-3.0-or-later
// Statistiche per operatore: QSO, punti, moltiplicatori nuovi, ore di attività e rate migliore di ognuno, per la finestra del rate e per il
// riepilogo. Si leggono i campi già calcolati dal motore (doppi, punti, NewMults): il moltiplicatore è del QSO che lo ha preso per primo in
// ordine di tempo, e correggendo o togliendo un QSO il motore ricalcola tutto. Così i totali sono quelli del contest.
using System.Text;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>I numeri di un operatore. I QSO, i punti e i rate non comprendono doppi e X-QSO; le ore sì, come in <see cref="OperatingTimeCalc"/>.</summary>
/// <param name="Operator">Nominativo; vuoto = QSO senza operatore.</param>
public sealed record OperatorRow(string Operator, int Qsos, long Points, int Mults, int OnMinutes, RateValue Best60Min, RateValue Best10Min, DateTime FirstUtc, DateTime LastUtc)
{
    public const string NotGiven = "non indicato";
    public string Name => Operator.Length > 0 ? Operator : NotGiven;
}

/// <summary>La tabella per operatore di un log. Solo dati: la usano la finestra del rate e il riepilogo, e può usarla qualunque altro file.</summary>
public sealed class OperatorStats
{
    /// <summary>Chi ha più QSO davanti; i QSO senza operatore in fondo.</summary>
    public IReadOnlyList<OperatorRow> Rows { get; private init; } = Array.Empty<OperatorRow>();
    /// <summary>Tutto il log: QSO, punti e moltiplicatori sono la somma delle righe; ore e rate sono quelli della stazione, non la somma.</summary>
    public OperatorRow Total { get; private init; } = new("", 0, 0, 0, 0, RateValue.None, RateValue.None, default, default);
    /// <summary>Minuti senza QSO che fanno una pausa.</summary>
    public int MinOffMinutes { get; private init; }
    /// <summary>C'è qualcosa da dividere: con un operatore solo la tabella non serve.</summary>
    public bool Any => Rows.Count > 1;

    /// <param name="log">Il log già passato dal motore, con i QSO di tutte le postazioni.</param>
    /// <param name="minOff">Vedi <see cref="OperatingTimeCalc.MinOff"/>.</param>
    /// <param name="period">Inizio e fine della gara: fuori di lì non ci sono ore di attività. Null = tutto il log.</param>
    /// <param name="operatorOf">Di chi è un QSO; null = quello scritto nel QSO.</param>
    public static OperatorStats Compute(IReadOnlyCollection<Qso> log, int minOff, (DateTime Start, DateTime End)? period = null, Func<Qso, string>? operatorOf = null)
    {
        if (log.Count == 0) return new() { MinOffMinutes = minOff };
        // «?» è un QSO arrivato da un'altra postazione senza dire chi l'ha fatto
        string Of(Qso q) => (operatorOf?.Invoke(q) ?? q.Operator ?? "").Trim().ToUpperInvariant() is var o && o == "?" ? "" : o;
        OperatorRow Row(string op, IReadOnlyCollection<Qso> qs)
        {
            var ok = qs.Where(q => q.Counts).ToList();
            var times = ok.Select(q => q.TimeUtc).OrderBy(t => t).ToList();
            return new(op, ok.Count, ok.Sum(q => (long)q.Points), ok.Sum(q => q.NewMults.Count), OperatingTimeCalc.ActiveMinutes(qs.Select(q => q.TimeUtc), minOff, period),
                RateStats.Best(times, 60), RateStats.Best(times, 10), qs.Min(q => q.TimeUtc), qs.Max(q => q.TimeUtc));
        }
        var rows = log.GroupBy(Of).Select(g => Row(g.Key, g.ToList())).OrderBy(r => r.Operator.Length == 0).ThenByDescending(r => r.Qsos).ThenBy(r => r.Operator, StringComparer.Ordinal).ToList();
        return new() { Rows = rows, Total = Row("", log), MinOffMinutes = minOff };
    }

    /// <summary>La tabella di un log aperto, con le pause e l'orario del suo regolamento.</summary>
    public static OperatorStats Of(ScoringEngine engine, IReadOnlyCollection<Qso> log, string category, DateTime? startOverrideUtc = null)
    {
        var def = engine.Def;
        var lim = TimeLimits.For(def, category, null, engine.MyTypes);
        // nei contest a tornate fra una e l'altra c'è già la pausa
        var period = def.IsStationLog || ContestRounds.Any(def) ? null : ContestPeriod.Find(def, category, log, startOverrideUtc);
        return Compute(log, OperatingTimeCalc.MinOff(lim), period, engine.Group == null ? null : engine.OperatorOf);
    }

    /// <summary>Come si contano le ore, in una riga.</summary>
    public string HoursNote => $"Ore: dal primo all'ultimo QSO di ognuno, tolte le pause di almeno {MinOffMinutes} minuti senza suoi QSO; nel totale sono quelle della stazione, non la somma.";

    /// <summary>Le altre cose da sapere per far tornare i totali col punteggio; vuoto se tornano già.</summary>
    /// <param name="ownCalls">Ognuno opera col suo nominativo (IAC): i punteggi sono separati.</param>
    public List<string> Notes(ScoreResult score, bool ownCalls)
    {
        var l = new List<string>();
        if (ownCalls) l.Add("Qui ognuno ha il suo log e il suo punteggio: il totale è solo la somma.");
        else if (Math.Abs(score.Mults - Total.Mults) > 0.001)
            l.Add($"Nel punteggio i moltiplicatori valgono {score.Mults:0.#}, con i pesi e le aggiunte del regolamento; qui ogni moltiplicatore nuovo conta uno.");
        if (score.Qtcs > 0) l.Add("I QTC non dicono chi li ha fatti: non sono divisi per operatore.");
        return l;
    }

    /// <summary>«72/h», e vuoto se non ha QSO che contano.</summary>
    public static string Rate(RateValue r) => r.Qsos > 0 ? $"{r.PerHour:0}/h" : "";

    public static readonly IReadOnlyList<string> Heads = new[] { "Operatore", "QSO", "Punti", "Molt. nuovi", "Ore", "Migliori 60 min", "Migliori 10 min" };

    /// <summary>La tabella per il riepilogo di testo, intestazione e totale compresi; vuota con un operatore solo.</summary>
    public string Text()
    {
        if (!Any) return "";
        int w = Math.Max(Heads[0].Length, Rows.Max(r => r.Name.Length));
        var sb = new StringBuilder();
        void Line(params string[] c)
        {
            sb.Append(c[0].PadRight(w));
            for (int i = 1; i < c.Length; i++) sb.Append("  ").Append(c[i].PadLeft(Math.Max(Heads[i].Length, 7)));
            sb.AppendLine();
        }
        void Row(string name, OperatorRow r) => Line(name, $"{r.Qsos}", $"{r.Points}", $"{r.Mults}", TimeReport.Hm(r.OnMinutes), Rate(r.Best60Min), Rate(r.Best10Min));
        Line(Heads.ToArray());
        foreach (var r in Rows) Row(r.Name, r);
        Row("Totale", Total);
        return sb.ToString();
    }
}
