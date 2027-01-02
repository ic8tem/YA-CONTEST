// YA-CONTEST — GPL-3.0-or-later
// La tabella delle postazioni in rete: stato mandato da ognuna, QSO contati dal log in comune (così anche per le versioni vecchie).
using System.Globalization;

namespace YaContest.Core.MultiOp;

/// <summary>Una postazione nella finestra «Postazioni in rete».</summary>
public sealed record StationRow(StationStatus Status, bool Mine, bool OnAir, int Qsos, string LastCall, DateTime? LastUtc)
{
    public string Freq => Status.FreqKHz > 0 ? Status.FreqKHz.ToString("0.0", CultureInfo.InvariantCulture) : "";
    /// <summary>RUN o S&amp;P; vuoto = versione vecchia, che non lo dice.</summary>
    public string RunText => Status.Run switch { true => "RUN", false => "S&P", _ => "" };
    /// <summary>Le bande che può usare; vuoto = versione vecchia, o non scelte.</summary>
    public string BandsText => YaContest.Core.Model.StationBands.Summary(Status.Bands);
    public string Last => LastUtc is { } t ? $"{LastCall} {t.ToString("HH:mm", CultureInfo.InvariantCulture)}" : "";

    /// <summary>Questa postazione per prima, le altre in ordine di nome.</summary>
    public static List<StationRow> Build(string me, IEnumerable<StationStatus> peers, IEnumerable<TxLease> onAir, IEnumerable<SharedQso> log)
    {
        static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        var by = log.Where(r => !r.Deleted && r.Qso != null).GroupBy(r => r.Origin, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => (Count: g.Count(), Last: g.MaxBy(r => r.Qso!.TimeUtc)!.Qso!), StringComparer.OrdinalIgnoreCase);
        var air = onAir.Select(h => h.Station).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return peers.OrderBy(p => !Same(p.Station, me)).ThenBy(p => p.Station, StringComparer.OrdinalIgnoreCase).Select(p =>
        {
            bool has = by.TryGetValue(p.Station, out var q);
            return new StationRow(p, Same(p.Station, me), p.Transmitting || air.Contains(p.Station), has ? q.Count : 0, has ? q.Last.Call : "", has ? q.Last.TimeUtc : null);
        }).ToList();
    }
}
