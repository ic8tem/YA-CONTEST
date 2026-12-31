// YA-CONTEST — GPL-3.0-or-later
// Pagine web delle statistiche di un contest: un piccolo sito statico (si apre anche dal disco e va su qualunque spazio web).
// Nelle pagine pubbliche non entrano nomi, e-mail, indirizzi né locatori precisi: della stazione resta il quadrato di 4
// caratteri. I rapporti con gli errori vanno in una cartella a parte, da mandare a ciascuno il suo.
using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.LogCheck;

public sealed class SiteOptions
{
    /// <summary>Cartella data del programma (stats, maps).</summary>
    public string DataDir { get; set; } = Path.Combine(AppContext.BaseDirectory, "data");
    /// <summary>Elenco IOTA scaricato dall'utente; null = niente isole sulla mappa. Nelle pagine vanno solo i gruppi collegati.</summary>
    public Iota? Iota { get; set; }
    public string Version { get; set; } = "";
    /// <summary>Pagina di ogni stazione oltre alla classifica.</summary>
    public bool StationPages { get; set; } = true;
}

/// <summary>Un'area di chiamata della mappa (da data/maps/callarea.csv, ripreso da YA-PROP).</summary>
public sealed record CallArea(string Country, string Label, string Name, double Lat, double Lon);

public static class CallAreas
{
    public static List<CallArea> Load(string path) => !File.Exists(path) ? new() : File.ReadLines(path).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split(';'))
        .Where(f => f.Length >= 5 && double.TryParse(f[3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out _))
        .Select(f => new CallArea(f[0], f[1], f[2], double.Parse(f[3], System.Globalization.CultureInfo.InvariantCulture), double.Parse(f[4], System.Globalization.CultureInfo.InvariantCulture))).ToList();

    /// <summary>
    /// Area di un nominativo, solo dal nominativo (chi ha cambiato casa tenendo il suo sfugge). Tre forme: prefisso intero
    /// («PP5», «IT9»), cifra («W3»: vale la cifra), lettera del suffisso («LU-D», «UR-E»).
    /// </summary>
    public static CallArea? Of(string call, IReadOnlyList<CallArea> areas)
    {
        if (areas.Count == 0) return null;
        var parts = call.ToUpperInvariant().Split('/');
        var c = parts.OrderByDescending(p => p.Length).First();
        if (parts.FirstOrDefault(p => p != c && p.Length is >= 2 and <= 4 && char.IsLetter(p[0]) && char.IsDigit(p[^1])) is { } pre) c = pre;     // W4/I8ABC
        int d = -1; for (int i = 1; i < c.Length; i++) if (char.IsDigit(c[i])) { d = i; if (i + 1 < c.Length && char.IsDigit(c[i + 1])) continue; break; }
        if (d < 0) return null;
        char digit = parts.FirstOrDefault(p => p.Length == 1 && char.IsDigit(p[0])) is { } mv ? mv[0] : c[d];                                       // K1ABC/7
        var suffix = c[(d + 1)..];
        var byLetter = areas.Where(a => a.Label.Contains('-')).ToList();
        if (byLetter.Count > 0) return byLetter.Where(a => suffix.StartsWith(a.Label[(a.Label.IndexOf('-') + 1)..], StringComparison.Ordinal)).OrderByDescending(a => a.Label.Length).FirstOrDefault();
        var pfx = c[..d] + digit;
        return areas.FirstOrDefault(a => a.Label == pfx) ?? areas.FirstOrDefault(a => a.Label[^1] == digit);
    }
}

public static partial class StatsSite
{
    static readonly JsonSerializerOptions J = new() { Encoder = JavaScriptEncoder.Default };   // «<» e «&» restano innocui dentro la pagina
    static string H(string s) => WebUtility.HtmlEncode(s);
    static string T(string s) => Lang.T(s);

    sealed class Place { public int Q; public HashSet<string> Bands = new(); }

    /// <summary>Nome del file di una stazione: solo lettere e cifre.</summary>
    static string PageOf(string call) => new string(call.Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray()).ToLowerInvariant() + ".html";

