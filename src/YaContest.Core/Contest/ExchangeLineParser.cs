// YA-CONTEST — GPL-3.0-or-later
// Testo ricevuto in RTTY (o in un altro modo digitale): un clic su una riga riempie tutto lo scambio. In RTTY lo scambio
// si ripete quasi sempre («599 123 123», «599 KR KR», «599 05 MA 05 MA»): i valori ripetuti si prendono una volta sola;
// se le ripetizioni non coincidono («599 123 128») si sceglie la più probabile e si segnala lo scambio incerto.
using System.Text.RegularExpressions;
using YaContest.Core.Data;

namespace YaContest.Core.Contest;

/// <summary>Risultato della lettura di una riga: un valore per campo (null = non trovato) e i campi incerti.</summary>
public sealed class ExchangeLineResult
{
    public string?[] Values { get; init; } = Array.Empty<string?>();
    /// <summary>Indici dei campi in cui le ripetizioni non coincidono.</summary>
    public List<int> Uncertain { get; } = new();
    /// <summary>Per i campi incerti: tutti i valori letti (es. «123/128»).</summary>
    public Dictionary<int, List<string>> Alternatives { get; } = new();
    public int Filled => Values.Count(v => v != null);
    public bool IsUncertain => Uncertain.Count > 0;
}

public static class ExchangeLineParser
{
    // parole di servizio che in RTTY stanno attorno allo scambio (se ripetuta e in elenco resta: «DE» è anche il powiat di Dębica)
    static readonly HashSet<string> Noise = new(StringComparer.OrdinalIgnoreCase)
    {
        "TU", "TNX", "TKS", "QSL", "DE", "K", "KN", "BK", "CQ", "TEST", "CONTEST", "QRZ", "NR", "NO", "R", "RR", "UR", "RST",
        "GL", "GM", "GA", "GE", "73", "EE", "SK", "AR", "PSE", "AGN", "ALL", "FB", "OK", "HW", "CPY", "QRL", "SRI", "QSO", "B4", "DUPE",
        "SPDX", "WW", "WPX", "MY", "ES", "5NN",
    };

    /// <summary>Parola di servizio (TU, CQ, DE, BK…), non una sigla dello scambio.</summary>
    public static bool IsNoise(string word) => Noise.Contains(word);

    static readonly Regex CallLike = new(@"^(?=.*[A-Z])(?=.*\d)[A-Z0-9]{1,3}\d[A-Z0-9]*[A-Z](/[A-Z0-9]+)?$|^[A-Z0-9]+/[A-Z0-9]+$", RegexOptions.Compiled);
    static readonly Regex IotaLike = new(@"^[A-Z]{2}-?\d{3}$", RegexOptions.Compiled);

    enum Cls { Rst, Number, Locator, Iota, Word }

    static Cls ClassOf(ExchangeField f) => f.Kind switch
    {
        "rst" => Cls.Rst,
        "ituzone" when f.Hq => Cls.Word,   // zona o sigla dell'associazione (IARU HF)
        "serial" or "cqzone" or "ituzone" or "number" or "year" => Cls.Number,
        "locator" or "locator4" => Cls.Locator,
        "iota" => Cls.Iota,
        _ => Cls.Word,   // provincia, sezione, stato, ASC, testo, potenza…
    };

    static bool IsRst(string t) => t.Length is 2 or 3 && t[0] is >= '1' and <= '5' && t[1] is >= '1' and <= '9' && (t.Length == 2 || t[2] is >= '1' and <= '9');

