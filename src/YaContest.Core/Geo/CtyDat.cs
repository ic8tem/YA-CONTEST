// YA-CONTEST — GPL-3.0-or-later
// Lettore del formato cty.dat / wl_cty.dat di AD1C (https://www.country-files.com).
namespace YaContest.Core.Geo;

public sealed class CtyEntity
{
    public string Name { get; init; } = "";
    public int CqZone { get; init; }
    public int ItuZone { get; init; }
    public string Continent { get; init; } = "";
    public double Lat { get; init; }
    public double Lon { get; init; }   // est positivo (nel file è ovest positivo)
    public string Prefix { get; init; } = "";   // prefisso principale, es. "I", "OH", "*IG9" ...
    public bool IsWaeOnly => Prefix.StartsWith('*');
    public string MainPrefix => Prefix.TrimStart('*');
}

public sealed record CtyMatch(CtyEntity Entity, int CqZone, int ItuZone, string Continent, double Lat, double Lon)
{
    /// <summary>La zona CQ / ITU l'ha scritta l'operatore fra le sue eccezioni: vale più della call history.</summary>
    public bool MyCq { get; init; }
    public bool MyItu { get; init; }
}

public sealed class CtyDat
{
    /// <summary>Eccezioni dell'operatore («questo nominativo è di…»): valgono prima di cty.dat.</summary>
    public CallExceptions? Exceptions { get; set; }
    /// <summary>Le correzioni del log aperto, uguali su tutte le postazioni: valgono prima di quelle dell'operatore. Null = nessun log.</summary>
    public LogCountries? InLog { get; set; }

    /// <summary>La correzione che vale per il nominativo; null = quello che dice cty.dat. Per lui, poi (con /P, /QRP, /M…) per il nominativo senza aggiunte.</summary>
    public CallException? Correction(string call)
    {
        if (InLog is not { Count: > 0 } log) return Exceptions?.For(call);
        call = call.Trim().ToUpperInvariant();
        CallException? One(string c, out bool found)
        {
            found = log.TryGet(c, out var e);   // tolta nel log = trovata, e vale cty.dat
            if (found) return e;
            e = Exceptions?.Find(c); found = e != null;
            return e;
        }
        var mine = One(call, out bool ok);
        return ok ? mine : One(EffectiveCall(call), out _);
    }

    /// <summary>Il contenuto del file: dopo la lettura non cambia, si sostituisce tutto insieme. Lo leggono anche altri thread.</summary>
    sealed class Table
    {
        public readonly Dictionary<string, (CtyEntity E, int? Cq, int? Itu, string? Cont, double? Lat, double? Lon)> Prefix = new(StringComparer.OrdinalIgnoreCase), Exact = new(StringComparer.OrdinalIgnoreCase);
        public int MaxLen;
        public readonly List<CtyEntity> Entities = new();
    }
    volatile Table _t = new();
    public List<CtyEntity> Entities => _t.Entities;

    /// <summary>Prende i paesi di un cty.dat più nuovo. Chi usa già questo elenco (il log aperto, le altre finestre) vede subito quelli nuovi, senza
    /// riaprire niente; le eccezioni dell'operatore restano.</summary>
    public void TakeFrom(CtyDat newer) => _t = newer._t;

    public static CtyDat Load(string path) => Parse(File.ReadAllText(path));

    public static CtyDat Parse(string text)
    {
        var cty = new CtyDat(); var t = cty._t;
        var records = text.Split(';');
        foreach (var rec in records)
        {
            var r = rec.Trim();
            if (r.Length == 0) continue;
            var parts = r.Split(':');
            if (parts.Length < 9) continue;
            var ent = new CtyEntity
            {
                Name = parts[0].Trim(),
                CqZone = int.TryParse(parts[1].Trim(), out var cq) ? cq : 0,
                ItuZone = int.TryParse(parts[2].Trim(), out var itu) ? itu : 0,
                Continent = parts[3].Trim(),
                Lat = Num(parts[4]),
                Lon = -Num(parts[5]),
                Prefix = parts[7].Trim(),
            };
            t.Entities.Add(ent);
            var aliases = string.Join(":", parts.Skip(8)).Replace("\r", "").Replace("\n", "");
            foreach (var raw in aliases.Split(','))
            {
                var a = raw.Trim();
                if (a.Length == 0) continue;
                bool exact = a.StartsWith('=');
                if (exact) a = a[1..];
                int? zcq = null, zitu = null; string? cont = null; double? lat = null, lon = null;
                string core = ParseOverrides(a, ref zcq, ref zitu, ref cont, ref lat, ref lon);
                var v = (ent, zcq, zitu, cont, lat, lon);
                if (exact) t.Exact[core] = v;
                else { t.Prefix[core] = v; t.MaxLen = Math.Max(t.MaxLen, core.Length); }
            }
            // il prefisso principale vale anch'esso come alias
            if (!ent.IsWaeOnly || true)
            {
                var mp = ent.MainPrefix;
                if (!t.Prefix.ContainsKey(mp)) { t.Prefix[mp] = (ent, null, null, null, null, null); t.MaxLen = Math.Max(t.MaxLen, mp.Length); }
            }
        }
        return cty;
    }