    /// <summary>Tutto il sito: classifica, attività, mappa e una pagina per stazione. Restituisce la pagina iniziale.</summary>
    public static string Write(string outDir, ContestDefinition def, CtyDat? cty, IReadOnlyList<StationResult> res, SiteOptions o)
    {
        Directory.CreateDirectory(outDir); WriteAssets(outDir, o);
        var areas = CallAreas.Load(Path.Combine(o.DataDir, "maps", "callarea.csv"));
        var times = res.SelectMany(r => r.Log.Qsos).Select(q => q.TimeUtc).ToList();
        var bands = BandsOf(def, res.SelectMany(r => r.Log.Qsos));
        var ranked = res.Where(r => !r.Log.CheckLog).ToList();
        bool crossed = res.Count > 1;
        if (o.StationPages) foreach (var r in res) File.WriteAllText(Path.Combine(outDir, PageOf(r.Log.Call)), StationPage(def, cty, r, o, areas, crossed));

        var all = res.SelectMany(r => Kept(r)).ToList();
        var from = times.Count > 0 ? times.Min() : DateTime.UtcNow; var t0 = new DateTime(from.Year, from.Month, from.Day, from.Hour, 0, 0, DateTimeKind.Utc);
        var top5 = ranked.Take(5).Where(r => r.Log.Qsos.Count > 0).ToList();
        var data = new Dictionary<string, object?>
        {
            ["t"] = Texts(), ["bands"] = bands, ["t0"] = Ms(t0), ["crossed"] = crossed,
            ["rank"] = res.OrderBy(r => r.Log.CheckLog).Select(r => new
            {
                call = r.Log.Call, page = o.StationPages ? PageOf(r.Log.Call) : null, dxcc = r.Log.Me.Country, cat = r.Log.CheckLog ? "Check log" : r.Log.Category, qso = r.Final.Qsos, pts = r.Final.Points,
                mult = r.Final.Mults, score = r.FinalScore, claimed = r.Log.Claimed, err = Math.Round(r.ErrorPct, 1), off = r.Log.CheckLog,
            }),
            ["hours"] = Hours(all, t0, bands),
            ["cum"] = top5.Select(r => new { name = r.Log.Call, c = Cumulative(Kept(r), t0, times) }),
            ["map"] = MapOf(all, null, cty, areas, def, o, bands),
            ["top"] = TopCountries(all, cty),
        };
        var sb = new StringBuilder();
        Tiles(sb, (T("Log ricevuti"), N(res.Count)), (T("QSO nei log"), N(res.Sum(r => r.Log.Qsos.Count))), (T("Nominativi diversi"), N(all.Select(q => q.Call).Distinct().Count())),
            (T("Paesi collegati"), N(all.Select(q => q.Country).Where(c => c.Length > 0).Distinct().Count())), (crossed ? T("QSO verificati") : "", crossed ? Pct(res.Sum(r => r.Verified), res.Sum(r => r.Qsos.Count)) : ""));
        Section(sb, "rank", T("Classifica"), crossed ? T("Punteggio dopo l'incrocio dei log; accanto quello dichiarato. Non è il risultato ufficiale del contest.") : "");
        Section(sb, "map", T("Mappa dei collegamenti"), T("Pieno: collegato. Solo contorno: collegato su un'altra banda. Trascina per spostarti, rotella o due dita per ingrandire."));
        sb.Append("<div class=\"two\">"); Section(sb, "hours", T("QSO per ora"), T("Tutti i log insieme, ore UTC")); Section(sb, "cum", T("QSO accumulati"), T("Le prime cinque stazioni")); sb.Append("</div>");
        Section(sb, "top", T("Paesi più collegati"), "");
        // quali caratteri si copiano male, senza dire chi
        var cw = CopyErrors.Count(res.SelectMany(r => r.Qsos));
        if (cw.Count > 0)
        {
            data["copy"] = cw.Take(15).Select(x => new object[] { CopyErrors.Show(x.E.Sent), CopyErrors.Show(x.E.Got), x.N });
            Section(sb, "copy", T("Caratteri CW copiati male"), T("Dall'incrocio di tutti i log: nominativi e scambi trasmessi e come sono stati scritti."));
        }
        var path = Path.Combine(outDir, "index.html");
        File.WriteAllText(path, Page(def.Name, Dates(times), sb.ToString(), data, o, null));
        return path;
    }

