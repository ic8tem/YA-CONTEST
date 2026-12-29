// YA-CONTEST — GPL-3.0-or-later
using System.Text.RegularExpressions;
using YaContest.Core.Contest;

namespace YaContest.Core.Data;

/// <summary>
/// Importa un file .udc (User Defined Contest di N1MM Logger+) in una <see cref="ContestDefinition"/> (bozza da verificare).
/// Gestisce: nomi, modo, DupeType, moltiplicatori (Multiplier1..3Name, MultSqlString, IsMultPer/IsMultNPer),
/// PointsPerContact nelle forme semplici (numero; MyCountry/SameContinent/OtherContinent; paesi; continenti; bande; modi).
/// Tutto quello che non è convertibile finisce in Notes.
/// </summary>
public static class UdcImport
{
    // parametri che non influiscono sul punteggio o che ignoriamo volutamente
    static readonly HashSet<string> Cosmetic = new(StringComparer.OrdinalIgnoreCase)
    {
        "Name", "DisplayName", "CabrilloName", "Mode", "DupeType", "Multiplier1Name", "Multiplier2Name", "Multiplier3Name",
        "MultSqlString", "MultSqlString2", "MultSqlString3", "IsMultPer", "IsMult1Per", "IsMult2Per", "IsMult3Per", "PointsPerContact",
        "Period", "ShowMyCountryStations", "ShowWarcBands", "ZoneType", "MultWindowType", "NumMults", "EntryWindowInfo", "FrameText",
        "LogInfo", "GenericPrintString", "GenericPrintStringHeader", "CabrilloFormat", "CabrilloVersion", "CabrilloString",
        "WebAddress", "ScoreSummaryMultNames", "QsoErrorString", "DefaultContestExchange", "UsesWAECountries", "StartOfContest",
        "EndOfContest", "MinimumOffTime", "CQZoneMultContest", "MultiplierBands", "IsWorkable", "SpecialInstructions",
        "SetSentTimeForContact", "MultipleSessions",
    };

    public static ContestDefinition Load(string path) => Parse(File.ReadAllText(path));

    /// <summary>Legge le sezioni INI. Per chiavi ripetute vale il primo valore non vuoto.</summary>
    public static Dictionary<string, Dictionary<string, string>> ParseIni(string text)
    {
        var res = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        var cur = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        res[""] = cur;
        string? lastKey = null;
        foreach (var raw in text.Split('\n'))
        {
            var l = raw.Trim().TrimStart('\uFEFF');
            if (l.Length == 0 || l.StartsWith(";")) continue;
            if (l.StartsWith("[") && l.EndsWith("]"))
            {
                var name = l.Substring(1, l.Length - 2).Trim();
                if (!res.TryGetValue(name, out cur!)) res[name] = cur = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                lastKey = null; continue;
            }
            int eq = l.IndexOf('=');
            if (eq <= 0)
            {
                // riga di continuazione (es. LogInfo spezzato su due righe)
                if (lastKey != null) cur[lastKey] = (cur[lastKey] + " " + l).Trim();
                continue;
            }
            var key = l.Substring(0, eq).Trim();
            var val = l.Substring(eq + 1).Trim();
            if (!cur.TryGetValue(key, out var old) || old.Length == 0) cur[key] = val;
            lastKey = key;
        }
        return res;
    }

