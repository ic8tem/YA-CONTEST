// YA-CONTEST — GPL-3.0-or-later
// Confronto fra 2–4 log dello stesso contest: chi era avanti e quando, moltiplicatori che ad altri non sono sfuggiti,
// stazioni collegate da uno solo. Vale anche per lo stesso nominativo in anni diversi.
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.LogCheck;

/// <summary>Un moltiplicatore che manca a una stazione e che almeno un'altra ha.</summary>
/// <param name="Band">Banda su cui manca; "" se il moltiplicatore non è per banda.</param>
/// <param name="Who">Chi l'ha, con ora, banda e nominativo del primo collegamento.</param>
public sealed record MissingMult(string Mult, string Band, IReadOnlyList<(string Log, Qso Qso)> Who);

public sealed class ComparedLog
{
    public string Name { get; init; } = "";
    public StationLog Log { get; init; } = new();
    /// <summary>QSO buoni in ordine di tempo, senza doppi.</summary>
    public List<Qso> Qsos { get; init; } = new();
    public ScoreResult Score { get; init; } = new();
    /// <summary>Quanto spostare gli orari per sovrapporre anni diversi.</summary>
    public TimeSpan Shift { get; init; }
    public int[] QsosByHour { get; set; } = Array.Empty<int>();
    public long[] ScoreByHour { get; set; } = Array.Empty<long>();
    /// <summary>Nominativi che nessun altro dei log confrontati ha.</summary>
    public int OnlyHere { get; set; }
    /// <summary>Somma delle pause di almeno 30 minuti.</summary>
    public TimeSpan Breaks { get; set; }
    public List<MissingMult> Missing { get; } = new();
}

public static class LogCompare
{
    public const int Max = 4;
    public static readonly TimeSpan Break = TimeSpan.FromMinutes(30);