    /// <summary>Le statistiche di un log solo, come pagina iniziale del sito.</summary>
    public static string WriteSingle(string outDir, ContestDefinition def, CtyDat? cty, StationResult r, SiteOptions o)
    {
        Directory.CreateDirectory(outDir); WriteAssets(outDir, o);
        var path = Path.Combine(outDir, "index.html");
        File.WriteAllText(path, StationPage(def, cty, r, o, CallAreas.Load(Path.Combine(o.DataDir, "maps", "callarea.csv")), false, single: true));
        return path;
    }

    /// <summary>Rapporti degli errori, uno per stazione: NON vanno pubblicati, ciascuno riceve il suo.</summary>
    public static int WriteReports(string dir, ContestDefinition def, IReadOnlyList<StationResult> res)
    {
        Directory.CreateDirectory(dir);
        foreach (var r in res) File.WriteAllText(Path.Combine(dir, Path.ChangeExtension(PageOf(r.Log.Call), ".txt")), CrossCheck.Report(r, def.Name), new UTF8Encoding(true));
        return res.Count;
    }

    static List<Qso> Kept(StationResult r) => r.Qsos.Where(q => !q.Removed && !q.Qso.IsDupe && !q.Qso.XQso).Select(q => q.Qso).ToList();

    static string StationPage(ContestDefinition def, CtyDat? cty, StationResult r, SiteOptions o, List<CallArea> areas, bool crossed, bool single = false)
    {
        var log = Kept(r); var bands = BandsOf(def, log); var times = log.Select(q => q.TimeUtc).ToList();
        var stats = RateStats.Compute(log, times.Count > 0 ? times.Max() : DateTime.UtcNow);
        var from = times.Count > 0 ? times.Min() : DateTime.UtcNow; var t0 = new DateTime(from.Year, from.Month, from.Day, from.Hour, 0, 0, DateTimeKind.Utc);
        var conts = new[] { "EU", "AF", "AS", "OC", "NA", "SA" }.Select(c => new object[] { c, bands.Select(b => log.Count(q => q.Band == b && q.Continent == c)).ToArray() }).Where(x => ((int[])x[1]).Sum() > 0).ToList();
        var labels = def.Mults.Where(m => m.Label.Length > 0).GroupBy(m => m.Id).ToDictionary(g => g.Key, g => T(g.First().Label));
        var mults = r.Final.MultsById.Where(m => m.Value > 0).Select(m => new object[] { labels.GetValueOrDefault(m.Key, m.Key), bands.Select(b => r.Final.ByBand.Where(x => x.Band == b).Sum(x => x.Mults.GetValueOrDefault(m.Key))).ToArray() }).ToList();
        var sq = r.Log.Me.Locator.Length >= 4 && Locator.IsValid(r.Log.Me.Locator) ? r.Log.Me.Locator[..4].ToUpperInvariant() : "";
        var data = new Dictionary<string, object?>
        {
            ["t"] = Texts(), ["call"] = r.Log.Call, ["bands"] = bands, ["t0"] = Ms(t0), ["hours"] = Hours(log, t0, bands),
            ["cum"] = log.Count == 0 ? Array.Empty<object>() : new object[] { new { name = r.Log.Call, c = Cumulative(log, t0, times) } },
            ["cont"] = conts, ["mults"] = mults, ["top"] = TopCountries(log, cty), ["map"] = MapOf(log, Home(r, sq, cty), cty, areas, def, o, bands),
        };
        // contest a distanza (VHF): distanze a passi di 100 km e i collegamenti più lontani
        bool far = def.Rcvd.Values.Any(l => l.Any(f => f.Kind is "locator" or "locator4")) && log.Any(q => q.DistanceKm > 0);
        if (far)
        {
            int step = log.Max(q => q.DistanceKm) > 3000 ? 1000 : 100, last = Math.Min(20, (int)(log.Max(q => q.DistanceKm) / step) + 1);
            data["dist"] = Enumerable.Range(0, last).Select(i => new { l = i * step, n = bands.Select(b => log.Count(q => q.Band == b && Math.Min(last - 1, (int)(q.DistanceKm / step)) == i)).ToArray() });
            data["odx"] = log.OrderByDescending(q => q.DistanceKm).Take(15).Select(q => new object[] { q.Call, q.RcvdExch.LastOrDefault(x => x.Length is 4 or 6 && Locator.IsValid(x)) is { } l ? l[..4].ToUpperInvariant() : "", q.Band, q.Mode.ToString(), q.TimeUtc.ToString("HH:mm"), Math.Round((double)q.DistanceKm) });
        }
        var sb = new StringBuilder();
        Tiles(sb, (T("Punteggio"), N(r.FinalScore)), ("QSO", N(r.Final.Qsos)), (T("Punti"), N(r.Final.Points)), ("QTC", r.Final.Qtcs > 0 ? N(r.Final.Qtcs) : ""), (T("Moltiplicatori"), r.Final.Mults > 0 ? N(r.Final.Mults) : ""),
            (T("Ora migliore"), stats.Best60Min.Qsos > 0 ? N(stats.Best60Min.Qsos) + " QSO" : ""), (T("QSO più lontano"), r.Final.OdxKm > 0 ? $"{N(r.Final.OdxKm)} km" : ""));
        Section(sb, "map", T("Mappa dei collegamenti"), T("Pieno: collegato. Solo contorno: collegato su un'altra banda. Trascina per spostarti, rotella o due dita per ingrandire."));
        sb.Append("<div class=\"two\">"); Section(sb, "hours", T("QSO per ora"), T("Ore UTC, senza doppi")); Section(sb, "cum", T("QSO accumulati"), ""); sb.Append("</div>");
        sb.Append("<div class=\"two\">"); if (conts.Count > 0) Section(sb, "cont", T("QSO per continente e banda"), ""); if (mults.Count > 0) Section(sb, "mults", T("Moltiplicatori per banda"), ""); sb.Append("</div>");
        if (far) { sb.Append("<div class=\"two\">"); Section(sb, "dist", T("QSO per distanza"), "km"); Section(sb, "odx", T("QSO più lontani"), ""); sb.Append("</div>"); }
        Section(sb, "top", T("Paesi più collegati"), "");
        if (crossed)
        {
            sb.Append("<section><h2>").Append(H(T("Controllo"))).Append("</h2><div class=\"scroll\"><table><tbody>");
            foreach (var g in r.Qsos.GroupBy(q => q.Verdict).OrderBy(g => g.Key)) sb.Append("<tr><td>").Append(H(T(CrossCheck.NameOf(g.Key)))).Append("</td><td class=\"n\">").Append(N(g.Count())).Append("</td></tr>");
            sb.Append("</tbody></table></div></section>");
        }
        var sub = string.Join(" · ", new[] { single ? def.Name : "", Dates(times), r.Log.Category, sq }.Where(x => x.Length > 0));
        return Page(r.Log.Call, sub, sb.ToString(), data, o, single ? null : def.Name);
    }

