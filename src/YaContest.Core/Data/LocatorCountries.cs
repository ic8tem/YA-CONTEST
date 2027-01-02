// YA-CONTEST — GPL-3.0-or-later
// Di che paesi sono le stazioni note in ogni quadrato dei locatori: un tedesco in JN41 è quasi sempre un locatore copiato male.
using YaContest.Core.Geo;

namespace YaContest.Core.Data;

public sealed class LocatorCountries
{
    /// <summary>Stazioni note nel quadrato perché se ne possa dire qualcosa, e del paese in tutta la banca dati.</summary>
    public const int MinSquare = 8, MinCountry = 150;
    /// <summary>Un paese è di casa in un quadrato con almeno tante stazioni note e almeno questa parte del totale: sotto sono stazioni in
    /// vacanza o dati sbagliati. Tarato su MasterVHF.dta, vhf.csv e l'elenco EME: meno dell'1% delle stazioni vere darebbe l'avviso.</summary>
    public const int MinLocal = 4;
    public const double MinShare = 0.02;

    readonly Dictionary<string, Dictionary<string, int>> _squares = new();
    readonly Dictionary<string, int> _countries = new();
    readonly CtyDat _cty;
    readonly LocatorDatabase _db;
    readonly object _gate;

    /// <param name="gate">Chi usa la banca dati da più parti passa il suo lucchetto: si tiene un nominativo alla volta.</param>
    public LocatorCountries(LocatorDatabase db, CtyDat cty, object? gate = null)
    {
        _cty = cty; _db = db; _gate = gate ?? new object();
        string[] calls;
        lock (_gate) calls = db.Calls.ToArray();
        foreach (var call in calls)
        {
            if (Country(call) is not { } c) continue;
            bool any = false;
            foreach (var sq in Squares(call))
            {
                if (!_squares.TryGetValue(sq, out var d)) _squares[sq] = d = new();
                d[c] = d.GetValueOrDefault(c) + 1; any = true;
            }
            if (any) _countries[c] = _countries.GetValueOrDefault(c) + 1;
        }
    }

    List<string> Squares(string call)
    {
        lock (_gate) return _db.Lookup(call).Candidates.Select(x => x.Locator[..4]).Distinct().ToList();
    }

    /// <summary>Paesi divisi solo nel DXCC: chi abita in uno opera spesso nell'altro con lo stesso nominativo.</summary>
    static string Group(string p) => p switch
    {
        "IS" or "IT9" or "IG9" or "HV" or "1A" => "I",
        "GM" or "GM/s" or "GW" or "GI" or "GD" or "GJ" or "GU" => "G",
        "EA6" or "EA8" or "EA9" => "EA", "TK" => "F", "SV5" or "SV9" or "SY" => "SV", "OH0" or "OJ0" => "OH", "CT3" or "CU" => "CT",
        "JW" or "JW/b" or "JX" => "LA", "OY" or "OX" => "OZ", "UA2" or "UA9" => "UA", "TA1" => "TA", "E7" or "YU" or "Z6" => "YU",
        _ => p,
    };

    /// <summary>Gruppo di paesi del nominativo; null per chi è in mare o in volo, o se il paese non si sa.</summary>
    string? Country(string call)
    {
        call = call.Trim().ToUpperInvariant();
        if (call.EndsWith("/MM", StringComparison.Ordinal) || call.EndsWith("/AM", StringComparison.Ordinal)) return null;
        return _cty.Lookup(call) is { } m ? Group(m.Entity.MainPrefix) : null;
    }

    /// <summary>
    /// «JN41: qui non si conoscono stazioni DL», o null. Solo se il quadrato ha abbastanza stazioni note, il paese è ben conosciuto ma non è
    /// di casa né lì né nei quadrati vicini (così chi sta al confine non dà avvisi), e quella stazione non risulta già proprio lì.
    /// </summary>
    public string? Warning(string call, string? locator)
    {
        var loc = (locator ?? "").Trim().ToUpperInvariant();
        if (loc.Length < 4 || !Locator.IsValid(loc[..4]) || Country(call) is not { } c || _countries.GetValueOrDefault(c) < MinCountry) return null;
        var sq = loc[..4];
        if (!_squares.TryGetValue(sq, out var here) || here.Values.Sum() < MinSquare) return null;
        int x = (sq[0] - 'A') * 10 + sq[2] - '0', y = (sq[1] - 'A') * 10 + sq[3] - '0';
        for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                int a = (x + dx + 180) % 180, b = y + dy;
                if (b is < 0 or > 179) continue;
                if (_squares.TryGetValue($"{(char)('A' + a / 10)}{(char)('A' + b / 10)}{a % 10}{b % 10}", out var d)
                    && d.GetValueOrDefault(c) is >= MinLocal and var k && k >= MinShare * d.Values.Sum()) return null;
            }
        if (Squares(call.Trim().ToUpperInvariant()).Contains(sq)) return null;
        return $"{sq}: qui non si conoscono stazioni {_cty.Lookup(call)!.Entity.MainPrefix}";
    }

    /// <summary>Contest via Luna: lì un nominativo può essere dovunque e i locatori si scambiano di rado.</summary>
    public static bool Applies(Contest.ContestDefinition def) => !def.Id.Contains("EME", StringComparison.OrdinalIgnoreCase) && !def.Id.Contains("MOON", StringComparison.OrdinalIgnoreCase) && !def.Name.Contains("EME", StringComparison.Ordinal);
}
