// YA-CONTEST — GPL-3.0-or-later
// Sezione (PSect) del file EDI di ogni banda. Nel Trofeo ARI chi è in 01 a 144 è in 03 a 432 e in 05 a 1296: dalla sezione scelta si
// propone quella corrispondente sulle altre bande, e l'operatore la può cambiare.
using System.Text.RegularExpressions;
using YaContest.Core.Contest;

namespace YaContest.Core.Export;

public static class EdiSections
{
    static IReadOnlyList<CategoryRule> Cats(ContestDefinition def) => def.Rules?.Categories ?? (IReadOnlyList<CategoryRule>)Array.Empty<CategoryRule>();

    public static CategoryRule? Find(ContestDefinition def, string id) =>
        Cats(def).FirstOrDefault(c => c.Id.Equals(id, StringComparison.OrdinalIgnoreCase)) ?? Cats(def).FirstOrDefault(c => c.EdiSections.Values.Contains(id, StringComparer.OrdinalIgnoreCase));

    /// <summary>Sottocategoria che va nelle note del file e non in PSect (IAC: NEWBIE, PORTATILE).</summary>
    public static bool IsRemark(ContestDefinition def, CategoryRule c) => def.Rules?.Submission?.Remarks.Contains(c.Id, StringComparer.OrdinalIgnoreCase) == true;

    /// <summary>La sezione si può usare su questa banda (le sezioni senza banda valgono per tutte).</summary>
    public static bool Covers(CategoryRule c, string band) => ContestRounds.BandsOf(c) is var b && (b.Count == 0 || b.Contains(band, StringComparer.OrdinalIgnoreCase));

    /// <summary>Sezioni ammesse su una banda, per la scelta.</summary>
    public static List<CategoryRule> For(ContestDefinition def, string band) => Cats(def).Where(c => Covers(c, band) && !IsRemark(def, c)).ToList();

    /// <summary>Sezione di una banda: quella scelta per la banda, quella del contest se ci sta, o la corrispondente (proposta).</summary>
    public static (CategoryRule? Rule, string Code, bool Proposed) Of(ContestDefinition def, string section, string category, IReadOnlyDictionary<string, string>? bandSections, string band)
    {
        if (bandSections?.FirstOrDefault(k => k.Key.Equals(band, StringComparison.OrdinalIgnoreCase)).Value is { Length: > 0 } s && Find(def, s) is { } own) return (own, Code(own, band), false);
        var chosen = section.Length > 0 ? Find(def, section) : RulesChecker.MatchCategory(def, category);
        if (chosen == null) return (null, section.Length > 0 ? section : category.Contains("MULTI", StringComparison.OrdinalIgnoreCase) ? "MULTI" : "SINGLE", false);
        var c = Suggest(def, chosen, band) ?? chosen;
        return (c, Code(c, band), c != chosen);
    }

    /// <summary>Codice da scrivere in PSect: di solito l'identificativo, nell'IAC cambia banda per banda (5IT a 2,3 GHz = 51IT).</summary>
    public static string Code(CategoryRule c, string band) => c.EdiSections.TryGetValue(band, out var s) ? s : c.Id;

    /// <summary>Tutti i codici che il regolamento ammette.</summary>
    public static List<string> Codes(ContestDefinition def) => Cats(def).Where(c => !IsRemark(def, c)).SelectMany(c => c.EdiSections.Count > 0 ? c.EdiSections.Values.Distinct().Append(c.Id) : new[] { c.Id }).Where(x => x.Length > 0).ToList();

    /// <summary>La sezione di <paramref name="chosen"/> che corrisponde su un'altra banda: stessi operatori, potenza, modo e ore; null se non ce n'è.</summary>
    public static CategoryRule? Suggest(ContestDefinition def, CategoryRule chosen, string band)
    {
        if (Covers(chosen, band) && !IsRemark(def, chosen)) return chosen;
        static int Same(string? a, string? b, int w) => string.Equals(a ?? "", b ?? "", StringComparison.OrdinalIgnoreCase) ? w : -w;
        var words = Words(chosen.Label);
        double Score(CategoryRule c)
        {
            double n = Same(c.Operator, chosen.Operator, 4) + Same(c.Transmitter, chosen.Transmitter, 4) + Same(c.Power, chosen.Power, 3) + Same(c.Mode, chosen.Mode, 3) + Same(c.Station, chosen.Station, 3);
            n += c.MaxOperatingHours == chosen.MaxOperatingHours || ContestRounds.Any(def) && Hours(def, c) == Hours(def, chosen) ? 3 : -3;
            if (Tail(c.Id).Length > 0 && Tail(c.Id) == Tail(chosen.Id)) n += 2;   // 144F → 432F, 2IT → 3IT, 1A → 2A
            var w = Words(c.Label);
            return n + 4.0 * w.Intersect(words).Count() / Math.Max(1, w.Union(words).Count());
        }
        return Cats(def).Where(c => ContestRounds.BandsOf(c).Count > 0 && Covers(c, band)).OrderByDescending(Score).FirstOrDefault()
            ?? Cats(def).Where(c => ContestRounds.BandsOf(c).Count == 0 && Same(c.Transmitter, chosen.Transmitter, 1) > 0).OrderByDescending(Score).FirstOrDefault();
    }

    /// <summary>Le ore di una sezione lunghe quanto la tornata non sono un limite: 5 a 144 e 6 in SHF sono la stessa categoria.</summary>
    static double? Hours(ContestDefinition def, CategoryRule c) => TimeLimits.For(def, c.Id) is { HasHourLimit: true } l ? l.MaxOperatingHours : null;

    static string Tail(string id) => Regex.Match(id.ToUpperInvariant(), @"[A-Z]+$").Value;
    static HashSet<string> Words(string label) => Regex.Matches(label.ToLowerInvariant(), @"\p{L}{3,}").Select(m => m.Value).Where(w => w is not ("mhz" or "ghz")).ToHashSet();
}
