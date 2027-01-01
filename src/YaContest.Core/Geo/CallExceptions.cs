// YA-CONTEST — GPL-3.0-or-later
// Eccezioni personali al paese di cty.dat: «questo nominativo è di…» (spedizioni con nominativi speciali che cty.dat assegna
// al paese sbagliato). Stanno in un file dell'operatore, che l'aggiornamento di cty.dat non tocca.
using System.Text.RegularExpressions;

namespace YaContest.Core.Geo;

/// <summary>Un nominativo e il suo paese (prefisso principale di cty.dat); le zone, se scritte, valgono più di ogni altra proposta.</summary>
public sealed record CallException(string Call, string Prefix, int? CqZone = null, int? ItuZone = null);

/// <summary>Elenco delle eccezioni: si legge da più thread, ogni modifica mette un elenco nuovo al posto del vecchio.</summary>
public sealed class CallExceptions
{
    public const string FileName = "eccezioni-nominativi.txt";
    const string Head = "# Mie eccezioni a cty.dat: NOMINATIVO = PAESE (zona CQ) [zona ITU]. Le zone si possono lasciare fuori.\r\n# Esempio: TX5X = FO/m (31) [63]\r\n";
    static readonly Regex Line = new(@"^\s*(?<c>[A-Z0-9/]+)\s*=\s*(?<p>[A-Z0-9/]+)\s*(?:\((?<q>\d+)\))?\s*(?:\[(?<u>\d+)\])?\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    volatile Dictionary<string, CallException> _by = new(StringComparer.OrdinalIgnoreCase);

    public int Count => _by.Count;
    public IReadOnlyList<CallException> All => _by.Values.OrderBy(x => x.Call, StringComparer.Ordinal).ToList();
    public CallException? Find(string call) => _by.TryGetValue(call.Trim(), out var e) ? e : null;

    /// <summary>L'eccezione che vale per il nominativo: scritta per lui o, con /P, /QRP, /M…, per il nominativo senza aggiunte.</summary>
    public CallException? For(string call) => _by.Count == 0 ? null : Find(call) ?? Find(CtyDat.EffectiveCall(call.Trim().ToUpperInvariant()));

    public void Set(CallException e)
    {
        var call = e.Call.Trim().ToUpperInvariant();
        _by = new Dictionary<string, CallException>(_by, StringComparer.OrdinalIgnoreCase) { [call] = e with { Call = call } };
    }

    public bool Remove(string call)
    {
        var d = new Dictionary<string, CallException>(_by, StringComparer.OrdinalIgnoreCase);
        if (!d.Remove(call.Trim())) return false;
        _by = d;
        return true;
    }

    public static CallExceptions Parse(string text)
    {
        var res = new CallExceptions();
        foreach (var raw in text.Split('\n'))
        {
            var m = Line.Match(raw.Split('#')[0]);
            if (m.Success) res.Set(new CallException(m.Groups["c"].Value, m.Groups["p"].Value, Zone(m.Groups["q"], 40), Zone(m.Groups["u"], 90)));
        }
        return res;
    }

    static int? Zone(Group g, int max) => g.Success && int.TryParse(g.Value, out var z) && z >= 1 && z <= max ? z : null;

    public static CallExceptions Load(string path) => File.Exists(path) ? Parse(File.ReadAllText(path)) : new();

    public override string ToString() => Head + string.Concat(All.Select(e => $"{e.Call} = {e.Prefix}{(e.CqZone is int q ? $" ({q})" : "")}{(e.ItuZone is int u ? $" [{u}]" : "")}\r\n"));

    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path + ".tmp", ToString());
        File.Move(path + ".tmp", path, true);
    }
}
