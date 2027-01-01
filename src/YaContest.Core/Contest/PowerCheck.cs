// YA-CONTEST — GPL-3.0-or-later
// Watt dei dati e categoria di potenza (HIGH, LOW, QRP) che non vanno d'accordo. È solo un avviso: la categoria la cambia l'operatore.
namespace YaContest.Core.Contest;

public static class PowerCheck
{
    /// <summary>«1000 W superano il limite della categoria LOW (100 W)»; null se va bene, se i watt non ci sono o se il limite non si sa.</summary>
    /// <param name="category">Categoria scelta, in parole Cabrillo, con davanti la sezione EDI se c'è.</param>
    public static string? Warning(ContestDefinition? def, string category, double watts)
    {
        if (watts <= 0 || Limit(def, category) is not { } l || watts <= l.MaxW) return null;
        return FormattableString.Invariant($"{watts:0.#} W superano il limite della categoria {l.Name} ({l.MaxW:0.#} W)");
    }

    /// <summary>Il limite lo dà la definizione (powerMaxW): la categoria scelta, o un'altra della stessa classe; se manca, 100 W per LOW e 5 W per QRP.</summary>
    static (string Name, double MaxW)? Limit(ContestDefinition? def, string category)
    {
        var words = category.ToUpperInvariant().Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries).ToHashSet();
        var cls = new[] { "QRP", "LOW", "HIGH" }.FirstOrDefault(words.Contains);
        var cat = def == null ? null : RulesChecker.MatchCategory(def, category);
        bool Same(CategoryRule c) => cls != null && (c.Power ?? "").ToUpperInvariant().Split('|').Contains(cls);
        if (cat?.PowerMaxW is double m)
        {
            if (Same(cat)) return (cls!, m);
            // sezione scelta per nome (EDI), o categoria senza classe di potenza: il suo limite vale comunque, se non ce n'è uno più stretto
            if (words.Contains(cat.Id.ToUpperInvariant()) || cls is null or "HIGH") return (cat.Id, m);
        }
        if (cls == null) return null;
        var all = def?.Rules?.Categories.Where(c => Same(c) && c.PowerMaxW > 0).Select(c => c.PowerMaxW!.Value).ToList();
        if (all is { Count: > 0 }) return (cls, all.Max());
        return cls switch { "LOW" => (cls, 100), "QRP" => (cls, 5), _ => null };
    }
}
