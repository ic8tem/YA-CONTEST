// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Una lettera della casella «banda» nella finestra dei moltiplicatori (Ctrl+M): il modo, e se lì è già stato fatto.</summary>
public sealed record MultLetter(char Letter, string Mode, bool Done);

/// <summary>
/// Lettere dei modi nella casella di una banda: C = CW, S = SSB, R = RTTY, D = gli altri digitali, sempre in quest'ordine. Quali
/// ci sono lo dicono i modi della definizione: dove RTTY è l'unico digitale la lettera è R, dove il contest conta insieme più
/// modi digitali è D.
/// </summary>
public static class MultLetters
{
    /// <summary>La casella mostra le lettere: il moltiplicatore vale per banda e per modo, o la definizione le chiede
    /// (<see cref="MultRule.ShowModes"/>), e i modi sono almeno due.</summary>
    public static bool Applies(ContestDefinition def, MultRule rule) => (rule.Per == "bandmode" || rule.ShowModes) && Of(def).Count > 1;

    public static IReadOnlyList<(char Letter, string Mode)> Of(ContestDefinition def)
    {
        var m = def.Modes.Select(x => x.ToUpperInvariant()).ToList();
        var dig = m.Where(x => x is not ("CW" or "SSB" or "PH" or "USB" or "LSB" or "FM" or "AM")).ToList();
        var res = new List<(char, string)>();
        if (m.Contains("CW")) res.Add(('C', "CW"));
        if (m.Count > dig.Count + (m.Contains("CW") ? 1 : 0)) res.Add(('S', "SSB"));
        if (dig.Count > 0) res.Add(dig.All(x => x is "RTTY" or "RY") ? ('R', "RTTY") : ('D', "digitali"));
        return res;
    }

    static char LetterOf(ContestDefinition def, Mode mode) =>
        mode == Mode.CW ? 'C' : mode is Mode.SSB or Mode.FM or Mode.AM ? 'S' : Of(def).Any(x => x.Letter == 'R') ? 'R' : 'D';

    /// <summary>Le lettere della casella, con i modi già fatti su quella banda segnati.</summary>
    public static IReadOnlyList<MultLetter> Cell(ContestDefinition def, IEnumerable<Mode> worked)
    {
        var done = worked.Select(m => LetterOf(def, m)).ToHashSet();
        return Of(def).Select(x => new MultLetter(x.Letter, x.Mode, done.Contains(x.Letter))).ToList();
    }

    /// <summary>Suggerimento sulla casella: «20 m: fatto in CW e SSB, manca in RTTY». Dove il moltiplicatore vale una volta per
    /// banda non manca niente: si dicono solo i modi fatti.</summary>
    public static string Tip(string band, MultRule rule, IReadOnlyList<MultLetter> cell)
    {
        string Names(bool done) => string.Join(" e ", cell.Where(c => c.Done == done).Select(c => c.Mode));
        if (!cell.Any(c => c.Done)) return $"{band} m: non ancora fatto";
        if (rule.Per != "bandmode") return $"{band} m: fatto in {Names(true)} (vale una volta per banda)";
        return cell.All(c => c.Done) ? $"{band} m: fatto in tutti i modi" : $"{band} m: fatto in {Names(true)}, manca in {Names(false)}";
    }
}