    public static ContestDefinition Parse(string text)
    {
        var ini = ParseIni(text);
        var c = ini.TryGetValue("Contest", out var cs) ? cs : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        string G(string k) => c.TryGetValue(k, out var v) ? v.Trim() : "";
        var notes = new List<string>();
        var def = new ContestDefinition
        {
            Id = G("Name").ToUpperInvariant().Replace(" ", ""),
            Name = G("DisplayName").Length > 0 ? G("DisplayName") : G("Name"),
            Cabrillo = G("CabrilloName").Length > 0 ? G("CabrilloName") : G("Name"),
            RulesUrl = G("WebAddress"),
            Sent = new(), Rcvd = new(), Points = new(), Mults = new(),
        };
        if (ini.TryGetValue("File", out var file))
        {
            def.RulesVersion = "UDC " + (file.GetValueOrDefault("Revision") ?? "").Trim() + " " + (file.GetValueOrDefault("LastUpdate") ?? "").Trim();
            var desc = (file.GetValueOrDefault("Description") ?? "").Trim();
            if (desc.Length > 0) notes.Add("Descrizione UDC: " + desc);
        }
        if (ini.TryGetValue("Author", out var au))
            notes.Add($"Autore UDC: {au.GetValueOrDefault("AuthorName")} {au.GetValueOrDefault("Callsign")}".Trim());

        // Modo
        def.Modes = G("Mode").ToUpperInvariant() switch
        {
            "SSB" => new() { "SSB" },
            "RTTY" => new() { "RTTY" },
            "BOTH" => new() { "CW", "SSB", "RTTY" },
            "" or "CW" => new() { "CW" },
            var m => new() { m },
        };
        bool vhf = def.Id.Contains("VHF") || def.Name.ToUpperInvariant().Contains("VHF");
        def.Bands = vhf ? new() { "6", "4", "2", "70cm", "23cm" } : new() { "160", "80", "40", "20", "15", "10" };
        notes.Add("Bande non definite negli UDC: impostate " + (vhf ? "VHF/UHF" : "HF 160–10 m") + ", da verificare.");
        if (vhf) def.LogFormat = "edi";

        // Doppi
        switch (G("DupeType"))
        {
            case "1": def.Dupe = "contest"; break;
            case "3": def.Dupe = "bandmode"; break;
            case "4": def.Dupe = "band"; notes.Add("DupeType=4 (nessun controllo doppi) non supportato: usato 'band'."); break;
            default: def.Dupe = "band"; break;
        }

        // Campi ricevuti, dall'EntryWindowInfo e dalle etichette di FrameText
        var labels = G("FrameText").Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        var rcvd = new List<ExchangeField>();
        var boxes = Regex.Matches(G("EntryWindowInfo"), @"(\w+)Text", RegexOptions.IgnoreCase).Cast<Match>().Select(m => m.Groups[1].Value).ToList();
        int li = 0;
        foreach (var b in boxes)
        {
            string label = li < labels.Length ? labels[li] : b; li++;
            var f = BoxToField(b.ToUpperInvariant(), label, G("MultWindowType"));
            if (f != null && !rcvd.Any(x => x.Id == f.Id)) rcvd.Add(f);
        }
        if (rcvd.Count == 0) rcvd.AddRange(new[] { new ExchangeField { Id = "rst", Kind = "rst", Label = "RST" }, new ExchangeField { Id = "nr", Kind = "serial", Label = "Nr" } });
        if (!rcvd.Any(f => f.Kind == "rst")) rcvd.Insert(0, new ExchangeField { Id = "rst", Kind = "rst", Label = "RST" });
        def.Rcvd["*"] = rcvd;

        // Scambio inviato, dal CabrilloString
        var cab = G("CabrilloString").ToUpperInvariant();
        var sent = new List<string> { "rst" };
        foreach (Match m in Regex.Matches(cab, @"\b(SENTNR|SENTEXCH(?:PART2)?)\b"))
        {
            if (m.Value == "SENTNR") { if (!sent.Contains("serial")) sent.Add("serial"); continue; }
            var kind = rcvd.FirstOrDefault(f => f.Kind is "province" or "section")?.Kind ?? "text:";
            if (!sent.Contains(kind)) sent.Add(kind);
            notes.Add("Scambio inviato (SentExch) da completare nella configurazione della stazione.");
        }
        def.Sent["*"] = sent;

        // Moltiplicatori
        int perAll = ParseInt(G("IsMultPer"));
        bool wae = G("UsesWAECountries").Equals("True", StringComparison.OrdinalIgnoreCase);
        for (int i = 1; i <= 3; i++)
        {
            string sql = G(i == 1 ? "MultSqlString" : $"MultSqlString{i}");
            string name = G($"Multiplier{i}Name");
            if (IsNa(sql) && IsNa(name)) continue;
            int per = ParseInt(G($"IsMult{i}Per"));
            if (per == 0) per = perAll;
            var rule = MultFromUdc(IsNa(sql) ? name : sql, name, def, rcvd, wae, notes);
            if (rule == null) continue;
            rule.Id = $"m{i}";
            rule.Per = per switch { 2 => "mode", 3 => "bandmode", 4 => "contest", _ => "band" };
            if (per == 0) notes.Add($"IsMultPer non indicato per il moltiplicatore {i}: usato 'per banda'.");
            def.Mults.Add(rule);
        }

        // Punti
        ParsePoints(G("PointsPerContact"), def, notes);
        def.Score = def.Mults.Count > 0 ? "pointsTimesMults" : "sumPoints";

        // Parametri non convertiti
        foreach (var kv in c)
        {
            if (Cosmetic.Contains(kv.Key) || kv.Value.Trim().Length == 0) continue;
            notes.Add($"Parametro UDC non convertito: {kv.Key} = {kv.Value.Trim()}");
        }
        if (G("IsWorkable").Length > 0 && !G("IsWorkable").Equals("Any", StringComparison.OrdinalIgnoreCase))
            notes.Add($"IsWorkable = {G("IsWorkable")} (chi può essere collegato): verificare i tipi di stazione.");
        if (G("CabrilloString").Length > 0) notes.Add("CabrilloString UDC: " + G("CabrilloString"));
        def.Notes = string.Join("\n", notes.Distinct());
        return def;
    }