    // ------------------------------------------------------------------ dati
    /// <summary>Bande nell'ordine dei colori: quelle del contest, al massimo otto (le altre si vedono solo nei totali).</summary>
    static List<string> BandsOf(ContestDefinition def, IEnumerable<Qso> qsos)
    {
        var used = qsos.Select(q => q.Band).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return Band.All.Select(b => b.Name).Where(used.Contains).Take(8).ToList();
    }

    static long Ms(DateTime t) => new DateTimeOffset(DateTime.SpecifyKind(t, DateTimeKind.Utc)).ToUnixTimeMilliseconds();

    static List<object> Hours(IReadOnlyList<Qso> log, DateTime t0, List<string> bands)
    {
        var res = new List<object>(); if (log.Count == 0) return res;
        int n = Math.Min(24 * 62, (int)Math.Floor((log.Max(q => q.TimeUtc) - t0).TotalHours) + 1);
        var c = new int[n, bands.Count];
        foreach (var q in log) { int h = (int)Math.Floor((q.TimeUtc - t0).TotalHours), b = bands.IndexOf(q.Band); if (h >= 0 && h < n && b >= 0) c[h, b]++; }
        for (int i = 0; i < n; i++) res.Add(new { t = Ms(t0.AddHours(i)), n = Enumerable.Range(0, bands.Count).Select(b => c[i, b]).ToArray() });
        return res;
    }

