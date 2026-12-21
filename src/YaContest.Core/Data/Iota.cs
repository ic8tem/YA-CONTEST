// YA-CONTEST — GPL-3.0-or-later
using System.Text.Json;
using System.Text.RegularExpressions;

namespace YaContest.Core.Data;

/// <param name="Dxcc">Primo paese DXCC del gruppo (0 se non indicato).</param>
/// <param name="Dxccs">Tutti i paesi DXCC del gruppo: in groups.json "dxcc_num" può essere un elenco ("223,294,279" per EU-005 Great Britain).</param>
public sealed record IotaGroup(string Ref, string Name, int Dxcc, double LatMin, double LatMax, double LonMin, double LonMax, IReadOnlyList<int>? Dxccs = null)
{
    public IReadOnlyList<int> AllDxcc => Dxccs ?? (Dxcc > 0 ? new[] { Dxcc } : Array.Empty<int>());
}

/// <summary>
/// Riferimenti IOTA dai file JSON ufficiali (groups.json, dxcc_matches_one_iota.json di iota-world.org).
/// I file NON sono inclusi nel programma (uso personale non commerciale): vanno scaricati dall'utente.
/// </summary>
public sealed class Iota
{
    static readonly Regex RefRx = new(@"^(AF|AN|AS|EU|NA|OC|SA)-?(\d{1,3})$", RegexOptions.Compiled);
    readonly Dictionary<string, IotaGroup> _groups = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<int, string> _dxccOne = new();

    public int Count => _groups.Count;
    public IEnumerable<IotaGroup> Groups => _groups.Values;

    /// <summary>Normalizza "eu131", "EU131", "EU-131", "EU-0131"... in "EU-131". Restituisce null se non valido nel formato.</summary>
    public static string? Normalize(string? s)
    {
        if (s == null) return null;
        var m = RefRx.Match(s.Trim().ToUpperInvariant().Replace(" ", ""));
        if (!m.Success) return null;
        int n = int.Parse(m.Groups[2].Value);
        if (n <= 0) return null;
        return $"{m.Groups[1].Value}-{n:000}";
    }

    public static Iota Parse(string groupsJson, string? dxccMatchesJson = null)
    {
        var io = new Iota();
        using (var doc = JsonDocument.Parse(groupsJson))
        {
            foreach (var e in doc.RootElement.EnumerateArray())
            {
                var r = Normalize(Str(e, "refno"));
                if (r == null) continue;
                var dx = Str(e, "dxcc_num").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(Int).Where(n => n > 0).ToArray();
                io._groups[r] = new IotaGroup(r, Str(e, "name"), dx.Length > 0 ? dx[0] : 0,
                    Dbl(Str(e, "latitude_min")), Dbl(Str(e, "latitude_max")), Dbl(Str(e, "longitude_min")), Dbl(Str(e, "longitude_max")), dx);
            }
        }
        if (dxccMatchesJson != null)
        {
            using var doc = JsonDocument.Parse(dxccMatchesJson);
            foreach (var e in doc.RootElement.EnumerateArray())
            {
                var r = Normalize(Str(e, "refno"));
                int dx = Int(Str(e, "dxcc_num"));
                if (r != null && dx > 0) io._dxccOne[dx] = r;
            }
        }
        return io;
    }

    public static Iota LoadFolder(string dir)
    {
        var g = Path.Combine(dir, "groups.json");
        var d = Path.Combine(dir, "dxcc_matches_one_iota.json");
        return Parse(File.ReadAllText(g), File.Exists(d) ? File.ReadAllText(d) : null);
    }

    /// <summary>Vero se il riferimento (anche non normalizzato) esiste nell'elenco.</summary>
    public bool IsValid(string? reference) { var n = Normalize(reference); return n != null && _groups.ContainsKey(n); }

    public IotaGroup? Get(string reference) { var n = Normalize(reference); return n != null && _groups.TryGetValue(n, out var g) ? g : null; }

    /// <summary>Per le entità DXCC che coincidono con un solo gruppo IOTA restituisce il riferimento (es. per precompilare).</summary>
    public string? OnlyIotaForDxcc(int dxcc) => _dxccOne.TryGetValue(dxcc, out var r) ? r : null;

    public IEnumerable<IotaGroup> ForDxcc(int dxcc) => _groups.Values.Where(g => g.AllDxcc.Contains(dxcc));

    /// <summary>Come elenco di valori ammessi per <see cref="ValueLists"/>.</summary>
    public IEnumerable<ListEntry> AsListEntries() => _groups.Values.Select(g => new ListEntry(g.Ref, g.Name, new[] { string.Join(",", g.AllDxcc) }));

    static string Str(JsonElement e, string p) =>
        e.TryGetProperty(p, out var v) ? (v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : v.ToString()) : "";
    static int Int(string s) => int.TryParse(s, out var i) ? i : 0;
    static double Dbl(string s) => double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : 0;
}
