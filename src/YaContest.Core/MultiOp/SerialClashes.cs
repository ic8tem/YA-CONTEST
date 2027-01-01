// YA-CONTEST — GPL-3.0-or-later
// Progressivi dati da due postazioni mentre la rete era caduta: si segnalano, non si cambiano (il corrispondente ha già copiato quello).
using System.Globalization;

namespace YaContest.Core.MultiOp;

/// <summary>Lo stesso progressivo mandato da postazioni diverse.</summary>
public sealed record SerialClash(int Nr, string Band, IReadOnlyList<(string Station, string Call, DateTime TimeUtc)> Qsos)
{
    public override string ToString() => $"{Nr:000}" + (Band.Length > 0 ? $" sui {TxBan.BandName(Band)}" : "") + ": " +
        string.Join(", ", Qsos.Select(q => $"{q.Call} ({q.Station} {q.TimeUtc.ToString("HH:mm", CultureInfo.InvariantCulture)})"));
}

public static class SerialClashes
{
    /// <summary>Progressivi ripetuti fra postazioni diverse, con almeno un QSO fatto da <paramref name="sinceUtc"/> in poi; QSO «Non contare» esclusi.</summary>
    public static List<SerialClash> Find(IEnumerable<SharedQso> log, bool perBand, DateTime sinceUtc) =>
        log.Where(r => !r.Deleted && r.Qso is { SentNr: > 0, XQso: false })
            .GroupBy(r => (r.Qso!.SentNr, Band: perBand ? r.Qso.Band : ""))
            .Where(g => g.Select(r => r.Origin).Distinct(StringComparer.OrdinalIgnoreCase).Skip(1).Any() && g.Any(r => r.Qso!.TimeUtc >= sinceUtc))
            .OrderBy(g => g.Key.Band).ThenBy(g => g.Key.SentNr)
            .Select(g => new SerialClash(g.Key.SentNr, g.Key.Band, g.OrderBy(r => r.Qso!.TimeUtc).Select(r => (r.Origin, r.Qso!.Call, r.Qso.TimeUtc)).ToList()))
            .ToList();
}