    public static List<ComparedLog> Run(ContestDefinition def, CtyDat? cty, IReadOnlyList<StationLog> logs, out DateTime t0)
    {
        var first = logs[0].Qsos.Min(q => q.TimeUtc);
        t0 = DateTime.MaxValue; var res = new List<ComparedLog>(); var got = new List<Dictionary<(string, string), Qso>>(); var engines = new List<ScoringEngine>();
        bool years = logs.Select(l => l.Call).Distinct(StringComparer.OrdinalIgnoreCase).Count() < logs.Count;
        foreach (var l in logs)
        {
            LogFolder.FillFromSent(l, def, cty);
            foreach (var q in l.Qsos) q.Call = q.Call.Trim().ToUpperInvariant();
            l.Qsos.Sort((a, b) => a.TimeUtc.CompareTo(b.TimeUtc));
            var eng = l.Engine(def, cty); var sc = eng.Score(l.Qsos, l.Qtcs);
            // edizioni diverse: si tolgono i giorni interi, così sabato resta sotto sabato
            var days = Math.Round((l.Qsos[0].TimeUtc - first).TotalDays); var shift = Math.Abs(days) < 5 ? TimeSpan.Zero : TimeSpan.FromDays(-days);
            var c = new ComparedLog { Name = years ? $"{l.Call} {l.Qsos[0].TimeUtc:yyyy}" : l.Call, Log = l, Score = sc, Shift = shift, Qsos = l.Qsos.Where(q => !q.IsDupe && !q.XQso).ToList() };
            for (int i = 1; i < c.Qsos.Count; i++) if (c.Qsos[i].TimeUtc - c.Qsos[i - 1].TimeUtc is var gap && gap >= Break) c.Breaks += gap;
            var m = new Dictionary<(string, string), Qso>();
            foreach (var q in c.Qsos) foreach (var x in q.NewMults) m.TryAdd((x, Scope(def, x, q)), q);
            got.Add(m); res.Add(c); engines.Add(eng);
            var start = l.Qsos[0].TimeUtc + shift; if (start < t0) t0 = start;
        }
        t0 = new DateTime(t0.Year, t0.Month, t0.Day, t0.Hour, 0, 0, DateTimeKind.Utc);
        var from = t0; int hours = Math.Clamp((int)Math.Floor(res.Max(c => (c.Log.Qsos[^1].TimeUtc + c.Shift - from).TotalHours)) + 1, 1, 24 * 9);
        for (int i = 0; i < res.Count; i++)
        {
            var c = res[i]; c.QsosByHour = new int[hours]; c.ScoreByHour = new long[hours]; int n = 0, done = -1; long last = 0;
            for (int h = 0; h < hours; h++)
            {
                var end = from.AddHours(h + 1) - c.Shift;
                while (n < c.Qsos.Count && c.Qsos[n].TimeUtc < end) n++;
                if (n != done) { last = n == 0 ? 0 : engines[i].Score(c.Qsos.Take(n).ToList(), c.Log.Qtcs.Where(t => t.TimeUtc < end)).Score; done = n; }
                c.QsosByHour[h] = n; c.ScoreByHour[h] = last;
            }
            engines[i].Score(c.Log.Qsos, c.Log.Qtcs);   // i calcoli parziali hanno cambiato punti e moltiplicatori dei QSO
            var others = res.Where((_, k) => k != i).SelectMany(o => o.Qsos).Select(q => q.Call).ToHashSet(StringComparer.OrdinalIgnoreCase);
            c.OnlyHere = c.Qsos.Select(q => q.Call).Distinct(StringComparer.OrdinalIgnoreCase).Count(x => !others.Contains(x));
            foreach (var key in got.Where((_, k) => k != i).SelectMany(d => d.Keys).Distinct().Where(k => !got[i].ContainsKey(k)))
            {
                // chi l'ha solo per aver collegato questa stazione (la propria isola, la propria zona) non conta: da sé non ci si collega
                var who = got.Select((d, k) => (k, q: d.GetValueOrDefault(key))).Where(x => x.q != null && !x.q.Call.Equals(c.Log.Call, StringComparison.OrdinalIgnoreCase)).Select(x => (res[x.k].Name, x.q!)).ToList();
                if (who.Count > 0) c.Missing.Add(new MissingMult(key.Item1, key.Item2, who));
            }
            c.Missing.Sort((a, b) => b.Who.Count != a.Who.Count ? b.Who.Count - a.Who.Count : string.CompareOrdinal(a.Mult + a.Band, b.Mult + b.Band));
        }
        return res;
    }

    /// <summary>Dove vale un moltiplicatore: la banda (e il modo) se il regolamento lo conta per banda.</summary>
    static string Scope(ContestDefinition def, string mult, Qso q)
    {
        var name = mult.StartsWith("Extra ", StringComparison.Ordinal) ? "" : mult;
        var r = def.Mults.Where(m => name.StartsWith((m.Label.Length > 0 ? m.Label : m.Id) + " ", StringComparison.Ordinal)).OrderByDescending(m => m.Label.Length).FirstOrDefault();
        return r?.Per switch { "band" => q.Band, "bandmode" => q.Band + " " + ModeName(def, q.Mode), "mode" => ModeName(def, q.Mode),
            "bandperiod" => $"{q.Band} {q.TimeUtc.AddTicks(-(q.TimeUtc.Ticks % ((def.DupePeriodMinutes ?? 1440) * TimeSpan.TicksPerMinute))):HH:mm}", _ => "" };
    }

    /// <summary>I modi come li conta il punteggio: fonia, CW e i digitali tutti insieme (chi l'ha fatto in PSK non l'ha perso in RTTY). Se il contest ha
    /// un digitale solo si scrive quello.</summary>
    static string ModeName(ContestDefinition def, Mode m)
    {
        var g = ScoringEngine.ModeGroup(m);
        if (g != "DIG") return ScoringEngine.ModeGroupName(g);
        var digital = def.Modes.Where(x => x.ToUpperInvariant() is not ("CW" or "SSB" or "PH" or "FM" or "AM")).ToList();
        return digital.Count == 1 ? digital[0].ToUpperInvariant() : ScoringEngine.ModeGroupName(g);
    }
}
