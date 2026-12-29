// YA-CONTEST — GPL-3.0-or-later
// Riferimento IOTA nella riga di inserimento: nome del gruppo, riferimento atteso per il nominativo (log, call history,
// paese DXCC con un solo gruppo IOTA) e avvisi se quello ricevuto non torna.
namespace YaContest.Core.Data;

/// <summary>Riferimento atteso per un nominativo e da dove viene ("log", "call history", "DXCC").</summary>
public sealed record IotaExpectation(string Ref, string Source);

public sealed class IotaAdvisor
{
    readonly Iota? _db;
    readonly Func<string, int> _dxccOf;
    readonly Func<int, string> _dxccName;

    /// <param name="db">Elenco ufficiale (groups.json); null se l'utente non l'ha scaricato.</param>
    /// <param name="dxccOfCall">Numero DXCC (ADIF) del nominativo, 0 se non si sa.</param>
    /// <param name="dxccName">Nome del paese DXCC dal numero, "" se non si sa.</param>
    public IotaAdvisor(Iota? db, Func<string, int> dxccOfCall, Func<int, string>? dxccName = null)
    {
        _db = db != null && db.Count > 0 ? db : null;
        _dxccOf = dxccOfCall;
        _dxccName = dxccName ?? (_ => "");
    }

    public bool HasList => _db != null;

    /// <summary>"EU-013 · Isole Eolie" (nome del gruppo dall'elenco), "EU-013" senza elenco, null se il testo non è un riferimento.</summary>
    public string? Describe(string? reference)
    {
        var r = Iota.Normalize(reference);
        if (r == null) return null;
        if (_db == null) return r;
        var g = _db.Get(r);
        return g == null ? $"{r} · non è nell'elenco IOTA" : $"{r} · {g.Name}";
    }

    /// <summary>Riferimento atteso: dal log del contest, poi dalla call history, poi dagli spot del cluster, poi dal paese DXCC
    /// se ha un solo gruppo IOTA.</summary>
    public IotaExpectation? Expected(string call, string? fromLog, string? fromHistory, string? fromSpot = null)
    {
        if (Iota.Normalize(fromLog) is { } l) return new(l, "log");
        if (Iota.Normalize(fromHistory) is { } h) return new(h, "call history");
        if (Iota.Normalize(fromSpot) is { } sp && (_db == null || _db.IsValid(sp))) return new(sp, "spot del cluster");
        if (_db != null && call.Length >= 3)
        {
            int dx = _dxccOf(call);
            if (dx > 0 && _db.OnlyIotaForDxcc(dx) is { } d) return new(d, "DXCC");
        }
        return null;
    }

    /// <summary>Avvisi (in italiano) sul riferimento ricevuto; vuoto se va bene o se il campo è vuoto.</summary>
    public List<string> Warnings(string call, string? received, IotaExpectation? expected)
    {
        var res = new List<string>();
        var raw = (received ?? "").Trim();
        if (raw.Length == 0) return res;
        var r = Iota.Normalize(raw);
        if (r == null) { res.Add($"«{raw.ToUpperInvariant()}» non è un riferimento IOTA (es. EU-013)"); return res; }
        IotaGroup? g = null;
        if (_db != null)
        {
            g = _db.Get(r);
            if (g == null) res.Add($"{r} non esiste nell'elenco IOTA");
        }
        if (expected != null && !string.Equals(expected.Ref, r, StringComparison.OrdinalIgnoreCase))
            res.Add($"per {call} risulta {expected.Ref} ({expected.Source}), ricevuto {r}");
        else if (g != null && g.AllDxcc.Count > 0 && call.Length >= 3)
        {
            int dx = _dxccOf(call);
            if (dx > 0 && !g.AllDxcc.Contains(dx))
            {
                var gn = _dxccName(g.Dxcc); var cn = _dxccName(dx);
                res.Add($"{r} è di un altro paese DXCC{(gn.Length > 0 ? $" ({gn})" : "")}{(cn.Length > 0 ? $", {call} è {cn}" : "")}");
            }
        }
        return res;
    }
}
