// YA-CONTEST — GPL-3.0-or-later
// Operatori scritti nel file EDI (MOpe) e chi ha davvero fatto i QSO di quella banda: il programma confronta e propone, non cambia niente.
using YaContest.Core.Model;

namespace YaContest.Core.Export;

/// <param name="Listed">Scritti nel file.</param>
/// <param name="Worked">Chi ha QSO su questa banda, dal log; i QSO senza operatore non dicono niente.</param>
public sealed record EdiOperators(IReadOnlyList<string> Listed, IReadOnlyList<string> Worked, IReadOnlyList<string> Missing, IReadOnlyList<string> Idle)
{
    /// <summary>L'elenco e il log coincidono (o il log non dice chi operava).</summary>
    public bool Same => Missing.Count == 0 && Idle.Count == 0;
    /// <summary>Elenco proposto: chi ha fatto i QSO.</summary>
    public string Proposal => string.Join(";", Worked);

    public static EdiOperators Compare(string listed, string call, IEnumerable<Qso> band)
    {
        var l = Split(listed);
        var w = band.Where(q => !q.XQso).Select(q => q.Operator.Trim().ToUpperInvariant()).Where(o => o.Length > 0).Distinct().OrderBy(o => o, StringComparer.Ordinal).ToList();
        if (w.Count == 0) return new(l, w, w, w);
        // il titolare si può non elencare: è già il nominativo del log
        var own = call.Trim().ToUpperInvariant(); var bare = own.Split('/').OrderByDescending(p => p.Length).First();
        bool Own(string o) => o == own || o == bare;
        return new(l, w, w.Where(o => !l.Contains(o) && !(l.Count == 0 && w.Count == 1 && Own(o))).ToList(), l.Where(o => !w.Contains(o) && !Own(o)).ToList());
    }

    static List<string> Split(string t) => t.ToUpperInvariant().Split(new[] { ' ', ',', ';', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Distinct().ToList();

    public string Text()
    {
        var t = new List<string>();
        string who = string.Join(", ", Missing), idle = string.Join(", ", Idle);
        if (Missing.Count == 1) t.Add($"{who}: ha fatto QSO su questa banda ma non è fra gli operatori del file");
        else if (Missing.Count > 1) t.Add($"{who}: hanno fatto QSO su questa banda ma non sono fra gli operatori del file");
        if (Idle.Count == 1) t.Add($"{idle}: è nell'elenco ma senza QSO su questa banda");
        else if (Idle.Count > 1) t.Add($"{idle}: sono nell'elenco ma senza QSO su questa banda");
        return string.Join("; ", t) + ".";
    }
}
