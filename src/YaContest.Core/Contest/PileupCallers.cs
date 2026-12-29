// YA-CONTEST — GPL-3.0-or-later
// Chi chiama in split: con la trasmissione su una frequenza e l'ascolto su un'altra, i nominativi letti dallo skimmer che
// non chiamano CQ e non stanno sulla frequenza di trasmissione sono le stazioni che ci stanno chiamando.
namespace YaContest.Core.Contest;

public sealed record PileupCaller(string Call, double FreqKHz, double SnrDb, bool Uncertain, string Mode, DateTime HeardUtc);

public sealed class PileupCallers
{
    /// <summary>Dopo questo tempo senza risentirlo non sta più chiamando.</summary>
    public static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(4);
    /// <summary>Oltre questa distanza dalla trasmissione non è più lo stesso split.</summary>
    public const double MaxSplitKHz = 25;
    /// <summary>Così vicino alla trasmissione non è uno che chiama in split.</summary>
    public const double TxGuardKHz = 0.3;

    readonly Dictionary<string, PileupCaller> _c = new();
    double _txKHz;

    /// <summary>Una stazione sentita dallo skimmer; <paramref name="callingCq"/> = sta chiamando CQ, quindi non chiama noi.</summary>
    public void Heard(PileupCaller c, bool callingCq)
    {
        if (callingCq) _c.Remove(c.Call); else _c[c.Call] = c;
    }

    public void Clear() => _c.Clear();

    /// <summary>
    /// Elenco da mostrare: prima chi vale di più secondo <paramref name="rank"/> (più basso = prima; i già lavorati in fondo),
    /// poi i più forti. Se la trasmissione si è spostata chi chiamava prima non conta più.
    /// </summary>
    public List<PileupCaller> List(double txKHz, DateTime nowUtc, Func<PileupCaller, int> rank)
    {
        if (Math.Abs(txKHz - _txKHz) > TxGuardKHz) { if (_txKHz > 0) _c.Clear(); _txKHz = txKHz; }
        foreach (var k in _c.Values.Where(x => nowUtc - x.HeardUtc > MaxAge).Select(x => x.Call).ToList()) _c.Remove(k);
        return _c.Values.Where(x => Math.Abs(x.FreqKHz - txKHz) is > TxGuardKHz and <= MaxSplitKHz)
            .Select(x => (x, r: rank(x))).OrderBy(t => t.r).ThenByDescending(t => t.x.SnrDb).ThenBy(t => t.x.Call, StringComparer.Ordinal).Select(t => t.x).ToList();
    }
}