    /// <summary>Il valore va bene per il campo? (zona CQ 1–40, ITU 1–90, progressivo fino a 5 cifre, elenco…).</summary>
    internal static bool Fits(ExchangeField f, string t, Func<string, string, bool>? inList)
    {
        switch (f.Kind)
        {
            case "rst": return IsRst(t);
            case "serial": return t.Length <= 5 && t.All(char.IsDigit);
            case "cqzone": return t.Length <= 2 && int.TryParse(t, out var z) && z is >= 1 and <= 40;
            case "ituzone" when f.Hq && t.Any(char.IsLetter): return t.Length <= 6 && !CallLike.IsMatch(t);
            case "ituzone": return t.Length <= 2 && int.TryParse(t, out var u) && u is >= 1 and <= 90;
            case "number": case "year": return t.Length <= 6 && t.All(char.IsDigit);
            case "locator": return t.Length is 6 or 8 && Geo.Locator.IsValid(t);
            case "locator4": return t.Length == 4 && Geo.Locator.IsValid(t);
            case "iota": return IotaLike.IsMatch(t);
            case "power": return t.All(char.IsDigit) || t is "KW" or "K" or "1K" or "1KW" or "QRP" or "LP" or "HP" || Regex.IsMatch(t, @"^\d+(W|K|KW)$");
        }
        if (CallLike.IsMatch(t)) return false;           // un nominativo non è una sigla
        if (f.List != null && inList != null) return t.Any(char.IsLetter) && t.Length <= 6;   // la scelta fra i candidati preferisce poi quelli in elenco
        return t.Any(char.IsLetter) && t.Length <= 12 || f.Kind is "text" or "qth" && t.All(char.IsDigit);
    }

    /// <summary>
    /// Legge una riga di testo ricevuto e propone un valore per ogni campo dello scambio.
    /// <paramref name="fields"/>: campi dello scambio della stazione (FieldsFor); <paramref name="calls"/>: nominativi da
    /// saltare (il mio, il suo); <paramref name="inList"/>: (elenco, valore) è nell'elenco; <paramref name="serialHint"/>:
    /// progressivo atteso circa (per scegliere fra due progressivi diversi).
    /// </summary>
    public static ExchangeLineResult Parse(string line, IList<ExchangeField> fields, IEnumerable<string>? calls = null,
        Func<string, string, bool>? inList = null, int? serialHint = null)
    {
        var res = new ExchangeLineResult { Values = new string?[fields.Count] };
        if (fields.Count == 0 || string.IsNullOrWhiteSpace(line)) return res;
        var skip = new HashSet<string>((calls ?? Array.Empty<string>()).Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c.Trim().ToUpperInvariant()));
        var raw = Regex.Split(line.ToUpperInvariant(), @"[^A-Z0-9/\-]+").Where(t => t.Length > 0).Select(t => t.Trim('-')).Where(t => t.Length > 0).ToList();
        // «599-123-123» e «5NN»
        raw = raw.SelectMany(t => t.Contains('-') && !IotaLike.IsMatch(t) ? t.Split('-', StringSplitOptions.RemoveEmptyEntries) : new[] { t })
                 .Select(t => t == "5NN" ? "599" : t).ToList();
        var counts = raw.GroupBy(t => t).ToDictionary(g => g.Key, g => g.Count());
        // parole di servizio: via, salvo se ripetute e in un elenco del contest («DE DE» = powiat di Dębica, non «CQ CQ»)
        bool Kept(string t) => !Noise.Contains(t) || counts[t] >= 2 && inList != null && fields.Any(f => f.List != null && inList(f.List, t));
        var toks = raw.Where(t => !skip.Contains(t) && !(skip.Contains(t.Split('/')[0]) && t.Contains('/')) && Kept(t)).ToList();
        if (toks.Count == 0) return res;

        // RST: il primo che compare (in RTTY quasi sempre 599); tutte le sue ripetizioni si tolgono
        var used = new bool[toks.Count];
        for (int fi = 0; fi < fields.Count; fi++)
        {
            if (ClassOf(fields[fi]) != Cls.Rst) continue;
            int k = toks.FindIndex(t => IsRst(Ita2Shift.ForField(t, "rst")));
            if (k < 0) continue;
            var v = Ita2Shift.ForField(toks[k], "rst");
            res.Values[fi] = v;
            // si tolgono tutte le ripetizioni dell'RST («599 599 123»)
            for (int j = 0; j < toks.Count; j++) if (Ita2Shift.ForField(toks[j], "rst") == v) used[j] = true;
            int left = toks.Where((t, j) => !used[j]).Count();
            bool needNum = fields.Any(f => ClassOf(f) == Cls.Number);
            if (left == 0 && needNum)
            {
                // tutto uguale all'RST: il primo è l'RST, gli altri il numero
                for (int j = k + 1; j < toks.Count; j++) used[j] = false;
            }
            break;
        }

