// YA-CONTEST — GPL-3.0-or-later
// «La postazione 2 ha messo TM5X in Corsica»: le correzioni arrivate dalle altre postazioni, da dire e da poter annullare.
namespace YaContest.Core.Geo;

/// <summary>Le correzioni non ancora lette; una sola per nominativo, com'era prima della prima. Solo sul thread dell'interfaccia.</summary>
public sealed class CountryNews
{
    /// <summary>L'avviso se ne va da solo: la correzione si toglie anche dopo, col tasto destro.</summary>
    public static readonly TimeSpan Stays = TimeSpan.FromMinutes(2);

    readonly Dictionary<string, CountryChange> _by = new(StringComparer.Ordinal);
    DateTime _until;

    public IReadOnlyCollection<CountryChange> Items => _by.Values;
    public bool Waiting(DateTime now) { if (_by.Count > 0 && now >= _until) _by.Clear(); return _by.Count > 0; }
    public void Clear() => _by.Clear();

    /// <summary>Entrano solo quelle che cambiano qualcosa qui, e non quelle decise da questa postazione.</summary>
    /// <returns>Vero se c'è qualcosa di nuovo da dire.</returns>
    public bool Add(IEnumerable<CountryChange> changes, CtyDat? cty, string me, DateTime now)
    {
        bool any = false; Waiting(now);
        foreach (var c in changes)
        {
            var first = _by.TryGetValue(c.Now.Call, out var had) ? had with { Now = c.Now } : c;
            _by.Remove(c.Now.Call);
            if (c.Now.By.Equals(me, StringComparison.OrdinalIgnoreCase) || cty != null && !Differs(first, cty)) continue;
            _by[c.Now.Call] = first; any = true;
        }
        if (any) _until = now + Stays;
        return any;
    }

    static (string?, int, int) Effect(LogCountry? r, string call, CtyDat cty) => cty.LookupAs(call, r?.ToException()) is { } m ? (m.Entity.MainPrefix, m.CqZone, m.ItuZone) : (null, 0, 0);
    static bool Unknown(LogCountry r, CtyDat cty) => !r.Off && !cty.Entities.Any(e => e.MainPrefix.Equals(r.Prefix, StringComparison.OrdinalIgnoreCase));
    static bool Differs(CountryChange c, CtyDat cty) => Unknown(c.Now, cty) || Effect(c.Before, c.Now.Call, cty) != Effect(c.Now, c.Now.Call, cty);

    static string Zones(LogCountry r) => (r.Cq is { } q ? $", zona CQ {q}" : "") + (r.Itu is { } u ? $", zona ITU {u}" : "");

    /// <summary>Una correzione in una riga, senza dire chi: «TM5X in Corsica».</summary>
    static string Short(CountryChange c, CtyDat? cty)
    {
        var r = c.Now; var name = cty?.LookupAs(r.Call, r.ToException())?.Entity.Name;
        return r.Off ? $"{r.Call} come in cty.dat ({name ?? "paese sconosciuto"})" : $"{r.Call} in {(cty != null && Unknown(r, cty) ? r.Prefix : name ?? r.Prefix)}{Zones(r)}";
    }

    /// <summary>«La postazione RUN2 ha messo TM5X in Corsica (qui era France)».</summary>
    public static string Line(CountryChange c, CtyDat? cty)
    {
        var r = c.Now; var s = $"La postazione {r.By} ha {(r.Off ? "rimesso" : "messo")} {Short(c, cty)}";
        if (cty == null) return s;
        if (Unknown(r, cty)) return s + ": il cty.dat di questo PC non ha questo paese, aggiornalo o i punti non coincidono";
        var was = cty.LookupAs(r.Call, c.Before?.ToException())?.Entity; var now = cty.LookupAs(r.Call, r.ToException())?.Entity;
        return s + (was != now ? $" (qui era {was?.Name ?? "sconosciuto"})" : "");
    }

    /// <summary>La riga da mostrare.</summary>
    public string Text(CtyDat? cty)
    {
        var l = _by.Values.ToList();
        return l.Count switch
        {
            0 => "", 1 => Line(l[0], cty),
            _ => $"{l.Count} paesi corretti dalle altre postazioni: {string.Join("; ", l.Take(3).Select(c => Short(c, cty)))}{(l.Count > 3 ? "…" : "")}",
        };
    }

    public List<string> Lines(CtyDat? cty) => _by.Values.OrderBy(c => c.Now.Call, StringComparer.Ordinal).Select(c => Line(c, cty)).ToList();

    /// <summary>Annulla tutte quelle dell'avviso: le correzioni da mandare agli altri.</summary>
    public List<LogCountry> Undo(LogCountries all, string me, DateTime now)
    {
        var res = _by.Values.Select(c => all.Undo(c, me, now)).OfType<LogCountry>().ToList();
        _by.Clear();
        return res;
    }
}
