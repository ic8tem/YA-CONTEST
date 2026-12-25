// YA-CONTEST — GPL-3.0-or-later
// Simulatore di contest senza interfaccia: dati comuni (cty.dat, elenchi, definizioni) e insieme dei paesi lavorabili.
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;

namespace YaContest.Tests.Sim;

/// <summary>Un paese di cty.dat da cui si sanno costruire nominativi veri (prefisso + cifra + suffisso).</summary>
public sealed class SimEntity
{
    public required CtyEntity E { get; init; }
    public string Mp => E.MainPrefix;
    /// <summary>Radici di nominativo che cty.dat riconduce a questo paese (es. "K1", "W4", "AA6", "N2").</summary>
    public List<string> Stems { get; } = new();
    public double Weight { get; set; }
}

/// <summary>Dati caricati una volta sola per tutte le simulazioni.</summary>
public sealed class SimWorld
{
    public string Root { get; }
    public CtyDat Cty { get; }
    public ValueLists Lists { get; }
    public List<(string File, ContestDefinition Def)> Defs { get; } = new();
    public List<SimEntity> Entities { get; } = new();
    public Dictionary<string, SimEntity> ByPrefix { get; } = new(StringComparer.OrdinalIgnoreCase);

    static readonly Lazy<SimWorld> _instance = new(() => new SimWorld());
    public static SimWorld Instance => _instance.Value;

    static string FindRoot()
    {
        var d = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!;
        return d;
    }

    /// <summary>Pesi dei paesi più attivi nei contest (gli altri hanno un peso piccolo uguale per tutti).</summary>
    static readonly Dictionary<string, double> BigWeights = new(StringComparer.OrdinalIgnoreCase)
    {
        ["K"] = 12, ["DL"] = 8, ["I"] = 6, ["UA"] = 6, ["SP"] = 4, ["JA"] = 5, ["G"] = 3, ["F"] = 3, ["EA"] = 3, ["OK"] = 2.5,
        ["UR"] = 3, ["PA"] = 2, ["ON"] = 1.5, ["HA"] = 1.5, ["OM"] = 1.5, ["YO"] = 1.5, ["LZ"] = 1.5, ["9A"] = 1.5, ["S5"] = 1,
        ["OE"] = 1, ["HB"] = 1, ["SM"] = 1.5, ["OH"] = 1.5, ["OZ"] = 1, ["LA"] = 1, ["YU"] = 1.5, ["SV"] = 1, ["CT"] = 1,
        ["EI"] = 0.5, ["GM"] = 0.7, ["GW"] = 0.4, ["GI"] = 0.2, ["YL"] = 0.5, ["LY"] = 0.7, ["ES"] = 0.5, ["EU"] = 0.8,
        ["UA9"] = 3, ["VE"] = 2, ["XE"] = 0.5, ["PY"] = 2, ["LU"] = 1, ["CE"] = 0.5, ["VK"] = 1, ["ZL"] = 0.5, ["ZS"] = 0.5,
        ["BY"] = 1, ["BV"] = 0.5, ["HL"] = 0.8, ["4X"] = 0.5, ["TA"] = 0.6, ["UN"] = 0.3, ["UA2"] = 0.3, ["IT9"] = 0.6,
        ["IS"] = 0.4, ["KH6"] = 0.3, ["KL"] = 0.2, ["KP4"] = 0.3, ["EA8"] = 0.5, ["CT3"] = 0.2, ["CU"] = 0.2, ["YB"] = 0.6,
        ["E7"] = 0.4, ["Z3"] = 0.2, ["4O"] = 0.1, ["T7"] = 0.1, ["9H"] = 0.2, ["HB0"] = 0.05, ["LX"] = 0.1, ["5B"] = 0.1,
        ["OH0"] = 0.05, ["EA6"] = 0.2, ["IG9"] = 0.02, ["GU"] = 0.1, ["GJ"] = 0.1, ["GD"] = 0.1, ["9V"] = 0.1, ["VU"] = 0.3,
        ["YV"] = 0.2, ["HK"] = 0.2, ["CX"] = 0.2, ["OA"] = 0.1, ["PJ2"] = 0.05, ["KH2"] = 0.05, ["JT"] = 0.05, ["HS"] = 0.1,
    };