    static bool IsNa(string s) => s.Length == 0 || s.Equals("N/A", StringComparison.OrdinalIgnoreCase);
    static int ParseInt(string s) => int.TryParse(s.Trim(), out var i) ? i : 0;

    static ExchangeField? BoxToField(string box, string label, string multWindow) => box switch
    {
        "SNT" or "SENTRST" => null,                     // rapporto inviato
        "RCV" => new ExchangeField { Id = "rst", Kind = "rst", Label = "RST" },
        "SNTNR" or "RCVNR" or "NR" => new ExchangeField { Id = "nr", Kind = "serial", Label = label },
        "EXCHANGE1" or "EXCH1" => ListFor(multWindow, label) is string l
            ? new ExchangeField { Id = "exch1", Kind = l == "it_prov" ? "province" : "section", Label = label, List = l }
            : new ExchangeField { Id = "exch1", Kind = "text", Label = label },
        "SECT" or "SECTION" => new ExchangeField { Id = "sect", Kind = "section", Label = label, List = ListFor(multWindow, label) },
        "ZN" or "ZONE" => new ExchangeField { Id = "zone", Kind = "cqzone", Label = label },
        "GRIDSQUARE" or "GRID" => new ExchangeField { Id = "loc", Kind = "locator", Label = label },
        "MISC" or "MISCTEXT" => new ExchangeField { Id = "misc", Kind = "text", Label = label },
        "NAME" => new ExchangeField { Id = "name", Kind = "text", Label = label },
        "POWER" or "PWR" => new ExchangeField { Id = "power", Kind = "power", Label = label },
        "PREC" => new ExchangeField { Id = "prec", Kind = "text", Label = label },
        "CK" => new ExchangeField { Id = "ck", Kind = "year", Label = label },
        "QTH" => new ExchangeField { Id = "qth", Kind = "qth", Label = label },
        _ => new ExchangeField { Id = box.ToLowerInvariant(), Kind = "text", Label = label },
    };