        // gli altri campi: per ogni classe i token che le vanno bene, in ordine; se ci sono più campi della stessa classe
        // la riga si legge a giro (campo j = token j, j+n, j+2n…), come lo scambio ripetuto «05 MA 05 MA»
        foreach (var grp in Enumerable.Range(0, fields.Count).Where(i => ClassOf(fields[i]) != Cls.Rst).GroupBy(i => ClassOf(fields[i])).OrderBy(g => g.Key == Cls.Word ? 1 : 0))
        {
            var idx = grp.ToList();
            var cand = new List<(int pos, string v)>();
            for (int j = 0; j < toks.Count; j++)
            {
                if (used[j]) continue;
                var t = toks[j];
                var conv = grp.Key == Cls.Number ? Ita2Shift.ForField(t, fields[idx[0]].Kind) : t;
                bool ok = grp.Key switch
                {
                    Cls.Number => conv.All(char.IsDigit) && idx.Any(i => Fits(fields[i], conv, inList)),
                    Cls.Locator => idx.Any(i => Fits(fields[i], t, inList)),
                    Cls.Iota => IotaLike.IsMatch(t),
                    _ => idx.Any(i => Fits(fields[i], t, inList)),
                };
                if (ok) cand.Add((j, grp.Key == Cls.Iota && !t.Contains('-') ? t[..2] + "-" + t[2..] : conv));
            }
            if (cand.Count == 0) continue;
            int n = idx.Count;
            for (int r = 0; r < n; r++)
            {
                var fi = idx[r];
                var mine = n == 1 ? cand : cand.Where((c, q) => q % n == r).ToList();
                mine = mine.Where(c => Fits(fields[fi], c.v, inList)).ToList();
                if (mine.Count == 0) continue;
                var pick = Choose(fields[fi], mine.Select(c => c.v).ToList(), inList, serialHint, out var distinct);
                res.Values[fi] = pick;
                foreach (var c in mine) used[c.pos] = true;
                if (distinct.Count > 1) { res.Uncertain.Add(fi); res.Alternatives[fi] = distinct; }
            }
        }
        return res;
    }

    /// <summary>Il valore più probabile fra quelli letti: in elenco prima, poi il più ripetuto, poi il più vicino al
    /// progressivo atteso, poi il primo.</summary>
    static string Choose(ExchangeField f, List<string> vals, Func<string, string, bool>? inList, int? serialHint, out List<string> distinct)
    {
        distinct = vals.Distinct().ToList();
        if (distinct.Count == 1) return distinct[0];
        IEnumerable<string> pool = distinct;
        if (f.List != null && inList != null)
        {
            var listed = distinct.Where(v => inList(f.List, v) || inList(f.List, f.Canonical(v))).ToList();
            if (listed.Count > 0)
            {
                pool = listed;
                // i valori fuori elenco (letti male) non rendono incerto lo scambio se uno solo è in elenco
                if (listed.Count == 1) { distinct = listed; return listed[0]; }
            }
        }
        var counts = vals.GroupBy(v => v).ToDictionary(g => g.Key, g => g.Count());
        int best = pool.Max(v => counts[v]);
        var top = pool.Where(v => counts[v] == best).ToList();
        if (top.Count > 1 && f.Kind == "serial" && serialHint is int h && top.All(v => int.TryParse(v, out _)))
            return top.OrderBy(v => Math.Abs(int.Parse(v) - h)).First();
        return top[0];
    }
}
