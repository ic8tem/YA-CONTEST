// YA-CONTEST — GPL-3.0-or-later
// Verifica dopo il contest: lettura di una cartella di log (Cabrillo, EDI, log di YA-CONTEST) in una forma sola.
using System.Globalization;
using System.Text.Json;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.LogCheck;

/// <summary>Il log di una stazione.</summary>
public sealed class StationLog
{
    public string File { get; init; } = "";
    public string Call { get; init; } = "";
    public string ContestName { get; init; } = "";
    public StationInfo Me { get; set; } = new();
    /// <summary>Categoria come la dichiara il log («SINGLE-OP · ALL · LOW · CW»); "" se manca.</summary>
    public string Category { get; init; } = "";
    /// <summary>Check log: serve a controllare gli altri ma non va in classifica.</summary>
    public bool CheckLog { get; init; }
    public long? Claimed { get; init; }
    public List<Qso> Qsos { get; init; } = new();
    public List<Qtc> Qtcs { get; init; } = new();
    public List<string> Errors { get; } = new();

    /// <summary>Il motore che dà a questo log gli stessi punti della finestra principale: ore che contano e 0 dopo la fine della gara.</summary>
    public ScoringEngine Engine(ContestDefinition def, CtyDat? cty, bool? lateZero = null) => new(def, Me, cty)
    {
        BestClockHours = RulesChecker.BestClockHours(def, Category), Hours = CountedHours.For(def, Category), End = lateZero ?? ContestEnd.LateCountsZero ? ContestEnd.For(def, Category) : null,
    };
}

public static class LogFolder
{
    static readonly string[] Extensions = { ".log", ".cbr", ".cab", ".txt", ".edi", ".yalog" };