    /// <summary>Prefissi alternativi (oltre al principale) da provare per avere più prefissi WPX diversi.</summary>
    static readonly Dictionary<string, string[]> AltLetters = new(StringComparer.OrdinalIgnoreCase)
    {
        ["K"] = new[] { "W", "N", "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AI", "AJ", "AK", "KA", "KB", "KC", "KD", "KE", "KF", "KG", "KI", "KJ", "KK", "KM", "KN", "KO", "WA", "WB", "WD", "NA", "NB" },
        ["DL"] = new[] { "DA", "DB", "DC", "DD", "DF", "DG", "DH", "DJ", "DK", "DM", "DO" },
        ["I"] = new[] { "IK", "IZ", "IW", "IU", "IN", "IQ", "IR" },
        ["G"] = new[] { "M", "2E", "G" },
        ["UA"] = new[] { "RA", "RU", "RV", "RW", "RX", "RZ", "R", "UA" },
        ["UA9"] = new[] { "RA", "RU", "RV", "RW", "RK", "R" },
        ["JA"] = new[] { "JA", "JE", "JF", "JG", "JH", "JI", "JJ", "JK", "JL", "JM", "JN", "JO", "JP", "JQ", "JR", "7K", "7L", "7M", "7N" },
        ["F"] = new[] { "F" },
        ["EA"] = new[] { "EA", "EB", "EC", "ED" },
        ["SP"] = new[] { "SP", "SQ", "SO", "SN", "3Z" },
        ["ON"] = new[] { "ON", "OO", "OP", "OQ", "OR", "OS", "OT" },
        ["OK"] = new[] { "OK", "OL" },
        ["VE"] = new[] { "VE", "VA", "VO", "VY" },
        ["PY"] = new[] { "PY", "PU", "PP", "PT", "ZV", "ZY" },
        ["UR"] = new[] { "UR", "UT", "UX", "UY", "US", "UV", "UW", "EM", "EO" },
        ["PA"] = new[] { "PA", "PB", "PD", "PE", "PH", "PI" },
        ["SM"] = new[] { "SM", "SA", "SB", "SE", "SF", "SG", "SK", "SL" },
        ["OH"] = new[] { "OH", "OF", "OG", "OI" },
        ["VK"] = new[] { "VK", "AX" },
        ["9A"] = new[] { "9A" },
        ["YU"] = new[] { "YU", "YT" },
        ["HA"] = new[] { "HA", "HG" },
        ["LZ"] = new[] { "LZ" },
        ["XE"] = new[] { "XE", "XF", "4A" },
    };

    SimWorld()
    {
        Root = FindRoot();
        Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
        Lists = ValueLists.LoadFolder(Path.Combine(Root, "data", "lists"));
        foreach (var f in Directory.GetFiles(Path.Combine(Root, "data", "contests"), "*.json").OrderBy(x => x, StringComparer.Ordinal))
        {
            var def = ContestDefinition.FromJson(File.ReadAllText(f));
            if (!def.IsStationLog) Defs.Add((Path.GetFileNameWithoutExtension(f), def));   // non è un contest: niente doppi né Cabrillo (vedi StationLogTests)
        }
        foreach (var e in Cty.Entities)
        {
            var mp = e.MainPrefix;
            if (mp.Length == 0 || mp.Contains('/') || ByPrefix.ContainsKey(mp)) continue;
            var se = new SimEntity { E = e, Weight = BigWeights.GetValueOrDefault(mp, 0.03) };
            var letters = new List<string> { mp };
            if (AltLetters.TryGetValue(mp, out var alts)) letters.AddRange(alts.Where(a => a != mp));
            foreach (var l in letters)
            {
                if (char.IsDigit(l[^1]))
                {
                    if (Resolves(l, e)) se.Stems.Add(l);
                    continue;
                }
                for (int d = 0; d <= 9; d++)
                    if (Resolves(l + d, e)) se.Stems.Add(l + d);
            }
            if (se.Stems.Count == 0) continue;
            Entities.Add(se);
            ByPrefix[mp] = se;
        }
    }

    bool Resolves(string stem, CtyEntity e)
    {
        // due suffissi diversi: lo stem vale solo se cty.dat li riconduce entrambi al paese (niente nominativi speciali con "=")
        var a = Cty.Lookup(stem + "XQZ"); var b = Cty.Lookup(stem + "KW");
        return a != null && b != null && ReferenceEquals(a.Entity, e) && ReferenceEquals(b.Entity, e);
    }
}
