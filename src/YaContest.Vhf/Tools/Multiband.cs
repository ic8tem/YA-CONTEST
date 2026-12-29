// YA-CONTEST — GPL-3.0-or-later
// Aiuto multibanda: dopo un QSO, le bande più alte del contest con quella stazione (già fatte / da fare), dove la
// stazione risulta attiva, i punti che varrebbe e il messaggio di QSY da mandare nella chat ON4KST.
using System.Globalization;
using YaContest.Core.Model;

namespace YaContest.Vhf.Tools;

public sealed record MultibandRow(string Band, double FreqKHz, bool Worked, bool InPastLogs, bool InGhzDb, int Points);

public static class Multiband
{
    /// <summary>Frequenze di QSY tipiche (centri di attività in CW/SSB, IARU R1), in kHz.</summary>
    public static readonly IReadOnlyDictionary<string, double> DefaultQsy = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
    {
        ["6"] = 50150, ["4"] = 70200, ["2"] = 144300, ["70cm"] = 432200, ["23cm"] = 1296200, ["13cm"] = 2320200,
        ["9cm"] = 3400100, ["6cm"] = 5760200, ["3cm"] = 10368200, ["1.2cm"] = 24048200, ["6mm"] = 47088200, ["4mm"] = 76032200,
    };

    static readonly string[] VhfBands = { "6", "4", "2", "70cm", "23cm", "13cm", "9cm", "6cm", "3cm" };

    /// <summary>"70cm=432.200; 23cm=1296,200" → tabella in kHz (voci separate da ; o a capo; le voci non valide si ignorano).</summary>
    public static Dictionary<string, double> ParseQsy(string text)
    {
        var d = new Dictionary<string, double>(DefaultQsy, StringComparer.OrdinalIgnoreCase);
        foreach (var part in (text ?? "").Split(';', '\n'))
        {
            var kv = part.Split('=');
            if (kv.Length == 2 && Band.FromName(kv[0].Trim()) is { } b
                && double.TryParse(kv[1].Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var mhz)
                && Band.FromKHz(mhz * 1000) is { } fb && fb.Name == b.Name)
                d[b.Name] = mhz * 1000;
        }
        return d;
    }

    /// <summary>
    /// Bande più alte di <paramref name="band"/> tra quelle del contest (o tutte le VHF/UHF se il contest non le dice), con
    /// lo stato nel log. Punti = km IARU per ogni banda ancora da fare (i contest con coefficiente per banda lo applicano a parte).
    /// </summary>
    public static List<MultibandRow> Plan(string band, IReadOnlyCollection<string> contestBands, IReadOnlyCollection<string> workedBands,
        IReadOnlyCollection<string> pastBands, bool inGhzDb, int km, IReadOnlyDictionary<string, double> qsy)
    {
        var cur = Band.FromName(band);
        var list = (contestBands.Count > 0 ? contestBands : VhfBands).Select(Band.FromName).Where(b => b != null && b.LowKHz >= 50000).Select(b => b!)
            .Where(b => cur == null || b.LowKHz > cur.LowKHz).OrderBy(b => b.LowKHz).ToList();
        return list.Select(b =>
        {
            bool w = workedBands.Contains(b.Name, StringComparer.OrdinalIgnoreCase);
            return new MultibandRow(b.Name, qsy.TryGetValue(b.Name, out var f) ? f : b.LowKHz, w,
                pastBands.Contains(b.Name, StringComparer.OrdinalIgnoreCase), inGhzDb && b.LowKHz >= 1240000, w ? 0 : km);
        }).ToList();
    }

    /// <summary>Messaggio di QSY: {freq} = MHz con 3 decimali, {call} = nominativo, {band} = banda.</summary>
    public static string Message(string template, string call, MultibandRow row)
    {
        var t = string.IsNullOrWhiteSpace(template) ? "QSY {freq}?" : template;
        return t.Replace("{freq}", (row.FreqKHz / 1000).ToString("0.000", CultureInfo.InvariantCulture))
                .Replace("{call}", call).Replace("{band}", row.Band);
    }
}
