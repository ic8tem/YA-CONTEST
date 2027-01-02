// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Geo;

namespace YaContest.Core.Contest;

public static class ItuRegion
{
    /// <summary>Paesi asiatici della Regione 1: Medio Oriente (senza l'Iran), ex Unione Sovietica, Mongolia.</summary>
    static readonly HashSet<string> Asia1 = new(StringComparer.OrdinalIgnoreCase)
        { "4J", "4L", "4X", "5B", "7O", "9K", "A4", "A6", "A7", "A9", "E4", "EK", "EX", "EY", "EZ", "HZ", "JT", "JY", "OD", "TA", "UA9", "UK", "UN", "YI", "YK", "ZC4" };

    /// <summary>Regione 1 dell'ITU: Europa, Africa, Medio Oriente ed ex Unione Sovietica. Paese sconosciuto = falso.</summary>
    public static bool IsRegion1(string call, CtyDat? cty) =>
        cty?.Lookup(call) is { } m && (m.Continent is "EU" or "AF" || m.Continent == "AS" && Asia1.Contains(m.Entity.MainPrefix));
}
