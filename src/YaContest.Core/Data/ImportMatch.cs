// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Core.Data;

/// <summary>QSO di un file da importare che nel log non ci sono ancora.</summary>
public static class ImportMatch
{
    static (string, string, string, long, string) Key(Qso q, Func<Qso, string>? op) =>
        (q.Call.Trim().ToUpperInvariant(), q.Band.ToUpperInvariant(), CabrilloWriter.ModeCode(q.Mode), q.TimeUtc.Ticks / TimeSpan.TicksPerMinute, op?.Invoke(q).ToUpperInvariant() ?? "");

    /// <summary>
    /// Confronto al minuto per nominativo, banda e modo (il Cabrillo non ha i secondi e chiama «DG» FT8, FT4 e PSK). I QSO si
    /// contano: se nel file ce ne sono due nello stesso minuto e nel log uno solo, uno è nuovo. L'ordine del file resta.
    /// </summary>
    /// <param name="op">Dove ognuno usa il suo nominativo, chi ha fatto il QSO: la stessa stazione fatta da un altro è un altro QSO.</param>
    public static List<Qso> NotYetIn(IEnumerable<Qso> log, IReadOnlyList<Qso> incoming, Func<Qso, string>? op = null)
    {
        var have = log.GroupBy(q => Key(q, op)).ToDictionary(g => g.Key, g => g.Select(q => q.TimeUtc).ToList());
        var skip = new HashSet<Qso>(ReferenceEqualityComparer.Instance);
        // prima chi torna al secondo, così fra due QSO dello stesso minuto si tiene quello che manca davvero
        foreach (var q in incoming) if (have.TryGetValue(Key(q, op), out var l) && l.Remove(q.TimeUtc)) skip.Add(q);
        foreach (var q in incoming) if (!skip.Contains(q) && have.TryGetValue(Key(q, op), out var l) && l.Count > 0) { l.RemoveAt(0); skip.Add(q); }
        return incoming.Where(q => !skip.Contains(q)).ToList();
    }
}