    static int[] Cumulative(IReadOnlyList<Qso> log, DateTime t0, IReadOnlyList<DateTime> span)
    {
        int n = Math.Min(24 * 62, (int)Math.Floor((span.Max() - t0).TotalHours) + 1); var a = new int[Math.Max(1, n)];
        foreach (var q in log) { int h = (int)Math.Floor((q.TimeUtc - t0).TotalHours); if (h >= 0 && h < a.Length) a[h]++; }
        for (int i = 1; i < a.Length; i++) a[i] += a[i - 1];
        return a;
    }

    static double[]? Home(StationResult r, string sq, CtyDat? cty)
    {
        if (sq.Length == 4) { var (lon, lat) = Locator.Center(sq); return new[] { Math.Round(lat, 1), Math.Round(lon, 1) }; }
        return cty?.Lookup(r.Log.Call) is { } m ? new[] { Math.Round(m.Lat, 1), Math.Round(m.Lon, 1) } : null;
    }

    static List<object[]> TopCountries(IReadOnlyList<Qso> log, CtyDat? cty)
    {
        var names = NamesOf(cty);
        return log.Where(q => q.Country.Length > 0).GroupBy(q => q.Country).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).Take(25).Select(g => new object[] { g.Key, names.GetValueOrDefault(g.Key, ""), g.Count() }).ToList();
    }

    static Dictionary<string, string> NamesOf(CtyDat? cty) => (cty?.Entities ?? new()).GroupBy(e => e.MainPrefix).ToDictionary(g => g.Key, g => g.First().Name);

    static object MapOf(IReadOnlyList<Qso> log, double[]? home, CtyDat? cty, List<CallArea> areas, ContestDefinition def, SiteOptions o, List<string> bands)
    {
        var dx = new Dictionary<string, Place>(); var ar = new Dictionary<string, Place>(); var io = new Dictionary<string, Place>(); var sq = new Dictionary<string, Place>();
        void Add(Dictionary<string, Place> d, string k, Qso q) { if (k.Length == 0) return; if (!d.TryGetValue(k, out var p)) d[k] = p = new(); p.Q++; p.Bands.Add(q.Band); }
        var byCountry = areas.GroupBy(a => a.Country).ToDictionary(g => g.Key, g => (IReadOnlyList<CallArea>)g.ToList());
        // campo del locatore e dell'isola nello scambio ricevuto
        var fields = def.Rcvd.Values.SelectMany(l => l).ToList();
        bool hasLoc = fields.Any(f => f.Kind is "locator" or "locator4"), hasIota = fields.Any(f => f.Kind == "iota");
        // replay: di ogni QSO il minuto, la banda e i posti sulla mappa; mai il nominativo
        var keys = new List<string>(); var keyAt = new Dictionary<string, int>(); var rep = new List<int[]>();
        int Key(string kind, string k) { k = kind + k; if (!keyAt.TryGetValue(k, out var i)) { keyAt[k] = i = keys.Count; keys.Add(k); } return i; }
        var ordered = log.OrderBy(q => q.TimeUtc).ToList(); var first = ordered.Count > 0 ? ordered[0].TimeUtc : DateTime.UtcNow;
        first = new DateTime(first.Year, first.Month, first.Day, first.Hour, 0, 0, DateTimeKind.Utc);
        foreach (var q in ordered)
        {
            var at = new List<int> { (int)(q.TimeUtc - first).TotalMinutes, bands.IndexOf(q.Band) };
            Add(dx, q.Country, q); if (q.Country.Length > 0) at.Add(Key("d", q.Country));
            if (byCountry.TryGetValue(q.Country, out var ca) && CallAreas.Of(q.Call, ca) is { } a) { Add(ar, a.Label, q); at.Add(Key("a", a.Label)); }
            if (hasLoc && q.RcvdExch.LastOrDefault(x => x.Length is 4 or 6 && Locator.IsValid(x)) is { } l) { var s4 = l[..4].ToUpperInvariant(); Add(sq, s4, q); at.Add(Key("s", s4)); }
            if (hasIota && q.RcvdExch.Select(Iota.Normalize).FirstOrDefault(x => x != null) is { } r) { Add(io, r, q); at.Add(Key("i", r)); }
            rep.Add(at.ToArray());
        }
        object B(Place? p) => p == null ? "" : bands.Where(p.Bands.Contains).ToArray();
        var seen = new HashSet<string>();
        var dxcc = (cty?.Entities ?? new()).Where(e => (!e.IsWaeOnly || dx.ContainsKey(e.MainPrefix)) && seen.Add(e.MainPrefix))
            .Select(e => new { k = e.MainPrefix, n = e.Name, lat = Math.Round(e.Lat, 2), lon = Math.Round(e.Lon, 2), q = dx.GetValueOrDefault(e.MainPrefix)?.Q ?? 0, b = B(dx.GetValueOrDefault(e.MainPrefix)) }).ToList();
        // le aree si mostrano solo dei paesi collegati: le altre sarebbero solo confusione
        var area = areas.Where(a => dx.ContainsKey(a.Country)).Select(a => new { k = a.Label, n = Lang.Code == "it" ? a.Name : "", lat = a.Lat, lon = a.Lon, q = ar.GetValueOrDefault(a.Label)?.Q ?? 0, b = B(ar.GetValueOrDefault(a.Label)) }).ToList();
        var iota = new List<object>();
        if (o.Iota != null)
            foreach (var (k, p) in io)
                if (o.Iota.Get(k) is { } g && IotaCenter(g) is { } c) iota.Add(new { k, n = g.Name, lat = Math.Round(c.Lat, 2), lon = Math.Round(c.Lon, 2), q = p.Q, b = B(p) });
        var squares = sq.Select(kv => { var (lon, lat) = Locator.Center(kv.Key); return new { k = kv.Key, lat = Math.Floor(lat), lon = 2 * Math.Floor(lon / 2), q = kv.Value.Q, b = B(kv.Value) }; }).ToList();
        // oltre i 30.000 QSO la pagina diventerebbe pesante: niente replay
        return new { home, dxcc, area, iota, sq = squares, rep = rep.Count is > 1 and <= 30000 ? new { t0 = Ms(first), k = keys, q = rep } : null };
    }

    /// <summary>
    /// Centro del riquadro di un gruppo IOTA. Nell'elenco ufficiale minimo e massimo sono a volte scambiati (ordinati in valore
    /// assoluto) e qualche gruppo sta a cavallo dei 180°: regole prese da YA-PROP.
    /// </summary>
    public static (double Lat, double Lon)? IotaCenter(IotaGroup g)
    {
        double a = Math.Min(g.LonMin, g.LonMax), z = Math.Max(g.LonMin, g.LonMax), la = Math.Min(g.LatMin, g.LatMax), lz = Math.Max(g.LatMin, g.LatMax);
        if (double.IsNaN(a + z + la + lz) || a == 0 && z == 0 && la == 0 && lz == 0) return null;
        bool cross = z - a > 180 && z - a < 359.9;
        double lon = cross ? (z + a + 360) / 2 : (a + z) / 2; if (lon > 180) lon -= 360;
        return ((la + lz) / 2, lon);
    }

    // ------------------------------------------------------------------ pagina
    static string N(double v) => v.ToString("#,0.##", Lang.Culture);
    static string Pct(int a, int b) => b == 0 ? "—" : (100.0 * a / b).ToString("0", Lang.Culture) + " %";
    static string Dates(IReadOnlyCollection<DateTime> t) => t.Count == 0 ? "" : t.Min().Date == t.Max().Date ? t.Min().ToString("d MMMM yyyy", Lang.Culture) : t.Min().ToString("d MMM", Lang.Culture) + " – " + t.Max().ToString("d MMM yyyy", Lang.Culture);

    static void Tiles(StringBuilder sb, params (string L, string V)[] t)
    {
        sb.Append("<div class=\"tiles\">");
        foreach (var (l, v) in t) if (l.Length > 0 && v.Length > 0) sb.Append("<div><span>").Append(H(l)).Append("</span><b>").Append(H(v)).Append("</b></div>");
        sb.Append("</div>");
    }

    static void Section(StringBuilder sb, string id, string title, string sub)
    {
        sb.Append("<section><h2>").Append(H(title)).Append("</h2>");
        if (sub.Length > 0) sb.Append("<p class=\"sub\">").Append(H(sub)).Append("</p>");
        sb.Append("<div id=\"").Append(id).Append("\"></div></section>");
    }

    static Dictionary<string, string> Texts() => new()
    {
        ["table"] = T("Mostra come tabella"), ["total"] = T("Totale"), ["map"] = T("Mappa dei collegamenti"), ["worked"] = T("Collegato su"), ["missing"] = T("Manca su"), ["countries"] = T("Paesi DXCC"),
        ["squares"] = T("Quadrati"), ["paths"] = T("Percorsi"), ["allBands"] = T("tutte"), ["band"] = T("Banda"), ["mercator"] = T("Mercatore"), ["azimuthal"] = T("Azimutale dalla stazione"),
        ["projection"] = T("Proiezione"), ["reset"] = T("Vista iniziale"), ["kind"] = T("Tipo"), ["code"] = T("Sigla"), ["name"] = T("Nome"), ["bands"] = T("Bande"), ["continent"] = T("Continente"),
        ["mults"] = T("Moltiplicatore"), ["multsShort"] = T("Molt."), ["station"] = T("Stazione"), ["country"] = T("Paese"), ["category"] = T("Categoria"), ["points"] = T("Punti"), ["score"] = T("Punteggio"),
        ["claimed"] = T("Dichiarato"), ["errors"] = T("Annullati"), ["allCats"] = T("tutte"), ["square"] = T("Quadrato"), ["mode"] = T("Modo"),
        ["replay"] = T("Rivedi il contest"), ["pause"] = T("Pausa"), ["speed"] = T("Velocità"), ["time"] = T("Ora UTC"), ["sent"] = T("Trasmesso"), ["written"] = T("Scritto"), ["times"] = T("Volte"),
        ["onlyHere"] = T("Solo suoi"), ["breaks"] = T("Pause ≥ 30 min"), ["missingFor"] = T("Manca a"), ["workedBy"] = T("Collegato da"),
    };

    static string Page(string title, string sub, string body, object data, SiteOptions o, string? back) =>
        $"<!DOCTYPE html>\n<html lang=\"{Lang.Code}\"{(Lang.Code is "ar" or "he" or "ur" ? " dir=\"rtl\"" : "")}>\n<head>\n<meta charset=\"utf-8\">\n<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">\n" +
        $"<title>{H(back == null ? title : title + " · " + back)}</title>\n<meta name=\"generator\" content=\"YA-CONTEST {H(o.Version)}\">\n<link rel=\"stylesheet\" href=\"ya-stat.css\">\n</head>\n<body>\n" +
        $"<header><div class=\"in\"><div><h1>{H(title)}</h1><p>{(back == null ? "" : $"<a href=\"index.html\">{H(back)}</a> · ")}{H(sub)}</p></div><button type=\"button\" id=\"theme\">{H(T("Chiaro / scuro"))}</button></div></header>\n" +
        $"<main>\n{body}\n</main>\n<footer>{H(T("Pagina creata con"))} <a href=\"https://github.com/ic8tem/YA-CONTEST\">YA-CONTEST {H(o.Version)}</a>. " +
        $"{H(T("Coste e confini: Natural Earth. Paesi: cty.dat di AD1C. Call area: EI8IC e YA-PROP. L'area è ricavata dal nominativo."))}</footer>\n" +
        $"<script>window.YA={JsonSerializer.Serialize(data, J)}</script>\n<script src=\"ya-mappa.js\"></script>\n<script src=\"ya-stat.js\"></script>\n</body>\n</html>\n";

    static void WriteAssets(string outDir, SiteOptions o)
    {
        foreach (var f in new[] { "ya-stat.css", "ya-stat.js" }) File.Copy(Path.Combine(o.DataDir, "stats", f), Path.Combine(outDir, f), true);
        string M(string f) => File.ReadAllText(Path.Combine(o.DataDir, "maps", f)).Replace("\r", "");
        File.WriteAllText(Path.Combine(outDir, "ya-mappa.js"), $"// Natural Earth 1:50m, pubblico dominio / public domain\nwindow.YAMAP={{land:`{M("land50.txt")}`,borders:`{M("borders50.txt")}`}};\n");
    }
}
