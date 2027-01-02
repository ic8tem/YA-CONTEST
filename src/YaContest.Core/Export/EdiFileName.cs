// YA-CONTEST — GPL-3.0-or-later
// Nome del file EDI chiesto dal regolamento (rules.submission.fileName). Se la definizione non lo dice, o manca un pezzo, resta il nostro.
using System.Globalization;
using YaContest.Core.Contest;

namespace YaContest.Core.Export;

public static class EdiFileName
{
    /// <summary>
    /// Nome secondo lo schema: {call}, {section} (codice di PSect), {code} (da fileCodes: «sezione banda», poi «banda»), {month}, {yyyyMM}.
    /// Null se il contest non ne chiede uno o se non si sa che codice mettere.
    /// </summary>
    public static string? Of(ContestDefinition def, string call, CategoryRule? section, string band, DateTime utc)
    {
        if (def.Rules?.Submission is not { FileName: { Length: > 0 } p } s) return null;
        string? code = section != null && s.FileCodes.TryGetValue($"{section.Id} {band}", out var c) || s.FileCodes.TryGetValue(band, out c) ? c : null;
        if (code == null && p.Contains("{code}") || section == null && p.Contains("{section}") || call.Trim().Length == 0) return null;
        var bad = System.IO.Path.GetInvalidFileNameChars();
        string Safe(string t) => string.Concat(t.Trim().ToUpperInvariant().Select(x => bad.Contains(x) || x is '/' or '\\' or ' ' ? '-' : x));
        return p.Replace("{call}", Safe(call)).Replace("{section}", section == null ? "" : Safe(EdiSections.Code(section, band))).Replace("{code}", code)
            .Replace("{month}", utc.Month.ToString(CultureInfo.InvariantCulture)).Replace("{yyyyMM}", utc.ToString("yyyyMM", CultureInfo.InvariantCulture));
    }

    /// <summary>Nomi dei file di tutte le bande. Se il regolamento vuole lo stesso nome per ogni banda, ciascuno va in una cartella sua.</summary>
    public static Dictionary<string, string> All(EdiContest c, string call, Func<string, string> ours)
    {
        var l = c.Bands.Select(b => (Band: b, Name: Of(c.Def, call, c.SectionOf(b).Rule, b, c.PeriodOf(b)?.Start ?? c.FirstOn(b)) ?? ours(b))).ToList();
        var twice = l.GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return l.ToDictionary(x => x.Band, x => twice.Contains(x.Name) ? System.IO.Path.Combine(EdiWriter.PBandName(x.Band).Replace(" ", "").Replace(',', '_').Replace('.', '_'), x.Name) : x.Name, StringComparer.OrdinalIgnoreCase);
    }
}
