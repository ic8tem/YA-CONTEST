// YA-CONTEST — GPL-3.0-or-later
// Settori vietati di un rotore, con un nome facoltativo, e i motivi di un rifiuto. Formato e frasi da YA-ROT di IC8TEM,
// riusati dall'autore in YA-CONTEST (GPL-3.0).
using System.Globalization;
using System.Text.RegularExpressions;

namespace YaContest.Radio.Rotators;

/// <summary>Un settore vietato: da <paramref name="From"/> per <paramref name="Width"/> gradi in senso orario.</summary>
public sealed record RotorSector(double From, double Width, string Name = "")
{
    /// <summary>La direzione è dentro (i bordi sono ammessi).</summary>
    public bool Contains(double az) { double d = Bearing.Norm360(az - From); return d > 1e-9 && d < Width - 1e-9; }
    public string Range => FormattableString.Invariant($"{From:0}-{Bearing.Norm360(From + Width):0}");
}

public static class RotorSectors
{
    static readonly Regex Row = new(@"^(\d{1,3})\s*°?\s*[-–]\s*(\d{1,3})\s*°?(?:[\s,:]+(.*))?$", RegexOptions.CultureInvariant);
    // la virgola separa solo se dopo comincia un altro settore: nei nomi si può scrivere
    static readonly Regex Cut = new(@"[;\r\n]+|,(?=\s*\d{1,3}\s*°?\s*[-–]\s*\d)", RegexOptions.CultureInvariant);

    static readonly Regex Another = new(@"(?<!\d)\d{1,3}\s*°?\s*[-–—]\s*\d{1,3}(?!\d)", RegexOptions.CultureInvariant);

    /// <summary>Uno per riga, «120-150 tetto del vicino»; si legge anche «300-20; 90-110». <paramref name="ok"/> falso se un pezzo non si legge,
    /// o se su una riga c'è un secondo settore («120-150 200-210»): non deve diventare il nome del primo.</summary>
    public static List<RotorSector> Parse(string? text, out bool ok)
    {
        ok = true;
        var l = new List<RotorSector>();
        foreach (var part in Cut.Split(text ?? ""))
        {
            var p = part.Trim().TrimEnd(',').Trim();
            if (p.Length == 0) continue;
            var m = Row.Match(p);
            double a = m.Success ? double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : 999, b = m.Success ? double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : 999;
            double w = Bearing.Norm360(b - a);
            if (a > 360 || b > 360 || w <= 0) { ok = false; continue; }
            var name = m.Groups[3].Value.Trim();
            if (Another.IsMatch(name)) ok = false;
            l.Add(new RotorSector(Bearing.Norm360(a), w, name));
        }
        return l;
    }

    /// <summary>I soli gradi, come li leggono anche le versioni precedenti: «300-20; 90-110».</summary>
    public static string Plain(IEnumerable<RotorSector> l) => string.Join("; ", l.Select(s => s.Range));
    /// <summary>Uno per riga, col nome.</summary>
    public static string Lines(IEnumerable<RotorSector> l) => string.Join("\n", l.Select(s => (s.Range + " " + s.Name).Trim()));

    static string Named(IEnumerable<RotorSector> l) => string.Join(", ", l.Select(s => s.Name.Length > 0 ? s.Name : s.Range).Distinct()) is { Length: > 0 } n ? $" ({n})" : "";

    /// <summary>Perché il rotore non va a <paramref name="az"/>, per l'avviso; comincia dai gradi.</summary>
    public static string WhyNot(RotorConfig c, double az, double? reading, RotorRefusal why, double? el = null)
    {
        az = Bearing.Norm360(az);
        if (why != RotorRefusal.ForbiddenSector) return $"{az:0}° è fuori dalla corsa";
        var inside = c.SectorList.Where(s => s.Contains(az)).ToList();
        if (inside.Count > 0) return $"{az:0}° è dentro un settore vietato{Named(inside)}";
        var hit = new List<RotorSector>();
        RotorPlanner.Plan(c, az, reading, out _, el, hit);
        return $"per arrivare a {az:0}° l'antenna dovrebbe passare in un settore vietato{Named(hit)}";
    }
}
