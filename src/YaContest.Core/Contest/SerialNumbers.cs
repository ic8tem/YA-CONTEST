// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Progressivo da inviare: unico per tutto il contest o da 001 su ogni banda secondo il regolamento
/// (<see cref="ContestDefinition.IsSerialPerBandIn"/>: conta anche la categoria).</summary>
public static class SerialNumbers
{
    /// <summary>Il prossimo progressivo: il massimo già inviato + 1 (dopo una cancellazione o un annullamento il numero non si ripete),
    /// e almeno il numero dei QSO + 1; con <paramref name="perBand"/> si contano solo i QSO della banda.</summary>
    public static int Next(IEnumerable<Qso> log, string band, bool perBand)
    {
        int max = 0, count = 0;
        foreach (var q in log)
        {
            if (perBand && !string.Equals(q.Band, band, StringComparison.OrdinalIgnoreCase)) continue;
            count++;
            if (q.SentNr > max) max = q.SentNr;
        }
        return Math.Max(max, count) + 1;
    }

    public static int Next(ContestDefinition def, IEnumerable<Qso> log, string band, string? category = null) => Next(log, band, def.IsSerialPerBandIn(category));
}