    static double Num(string s) => double.TryParse(s.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : 0;

    static string ParseOverrides(string a, ref int? cq, ref int? itu, ref string? cont, ref double? lat, ref double? lon)
    {
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < a.Length; i++)
        {
            char c = a[i];
            if (c == '(' || c == '[' || c == '<' || c == '{' || c == '~')
            {
                char close = c switch { '(' => ')', '[' => ']', '<' => '>', '{' => '}', _ => '~' };
                int j = a.IndexOf(close, i + 1);
                if (j < 0) break;
                var inner = a.Substring(i + 1, j - i - 1);
                switch (c)
                {
                    case '(': if (int.TryParse(inner, out var z1)) cq = z1; break;
                    case '[': if (int.TryParse(inner, out var z2)) itu = z2; break;
                    case '{': cont = inner; break;
                    case '<':
                        var ll = inner.Split('/');
                        if (ll.Length == 2) { lat = Num(ll[0]); lon = -Num(ll[1]); }
                        break;
                }
                i = j;
            }
            else sb.Append(c);
        }
        return sb.ToString();
    }

    /// <summary>Paese del nominativo (gestisce prefissi portatili e suffissi /P /M /MM /QRP).</summary>
    public CtyMatch? Lookup(string call) => string.IsNullOrWhiteSpace(call) ? null : LookupAs(call, Correction(call));

    /// <summary>Il paese del nominativo con questa correzione; null = come in cty.dat.</summary>
    public CtyMatch? LookupAs(string call, CallException? mine)
    {
        if (string.IsNullOrWhiteSpace(call)) return null;
        call = call.Trim().ToUpperInvariant(); var t = _t;
        if (mine != null && t.Entities.FirstOrDefault(e => e.MainPrefix.Equals(mine.Prefix, StringComparison.OrdinalIgnoreCase)) is { } ent)
        {
            // stesso paese di cty.dat: le zone non scritte restano quelle del nominativo (W6 zona 3), altrimenti quelle del paese nuovo
            var m = LookupFile(t, call) is { } f && f.Entity == ent ? f : Make((ent, null, null, null, null, null));
            return m with { CqZone = mine.CqZone ?? m.CqZone, ItuZone = mine.ItuZone ?? m.ItuZone, MyCq = mine.CqZone != null, MyItu = mine.ItuZone != null };
        }
        return LookupFile(t, call);
    }

    static CtyMatch? LookupFile(Table t, string call)
    {
        if (t.Exact.TryGetValue(call, out var ex)) return Make(ex);
        string key = EffectiveCall(call);
        if (t.Exact.TryGetValue(key, out ex)) return Make(ex);
        // KG4 è Guantanamo solo con due lettere dopo il numero (KG4AB) o come prefisso portatile (W1AW/KG4): KG4W e KG4ABC sono USA
        if (key.Length > 3 && key.Length != 5 && key.StartsWith("KG4", StringComparison.Ordinal)) key = "K4" + key[3..];
        for (int len = Math.Min(t.MaxLen, key.Length); len > 0; len--)
            if (t.Prefix.TryGetValue(key[..len], out var v)) return Make(v);
        return null;
    }

    static CtyMatch Make((CtyEntity E, int? Cq, int? Itu, string? Cont, double? Lat, double? Lon) v) =>
        new(v.E, v.Cq ?? v.E.CqZone, v.Itu ?? v.E.ItuZone, v.Cont ?? v.E.Continent, v.Lat ?? v.E.Lat, v.Lon ?? v.E.Lon);

    /// <summary>Riduce "DL/I8ABC/P" a "DL", "I8ABC/IS0" a "IS0" ecc., come fanno i logger da contest.</summary>
    public static string EffectiveCall(string call)
    {
        var parts = call.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 1) return call;
        var ignore = new HashSet<string> { "P", "M", "MM", "AM", "QRP", "QRPP", "A", "B", "LH", "J", "E", "R" };
        var rest = parts.Where(p => !ignore.Contains(p)).ToList();
        if (rest.Count == 0) return parts[0];
        if (rest.Count == 1) return rest[0];
        // un numero da solo cambia l'area: I8ABC/1 → I1ABC (resta lo stesso paese nella maggior parte dei casi)
        var a = rest[0]; var b = rest[1];
        if (b.Length == 1 && char.IsDigit(b[0])) return a;
        // il più corto è il prefisso del paese
        return a.Length <= b.Length ? a : b;
    }
}