    /// <summary>Contest di un nome Cabrillo (CONTEST:), se si riconosce; con più definizioni uguali vale quella col modo dei QSO.</summary>
    public static ContestDefinition? Detect(StationLog log, IEnumerable<ContestDefinition> defs)
    {
        static string N(string s) => new(s.ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
        var name = N(log.ContestName); if (name.Length == 0) return null;
        var c = defs.Where(d => !d.IsStationLog && (N(d.Id) == name || N(d.Cabrillo) == name || N(d.Name) == name)).ToList();
        if (c.Count < 2) return c.FirstOrDefault();
        var modes = log.Qsos.Select(q => RateStats.ModeKey(q.Mode)).Distinct().ToList();
        return c.OrderByDescending(d => modes.Count(m => d.Modes.Contains(m))).ThenBy(d => d.Modes.Count).First();
    }

    /// <summary>Legge i log di una cartella. Di ogni stazione resta un log: i file EDI di più bande si uniscono, fra due log interi vale il più recente.</summary>
    public static List<StationLog> Read(string dir, List<string> problems)
    {
        var all = new List<(StationLog L, DateTime When, bool Edi)>();
        foreach (var f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories).OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
        {
            if (!Extensions.Contains(Path.GetExtension(f).ToLowerInvariant())) continue;
            StationLog? l;
            try { l = ReadFile(f); }
            catch (Exception ex) { problems.Add($"{Path.GetFileName(f)}: {ex.Message}"); continue; }
            if (l == null) continue;   // un testo qualunque nella cartella
            if (l.Call.Length == 0) { problems.Add($"{Path.GetFileName(f)}: manca il nominativo della stazione"); continue; }
            all.Add((l, System.IO.File.GetLastWriteTimeUtc(f), Path.GetExtension(f).Equals(".edi", StringComparison.OrdinalIgnoreCase)));
        }
        var res = new List<StationLog>();
        foreach (var g in all.GroupBy(x => x.L.Call, StringComparer.OrdinalIgnoreCase))
        {
            var whole = g.Where(x => !x.Edi).OrderByDescending(x => x.When).ToList();
            if (whole.Count > 0)
            {
                res.Add(whole[0].L);
                foreach (var x in g.Where(x => x.L != whole[0].L)) problems.Add($"{Path.GetFileName(x.L.File)}: {x.L.Call} ha un altro log, vale {Path.GetFileName(whole[0].L.File)}");
                continue;
            }
            // EDI: un file per banda; della stessa banda vale il più recente
            var perBand = g.GroupBy(x => x.L.Qsos.FirstOrDefault()?.Band ?? "").Select(b => b.OrderByDescending(x => x.When).First().L).ToList();
            var first = perBand[0];
            res.Add(new StationLog
            {
                File = first.File, Call = first.Call, ContestName = first.ContestName, Me = first.Me, Category = first.Category, CheckLog = first.CheckLog,
                Claimed = perBand.Count == 1 ? first.Claimed : perBand.Sum(x => x.Claimed ?? 0), Qsos = perBand.SelectMany(x => x.Qsos).OrderBy(q => q.TimeUtc).ToList(),
            });
        }
        return res.OrderBy(l => l.Call, StringComparer.Ordinal).ToList();
    }

    public static StationLog? ReadFile(string path)
    {
        if (Path.GetExtension(path).Equals(".yalog", StringComparison.OrdinalIgnoreCase)) return FromYalog(path);
        var text = System.IO.File.ReadAllText(path, System.Text.Encoding.Latin1);
        if (text.TrimStart('\uFEFF', 'ï', '»', '¿', ' ', '\r', '\n').StartsWith("[REG1TEST", StringComparison.OrdinalIgnoreCase)) return FromEdi(text, path);
        return System.Text.RegularExpressions.Regex.IsMatch(text, @"^\s*(START-OF-LOG|QSO|CALLSIGN)\s*:", System.Text.RegularExpressions.RegexOptions.Multiline) ? FromCabrillo(text, path) : null;
    }

    public static StationLog FromCabrillo(string text, string file = "")
    {
        var c = CabrilloReader.Parse(text);
        string H(string k) => c.Header(k).Trim().ToUpperInvariant();
        var call = H("CALLSIGN"); if (call.Length == 0) call = c.Qsos.Select(q => q.Station).FirstOrDefault(s => s.Length > 0) ?? "";
        // CATEGORY: del Cabrillo 2, oppure le voci separate del 3
        var parts = H("CATEGORY").Length > 0 ? new[] { H("CATEGORY") }
            : new[] { H("CATEGORY-OPERATOR"), H("CATEGORY-TRANSMITTER") is "TWO" or "UNLIMITED" or "LIMITED" ? H("CATEGORY-TRANSMITTER") : "", H("CATEGORY-BAND"), H("CATEGORY-POWER"), H("CATEGORY-MODE"), H("CATEGORY-ASSISTED"), H("CATEGORY-OVERLAY"), H("CATEGORY-TIME") };
        var cat = string.Join(" · ", parts.Where(p => p.Length > 0));
        var me = new StationInfo
        {
            Call = call, Locator = H("GRID-LOCATOR") is { } g && Locator.IsValid(g) ? g : "", Section = H("LOCATION") is "DX" ? "" : H("LOCATION"),
            PowerW = cat.Contains("QRP") ? 5 : cat.Contains("LOW") ? 100 : 1000,
        };
        var log = new StationLog
        {
            File = file, Call = call, ContestName = H("CONTEST"), Category = cat, CheckLog = cat.Contains("CHECKLOG") || cat.Contains("CHECK LOG"), Me = me,
            Claimed = long.TryParse(new string(H("CLAIMED-SCORE").Where(char.IsDigit).ToArray()), out var cs) ? cs : null, Qsos = c.Qsos, Qtcs = c.Qtcs,
        };
        log.Errors.AddRange(c.Errors);
        return log;
    }

    public static StationLog FromEdi(string text, string file = "")
    {
        var f = EdiFile.Parse(text);
        var band = Band.All.FirstOrDefault(b => EdiWriter.PBandName(b.Name).Replace(" ", "").Equals(f.H("PBand").Replace(" ", ""), StringComparison.OrdinalIgnoreCase))?.Name ?? "";
        var call = f.H("PCall").ToUpperInvariant(); var loc = f.H("PWWLo").ToUpperInvariant();
        var log = new StationLog
        {
            File = file, Call = call, ContestName = f.H("TName"), Category = f.H("PSect"), CheckLog = f.H("PSect").Contains("CHECK", StringComparison.OrdinalIgnoreCase),
            Claimed = long.TryParse(f.H("CToSc"), out var cs) ? cs : null, Me = new StationInfo { Call = call, Locator = loc },
        };
        if (band.Length == 0) log.Errors.Add($"Banda «{f.H("PBand")}» non riconosciuta");
        foreach (var r in f.Records)
        {
            if (r.When is not DateTime t) { log.Errors.Add($"QSO {r.Index + 1}: data/ora non valida"); continue; }
            // misto: 3 = trasmesso in fonia e ricevuto in CW, 4 = il contrario; vale il modo trasmesso
            var mode = r.ModeCode switch { "2" or "4" => Mode.CW, "5" => Mode.AM, "6" => Mode.FM, "7" => Mode.RTTY, _ => Mode.SSB };
            // riga ERROR: il QSO non conta, ma ora e numero inviato restano (la sequenza dei progressivi è intera)
            if (r.IsError) { log.Qsos.Add(new Qso { Id = r.Index, TimeUtc = t, Band = band, Mode = mode, Call = "ERROR", XQso = true, SentNr = int.TryParse(r.SentNr, out var en) ? en : 0 }); continue; }
            log.Qsos.Add(new Qso
            {
                Id = r.Index, TimeUtc = t, Band = band, Mode = mode, Call = r.Call, SentRst = r.SentRst, RcvdRst = r.RcvdRst, SentNr = int.TryParse(r.SentNr, out var n) ? n : 0,
                SentExch = $"{r.SentRst} {r.SentNr} {loc}".Trim(), RcvdExch = new[] { r.RcvdRst, r.RcvdNr, r.Exch, r.Wwl }.Where((x, i) => i != 2 || x.Length > 0).ToArray(),
            });
        }
        return log;
    }

    public static StationLog? FromYalog(string path)
    {
        var qsos = new List<Qso>(); var qtcs = new List<Qtc>(); JsonElement? head = null; string contest = "";
        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))   // può essere aperto nel programma
        using (var sr = new StreamReader(fs))
            while (sr.ReadLine() is { } line)
            {
                if (line.Length == 0) continue;
                JsonDocument d;
                try { d = JsonDocument.Parse(line); } catch (JsonException) { continue; }
                using (d)
                {
                    var r = d.RootElement; var op = r.TryGetProperty("Op", out var o) ? o.GetString() : "";
                    long Id() => r.TryGetProperty("Id", out var i) ? i.GetInt64() : 0;
                    switch (op)
                    {
                        case "add": if (r.GetProperty("Q").Deserialize<Qso>() is { } q) qsos.Add(q); break;
                        case "upd": if (r.GetProperty("Q").Deserialize<Qso>() is { } u) { int k = qsos.FindIndex(x => x.Id == u.Id); if (k >= 0) qsos[k] = u; } break;
                        case "del": { long id = Id(); qsos.RemoveAll(x => x.Id == id); break; }
                        case "qtc": if (r.GetProperty("T").Deserialize<Qtc>() is { } t) qtcs.Add(t); break;
                        case "qtcdel": { long id = Id(); qtcs.RemoveAll(x => x.Id == id); break; }
                        case "head": if (r.TryGetProperty("H", out var h) && h.ValueKind == JsonValueKind.Object) { head = h.Clone(); contest = r.TryGetProperty("C", out var c) ? c.GetString() ?? "" : ""; } break;
                    }
                }
            }
        if (head is not { } H) return new StationLog { File = path, Qsos = qsos, Qtcs = qtcs, Call = qsos.Select(q => q.Station).FirstOrDefault(s => s.Length > 0) ?? "" };
        string S(string k) => H.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
        double D(string k) => H.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : 0;
        var me = new StationInfo
        {
            Call = S("Call"), Locator = S("Locator"), CqZone = (int)D("CqZone"), ItuZone = (int)D("ItuZone"), Section = S("Section"), Province = S("Province"), AriAsc = S("AriAsc"),
            IotaRef = S("IotaRef"), MemberNr = S("MemberNr"), PowerW = D("PowerW") is > 0 and var p ? p : 100,
        };
        return new StationLog { File = path, Call = me.Call, ContestName = contest, Me = me, Qsos = qsos, Qtcs = qtcs, Category = S("EdiSection") is { Length: > 0 } es ? es : S("Category").Replace(" ", " · ") };
    }

    /// <summary>
    /// Completa i dati della stazione con quello che ha trasmesso (zona, provincia, locatore, isola…): servono al punteggio.
    /// Vale il valore mandato più spesso.
    /// </summary>
    public static void FillFromSent(StationLog log, ContestDefinition def, CtyDat? cty)
    {
        var probe = new ScoringEngine(def, log.Me, cty);   // ricava paese e continente
        var kinds = probe.MyTypes.Select(t => def.Sent.TryGetValue(t, out var l) ? l : null).FirstOrDefault(l => l != null) ?? def.SentFor("*");
        var rows = log.Qsos.Select(q => q.SentExch.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Where(t => t.Length == kinds.Count).ToList();
        for (int i = 0; i < kinds.Count; i++)
        {
            var v = rows.GroupBy(t => t[i]).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key ?? "";
            if (v.Length == 0) continue;
            switch (kinds[i])
            {
                case "cqzone": if (int.TryParse(ScoringEngine.CutNumbers(v), out var z) && z is > 0 and <= 40) log.Me.CqZone = z; break;
                case "ituzone": if (int.TryParse(ScoringEngine.CutNumbers(v), out var iz) && iz is > 0 and <= 90) log.Me.ItuZone = iz; break;
                case "locator" or "locator4": if (log.Me.Locator.Length < v.Length && Locator.IsValid(v)) log.Me.Locator = v; break;
                case "province": if (log.Me.Province.Length == 0) log.Me.Province = v; break;
                case "asc": if (log.Me.AriAsc.Length == 0) log.Me.AriAsc = v; break;
                case "iota": if (log.Me.IotaRef.Length == 0 && Data.Iota.Normalize(v) is { } r) log.Me.IotaRef = r; break;
                case "section" or "state": if (log.Me.Section.Length == 0) log.Me.Section = v; break;
            }
        }
        // IOTA: chi è su un'isola manda il riferimento dopo il numero, chi non lo è manda solo il numero
        if (log.Me.IotaRef.Length == 0 && def.Rcvd.Values.Any(l => l.Any(f => f.Kind == "iota")))
            log.Me.IotaRef = log.Qsos.SelectMany(q => q.SentExch.Split(' ')).Select(Data.Iota.Normalize).Where(x => x != null).GroupBy(x => x).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key ?? "";
    }
}