    /// <summary>Elenco YA-CONTEST corrispondente al MultWindowType/.sec di N1MM (se noto).</summary>
    static string? ListFor(string multWindow, string label)
    {
        var m = multWindow.ToUpperInvariant();
        if (m == "ARI" || label.Equals("prov", StringComparison.OrdinalIgnoreCase)) return "it_prov";
        if (m == "STATE") return "us_states";
        if (m == "PROVINCE" || m == "13P") return "ve_provinces";
        if (m == "SECTION" || Regex.IsMatch(m, @"^\d+S")) return "arrl_sections";
        return null;
    }

    static MultRule? MultFromUdc(string sql, string name, ContestDefinition def, List<ExchangeField> rcvd, bool wae, List<string> notes)
    {
        var s = sql.Trim().ToUpperInvariant();
        string FieldId(params string[] kinds) => rcvd.FirstOrDefault(f => kinds.Contains(f.Kind) || kinds.Contains(f.Id))?.Id ?? "";
        var m = Regex.Match(s, @"^(EU|AS|NA|SA|AF|OC)_COUNTRY$");
        if (m.Success)
        {
            var t = "CONT_" + m.Groups[1].Value;
            def.StationTypes[t] = new StationType { Continents = new() { m.Groups[1].Value } };
            return new MultRule { Label = $"Paesi {m.Groups[1].Value}", Source = wae ? "waeDxcc" : "dxcc", When = new Condition { His = t } };
        }
        switch (s)
        {
            case "COUNTRYPREFIX": return new MultRule { Label = "DXCC", Source = wae ? "waeDxcc" : "dxcc" };
            case "WPXPREFIX": return new MultRule { Label = "WPX", Source = "wpx" };
            case "SECT":
            case "SECTION":
            {
                var id = FieldId("section", "province", "exch1");
                if (id.Length == 0) { rcvd.Add(new ExchangeField { Id = "sect", Kind = "section", Label = "Sez." }); id = "sect"; }
                return new MultRule { Label = name.Length > 0 ? name : "Sezione", Source = "rcvd:" + id };
            }
            case "ZN":
            case "CQZONE": return new MultRule { Label = "Zona CQ", Source = "cqzone" };
            case "IARUZONE": return new MultRule { Label = "Zona ITU", Source = "ituzone" };
            case "CONTINENT": return new MultRule { Label = "Continente", Source = "continent" };
            case "GRID":
            case "GRIDSQUARE": return new MultRule { Label = "Quadrato", Source = "locator4" };
            case "EXCHANGE":
            {
                var id = FieldId("exch1");
                if (id.Length == 0) { rcvd.Add(new ExchangeField { Id = "exch1", Kind = "text", Label = "Exch" }); id = "exch1"; }
                return new MultRule { Label = "Scambio", Source = "rcvd:" + id };
            }
            case "MISC":
            case "MISCTEXT":
            {
                var id = FieldId("misc");
                if (id.Length == 0) { rcvd.Add(new ExchangeField { Id = "misc", Kind = "text", Label = "Misc" }); id = "misc"; }
                return new MultRule { Label = "Misc", Source = "rcvd:" + id };
            }
            default:
                notes.Add($"Moltiplicatore UDC non supportato: {sql} ({name}).");
                return null;
        }
    }

    static readonly Dictionary<string, string> UdcBands = new(StringComparer.OrdinalIgnoreCase)
    {
        ["160M"] = "160", ["80M"] = "80", ["60M"] = "60", ["40M"] = "40", ["30M"] = "30", ["20M"] = "20", ["17M"] = "17", ["15M"] = "15",
        ["12M"] = "12", ["10M"] = "10", ["6M"] = "6", ["4M"] = "4", ["2M"] = "2", ["70CM"] = "70cm", ["23CM"] = "23cm", ["13CM"] = "13cm",
        ["9CM"] = "9cm", ["6CM"] = "6cm", ["3CM"] = "3cm", ["1CM"] = "1.2cm",
    };

