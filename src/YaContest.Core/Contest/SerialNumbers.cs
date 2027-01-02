// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Progressivo da inviare: unico per tutto il contest o da 001 su ogni banda secondo il regolamento
/// (<see cref="ContestDefinition.IsSerialPerBandIn"/>: conta anche la categoria).</summary>
public static class SerialNumbers
{
    /// <summary>Il prossimo progressivo: il massimo già inviato + 1 (dopo una cancellazione o un annullamento il numero non si ripete),
    /// e almeno il numero dei QSO + 1; con <paramref name="perBand"/> si contano solo i QSO della banda.</summary>
    /// <remarks>Un QSO aggiunto a mano con un numero già usato sulla stessa banda non si conta due volte: il contatore non salta.</remarks>
    public static int Next(IEnumerable<Qso> log, string band, bool perBand)
    {
        int max = 0, count = 0;
        var seen = new HashSet<(string, int)>();
        foreach (var q in log)
        {
            if (perBand && !string.Equals(q.Band, band, StringComparison.OrdinalIgnoreCase)) continue;
            if (q.SentNr <= 0 || seen.Add((q.Band, q.SentNr))) count++;
            if (q.SentNr > max) max = q.SentNr;
        }
        return Math.Max(max, count) + 1;
    }

    /// <summary>Il numero scritto a mano è già di un altro QSO (con <paramref name="perBand"/>, della stessa banda); null se è libero.</summary>
    public static Qso? UsedBy(IEnumerable<Qso> log, string band, bool perBand, int nr) =>
        nr <= 0 ? null : log.LastOrDefault(q => q.SentNr == nr && (!perBand || string.Equals(q.Band, band, StringComparison.OrdinalIgnoreCase)));

    public static int Next(ContestDefinition def, IEnumerable<Qso> log, string band, string? category = null) => Next(log, band, def.IsSerialPerBandIn(category));
}