    static readonly Dictionary<string, string[]> UdcModes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["SSB"] = new[] { "PH" }, ["CW"] = new[] { "CW" }, ["DIGI"] = new[] { "DIG" }, ["RTTY"] = new[] { "RTTY" }, ["PSK"] = new[] { "PSK" },
        ["FT8"] = new[] { "FT8" }, ["FT4"] = new[] { "FT4" }, ["FM"] = new[] { "FM" }, ["AM"] = new[] { "AM" },
    };

    static void ParsePoints(string ppc, ContestDefinition def, List<string> notes)
    {
        ppc = ppc.Trim();
        if (ppc.Length == 0) { def.Points.Add(new PointRule { Points = 1 }); return; }
        if (int.TryParse(ppc, out var n)) { def.Points.Add(new PointRule { Points = n }); return; }
        if (ppc.Contains(';') && Regex.IsMatch(ppc, @"\d+/\d+/\d+"))
        {
            notes.Add($"PointsPerContact a tabella di distanza non convertito ({ppc}): impostato il calcolo a km IARU, da verificare.");
            def.Distance = new DistanceRule { Method = "iaru" };
            return;
        }
        var tok = ppc.Split(',').Select(t => t.Trim()).ToList();
        var bands = new List<PointRule>(); var modes = new List<PointRule>(); var conts = new List<PointRule>(); var ctry = new List<PointRule>();
        int? fallback = null;
        for (int i = 0; i + 1 < tok.Count; i += 2)
        {
            var k = tok[i]; var vs = tok[i + 1];
            if (!int.TryParse(vs, out var v)) { notes.Add($"PointsPerContact: voce non convertita '{k}, {vs}'."); continue; }
            var ku = k.ToUpperInvariant();
            if (UdcBands.TryGetValue(ku, out var b)) bands.Add(new PointRule { When = new Condition { Band = new() { b } }, Points = v });
            else if (UdcModes.TryGetValue(ku, out var md)) modes.Add(new PointRule { When = new Condition { Mode = md.ToList() }, Points = v });
            else if (ku == "MYCOUNTRY") ctry.Add(new PointRule { When = new Condition { Rel = "sameCountry" }, Points = v });
            else if (ku == "SAMECONTINENT") conts.Add(new PointRule { When = new Condition { Rel = "sameContinent" }, Points = v });
            else if (ku == "OTHERCONTINENT") conts.Add(new PointRule { When = new Condition { Rel = "otherContinent" }, Points = v });
            else if (Regex.IsMatch(ku, @"^(EU|AS|NA|SA|AF|OC)$"))
            {
                var t = "CONT_" + ku;
                def.StationTypes[t] = new StationType { Continents = new() { ku } };
                conts.Add(new PointRule { When = new Condition { His = t }, Points = v });
            }
            else if (Regex.IsMatch(ku, @"^[A-Z0-9]{1,4}$") && !Regex.IsMatch(ku, @"^(EXCH|MISC|ISMISC|ISCOMMENT)"))
            {
                var t = "C_" + ku;
                def.StationTypes[t] = new StationType { Countries = new() { ku } };
                ctry.Insert(0, new PointRule { When = new Condition { His = t }, Points = v });
            }
            else notes.Add($"PointsPerContact: voce non convertita '{k}, {vs}'.");
        }
        if (tok.Count % 2 == 1 && int.TryParse(tok[^1], out var last)) fallback = last;
        // priorità N1MM: banda, modo, continente, paese
        def.Points.AddRange(bands); def.Points.AddRange(modes);
        // "MyCountry" va valutato prima di "SameContinent" per non confondere il proprio paese
        def.Points.AddRange(ctry.Where(r => r.When.Rel == "sameCountry"));
        def.Points.AddRange(conts); def.Points.AddRange(ctry.Where(r => r.When.Rel != "sameCountry"));
        if (fallback != null) def.Points.Add(new PointRule { Points = fallback.Value });
        if (def.Points.Count == 0) { def.Points.Add(new PointRule { Points = 1 }); notes.Add($"PointsPerContact non convertito: {ppc}. Usato 1 punto."); }
    }
}
