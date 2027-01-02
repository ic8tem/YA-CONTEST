// YA-CONTEST — GPL-3.0-or-later
// Generatore di log realistici per una definizione di contest e una stazione propria.
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Tests.Sim;

/// <summary>Una stazione propria simulata (etichetta per la tabella + dati di StationInfo).</summary>
public sealed class SimStation
{
    public required string Label { get; init; }
    public required StationInfo Info { get; init; }
    /// <summary>Il regolamento non dà punti a questa stazione (es. stazione italiana nel Commonwealth): punteggio 0 atteso.</summary>
    public bool ZeroScoreExpected { get; init; }

    public StationInfo Clone() => new()
    {
        Call = Info.Call, Locator = Info.Locator, CqZone = Info.CqZone, ItuZone = Info.ItuZone, Section = Info.Section, Province = Info.Province,
        AriAsc = Info.AriAsc, State = Info.State, Name = Info.Name, Email = Info.Email, Club = Info.Club, Address = Info.Address,
        Operators = Info.Operators, PowerW = Info.PowerW, Antenna = Info.Antenna, Country = Info.Country, Continent = Info.Continent,
        IsIsland = Info.IsIsland, IotaRef = Info.IotaRef, MemberNr = Info.MemberNr,
    };
}

/// <summary>Una stazione corrispondente: i suoi dati restano gli stessi su tutte le bande.</summary>
public sealed class Worked
{
    public required string Call { get; init; }
    public required CtyMatch Cty { get; init; }
    public string Locator { get; set; } = "";
    public string Iota { get; set; } = "";
    public int TotalQsos { get; set; }
    public Dictionary<string, string> Values { get; } = new(StringComparer.OrdinalIgnoreCase);
    public bool IsRover { get; init; }
    public bool IsMm { get; init; }
}

/// <summary>Log generato con quello che il generatore sa di aver messo dentro (doppi, rover, /MM).</summary>
public sealed class SimLog
{
    public required ContestDefinition Def { get; init; }
    public required SimStation Station { get; init; }
    public List<Qso> Qsos { get; } = new();
    public List<Qtc> Qtcs { get; } = new();
    public HashSet<long> InjectedDupeIds { get; } = new();
    /// <summary>QSO con un rover /R da un quadrato nuovo sulla stessa banda: per il regolamento CQ VHF è un QSO nuovo.</summary>
    public HashSet<long> RoverMoveIds { get; } = new();
    public HashSet<long> MmIds { get; } = new();
    public DateTime Start { get; init; }
    public double Hours { get; init; }
}

public static class SimGenerator
{
    // ------------------------------------------------------------------ utilità
    public static int StableHash(string s) { unchecked { uint h = 2166136261; foreach (var c in s) { h ^= c; h *= 16777619; } return (int)(h & 0x7fffffff); } }

    static readonly string[] HfBands = { "160", "80", "60", "40", "30", "20", "17", "15", "12", "10" };
    public static bool IsVhf(string band) => !HfBands.Contains(band);
    public static bool IsVhfContest(ContestDefinition d) => d.Bands.Count > 0 && d.Bands.All(IsVhf);

    public static Mode ParseMode(string m) => m.ToUpperInvariant() switch
    {
        "CW" => Mode.CW, "SSB" => Mode.SSB, "FM" => Mode.FM, "AM" => Mode.AM, "RTTY" => Mode.RTTY, "PSK" => Mode.PSK,
        "FT8" => Mode.FT8, "FT4" => Mode.FT4, _ => Mode.DIGI,
    };

    public static string ModeGroup(Mode m) => m switch { Mode.SSB or Mode.FM or Mode.AM => "PH", Mode.CW => "CW", _ => "DIG" };

    /// <summary>Chiave di doppio come la intende il regolamento (reimplementata qui, indipendente dal motore).</summary>
    public static string ExpectedDupeKey(ContestDefinition d, string call, string band, Mode mode, DateTime t) => (d.Dupe switch
    {
        "bandExactMode" => $"{call}|{band}|{mode}",
        "bandmode" => $"{call}|{band}|{ModeGroup(mode)}",
        "mode" => $"{call}|{ModeGroup(mode)}",
        "contest" => call,
        _ => $"{call}|{band}",
    }) + (d.DupePeriodMinutes is int pm && pm > 0 ? "|p" + (long)(t - DateTime.UnixEpoch).TotalMinutes / pm : "");

    static readonly Dictionary<string, double> BandWeight = new()
    {
        ["160"] = .05, ["80"] = .13, ["60"] = .01, ["40"] = .25, ["30"] = .02, ["20"] = .28, ["17"] = .02, ["15"] = .16, ["12"] = .01, ["10"] = .09,
        ["6"] = .12, ["4"] = .04, ["2"] = .55, ["70cm"] = .17, ["23cm"] = .06, ["13cm"] = .02, ["9cm"] = .01, ["6cm"] = .01, ["3cm"] = .015, ["1.2cm"] = .005, ["6mm"] = .003,
    };

    static double FreqFor(string band, Mode m, Random r)
    {
        double lo = Band.FromName(band)?.LowKHz ?? 14000;
        bool ph = m is Mode.SSB or Mode.FM or Mode.AM;
        switch (band)
        {
            case "160": return m == Mode.FT8 ? 1840 : m == Mode.FT4 ? 1843 : ph ? 1840 + r.Next(0, 60) : 1810 + r.Next(0, 30) + r.Next(10) / 10.0;
            case "80": return m == Mode.FT8 ? 3573 : m == Mode.FT4 ? 3575.5 : ph ? 3600 + r.Next(0, 190) : m == Mode.CW ? 3510 + r.Next(0, 50) + r.Next(10) / 10.0 : 3580 + r.Next(0, 20) + r.Next(10) / 10.0;
            case "40": return m == Mode.FT8 ? 7074 : m == Mode.FT4 ? 7047.5 : ph ? 7060 + r.Next(0, 140) : m == Mode.CW ? 7000 + r.Next(0, 40) + r.Next(10) / 10.0 : 7040 + r.Next(0, 20) + r.Next(10) / 10.0;
            case "20": return m == Mode.FT8 ? 14074 : m == Mode.FT4 ? 14080 : ph ? 14150 + r.Next(0, 190) : m == Mode.CW ? 14000 + r.Next(0, 60) + r.Next(10) / 10.0 : 14080 + r.Next(0, 19) + r.Next(10) / 10.0;
            case "15": return m == Mode.FT8 ? 21074 : m == Mode.FT4 ? 21140 : ph ? 21200 + r.Next(0, 240) : m == Mode.CW ? 21000 + r.Next(0, 60) + r.Next(10) / 10.0 : 21080 + r.Next(0, 19) + r.Next(10) / 10.0;
            case "10": return m == Mode.FT8 ? 28074 : m == Mode.FT4 ? 28180 : ph ? 28400 + r.Next(0, 300) : m == Mode.CW ? 28000 + r.Next(0, 70) + r.Next(10) / 10.0 : 28080 + r.Next(0, 19) + r.Next(10) / 10.0;
            case "60": return 5354;
            case "30": return 10120 + r.Next(0, 20);
            case "17": return ph ? 18130 : 18080;
            case "12": return ph ? 24950 : 24900;
            case "6": return m == Mode.FT8 ? 50313 : m == Mode.FT4 ? 50318 : ph ? 50150 + r.Next(0, 50) : 50080 + r.Next(0, 20);
            case "4": return 70200;
            case "2": return m == Mode.FT8 ? 144174 : ph ? 144200 + r.Next(0, 150) : 144050 + r.Next(0, 50);
            default: return lo + 200;
        }
    }

    static T Pick<T>(Random r, IList<T> l) => l[r.Next(l.Count)];

    static T PickWeighted<T>(Random r, IList<T> items, Func<T, double> w)
    {
        double tot = items.Sum(w);
        if (tot <= 0) return items[r.Next(items.Count)];
        double x = r.NextDouble() * tot;
        foreach (var it in items) { x -= w(it); if (x <= 0) return it; }
        return items[^1];
    }

    static string Letters(Random r, int n) { var c = new char[n]; for (int i = 0; i < n; i++) c[i] = (char)('A' + r.Next(26)); return new string(c); }

    // ------------------------------------------------------------------ stazioni proprie
    static StationInfo ItSouth() => new()
    {
        Call = "IC8TEM", Locator = "JN70DS", CqZone = 15, ItuZone = 28, Province = "NA", AriAsc = "C08", Name = "Test Operatore",
        Email = "test@example.org", Club = "ARI Napoli", Operators = "IC8TEM", PowerW = 100, Antenna = "Yagi", Address = "Via Roma 1\nNapoli",
    };

    static StationInfo ItNorth() => new()
    {
        Call = "IK2TST", Locator = "JN45OL", CqZone = 15, ItuZone = 28, Province = "MI", AriAsc = "L01", Name = "Test Nord",
        Email = "test2@example.org", Club = "ARI Milano", Operators = "IK2TST", PowerW = 100,
    };

    static readonly HashSet<string> ItalianOnly = new(StringComparer.OrdinalIgnoreCase) { "ARI4080", "ARISEZHF", "SEZVUSHF", "IAC", "TROFEOARI50", "TROFEOARIVHF", "MQC144", "ARIFT8", "CQBBI" };

    /// <summary>Ricava locatore, zone e campi dello scambio inviato per una stazione nel paese indicato.</summary>
    static StationInfo Foreign(SimWorld w, string mp, string call, ContestDefinition def, Random r)
    {
        var m = w.Cty.Lookup(call)!;
        var me = new StationInfo
        {
            Call = call, Locator = Locator.FromLonLat(Math.Clamp(m.Lon, -179, 179), Math.Clamp(m.Lat, -89, 89)), Name = "Sim " + mp,
            Email = "sim@example.org", Operators = CtyDat.EffectiveCall(call), PowerW = 100,
        };
        return me;
    }

    /// <summary>Completa i campi della mia stazione che compaiono nello scambio inviato (provincia, sezione, stato...) con valori validi.</summary>
    static void FillSentFields(SimWorld w, ContestDefinition def, StationInfo me, Random r)
    {
        var eng = new ScoringEngine(def, me, w.Cty);
        List<string>? spec = null;
        foreach (var t in eng.MyTypes) if (def.Sent.TryGetValue(t, out var l)) { spec = l; break; }
        spec ??= def.SentFor("*");
        // campi ricevuti di una stazione come me: stesso ordine dei campi inviati
        var fields = def.RcvdFor(eng.MyTypes);
        var meWorked = new Worked { Call = me.Call, Cty = w.Cty.Lookup(me.Call)!, Locator = me.Locator };
        for (int i = 0; i < spec.Count; i++)
        {
            var s = spec[i];
            if (s is not ("province" or "section" or "state" or "asc")) continue;
            var f = i < fields.Count ? fields[i] : new ExchangeField { Id = s, Kind = s };
            var v = FieldValue(w, def, f, meWorked, DateTime.UtcNow, Mode.CW, r, eng.MyTypes.ToList(), 1);
            if (v.Length == 0) continue;
            switch (s)
            {
                case "province": if (me.Province.Length == 0) me.Province = v; break;
                case "asc": if (me.AriAsc.Length == 0) me.AriAsc = v; break;
                default: if (me.Section.Length == 0) me.Section = v; break;
            }
        }
    }

    static SimStation Make(SimWorld w, ContestDefinition def, string label, StationInfo me, Random r, bool zero = false)
    {
        FillSentFields(w, def, me, r);
        return new SimStation { Label = label, Info = me, ZeroScoreExpected = zero };
    }

    static string CallFor(SimWorld w, string mp, string suffix)
    {
        if (!w.ByPrefix.TryGetValue(mp, out var se)) return "";
        var stem = se.Stems.FirstOrDefault(s => char.IsDigit(s[^1]) && "123456789".Contains(s[^1])) ?? se.Stems[0];
        return stem + suffix;
    }

    static readonly string[] ContinentHub = { "AS:JA", "OC:VK", "SA:PY", "NA:K", "AF:ZS", "EU:DL" };

    /// <summary>2–3 stazioni proprie adatte al contest: sempre una italiana; poi le stazioni dei paesi o continenti che il regolamento tratta a parte.</summary>
    public static List<SimStation> StationsFor(SimWorld w, string id, ContestDefinition def)
    {
        var r = new Random(StableHash("st:" + id));
        var list = new List<SimStation>();
        var it = ItSouth();
        switch (id.ToUpperInvariant())
        {
            case "INC": it.MemberNr = "MI300"; break;
            case "INORC": it.MemberNr = "IN123"; break;
            case "YOTA": it.MemberNr = "24"; break;
            case "RSGBCLUBCALLS": it.MemberNr = "NC"; break;
            case "STEWPERRY": it.PowerW = 100; break;
        }
        bool commonwealth = def.Cabrillo == "RSGB-COMMONWEALTH";
        bool euOnly = id.Equals("EUHFC", StringComparison.OrdinalIgnoreCase);   // contano solo i QSO fra europei: fuori Europa il punteggio è 0
        list.Add(Make(w, def, "IT " + it.Call, it, r, zero: commonwealth));
        bool vhf = IsVhfContest(def) || (def.Distance != null && def.Distance.Method != "stew");
        if (ItalianOnly.Contains(id) || (vhf && id is "LAZIOVHF"))
        {
            var n = ItNorth();
            list.Add(Make(w, def, "IT " + n.Call, n, r));
            if (id == "LAZIOVHF") { var l = ItSouth(); l.Call = "IZ0TST"; l.Locator = "JN61FW"; l.Province = "RM"; l.AriAsc = "F06"; list.Add(Make(w, def, "IT " + l.Call, l, r)); }
            return list;
        }
        if (vhf)
        {
            var (mp, loc) = id switch
            {
                "ALPEADRIA" => ("S5", "JN76EB"), "HEMUS144" => ("LZ", "KN22TR"), "AGCWVHF" => ("DL", "JO40HD"),
                "CQVHFDIGI" or "CQVHFSSBCW" or "ARRLEME" => ("K", "FN31PR"), _ => ("OE", "JN88EF"),
            };
            if (def.StationTypes.Values.Any(t => t.Countries.Contains("K") || t.Continents.Contains("NA"))) (mp, loc) = ("K", "FN31PR");
            var call = CallFor(w, mp, "TST");
            var f = Foreign(w, mp, call, def, r); f.Locator = loc;
            if (mp == "K") { f.Section = "CT"; f.State = "CT"; }
            list.Add(Make(w, def, $"{mp} {call}", f, r));
            if (id is "AGCWVHF") { var q = ItNorth(); q.PowerW = 5; list.Add(Make(w, def, "IT QRP " + q.Call, q, r)); }
            return list;
        }
        // stazioni dei tipi definiti per paese (sponsor) o per continente
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "I" };
        void AddCountry(string mp, string label)
        {
            if (list.Count >= 3 || !used.Add(mp)) return;
            var call = CallFor(w, mp, "TST");
            if (call.Length == 0) return;
            var f = Foreign(w, mp, call, def, r);
            if (mp is "K") { f.Section = "CT"; f.Locator = "FN31PR"; }
            list.Add(Make(w, def, $"{label} {call}", f, r, zero: commonwealth && !IsCommonwealth(def, mp) || euOnly && mp == "K"));
        }
        if (def.Cabrillo == "RSGB-IOTA")
        {
            var g = Foreign(w, "G", CallFor(w, "G", "TST"), def, r); g.IotaRef = "EU-005"; g.IsIsland = true; g.Locator = "IO91VM";
            list.Add(Make(w, def, "G isola " + g.Call, g, r));
        }
        if (def.StationTypes.Values.Any(t => t.CallSuffixes.Contains("/P")))
        {
            var g = Foreign(w, "G", CallFor(w, "G", "TST") + "/P", def, r); g.Locator = "IO91VM";
            list.Add(Make(w, def, "G portatile " + g.Call, g, r));
            used.Add("G");
        }
        foreach (var (name, t) in def.StationTypes)
        {
            if (t.Countries.Count > 0 && !t.Countries.Contains("I", StringComparer.OrdinalIgnoreCase))
            {
                var best = t.Countries.Where(c => w.ByPrefix.ContainsKey(c) && !used.Contains(c)).OrderByDescending(c => w.ByPrefix[c].Weight).FirstOrDefault();
                if (best != null) AddCountry(best, name);
            }
            else if (t.Continents.Count > 0 && !t.Continents.Contains("EU", StringComparer.OrdinalIgnoreCase))
            {
                var hub = ContinentHub.Select(x => x.Split(':')).FirstOrDefault(x => t.Continents.Contains(x[0], StringComparer.OrdinalIgnoreCase));
                if (hub != null) AddCountry(hub[1], name);
            }
        }
        if (euOnly) AddCountry("DL", "DL");
        if (list.Count == 1 || euOnly) AddCountry("K", "W");   // stazione DX fuori Europa
        return list;
    }

    /// <summary>Tipi di stazione ricavabili dal solo nominativo (paese, continente, suffisso).</summary>
    static List<string> TypesByCall(ContestDefinition def, Worked s) => def.StationTypes
        .Where(kv => kv.Value.Countries.Contains(s.Cty.Entity.MainPrefix, StringComparer.OrdinalIgnoreCase)
                  || kv.Value.Continents.Contains(s.Cty.Continent, StringComparer.OrdinalIgnoreCase)
                  || kv.Value.CallSuffixes.Any(x => s.Call.EndsWith(x, StringComparison.OrdinalIgnoreCase)))
        .Select(kv => kv.Key).ToList();

    static bool IsCommonwealth(ContestDefinition def, string mp) => def.StationTypes.Values.Any(t => t.Countries.Contains(mp, StringComparer.OrdinalIgnoreCase));

    // ------------------------------------------------------------------ durata e numero di QSO
    static double HoursFor(string id, ContestDefinition def)
    {
        var u = id.ToUpperInvariant();
        if (u.StartsWith("CQWW") || u.StartsWith("CQWPX") || u.StartsWith("ARRLDX") || u.StartsWith("AADX") || u.StartsWith("WAE")) return 48;
        if (u is "ARRLRTTY") return 30;
        if (u.StartsWith("REF") || u is "MEXICORTTY" or "ARRL10" or "CQMMDX") return 36;
        if (u is "RSGB80CC" or "RSGB80AUT") return 1.5;
        if (u is "RSGB160" or "RSGBCLUBCALLS" or "RSGBECLIPSECW" or "RSGBECLIPSEFT8" or "AGCWVHF") return 3;
        if (u.StartsWith("RSGBAFS") || u is "BARTGPSK63" or "BARTGSPRINT75" or "IAC" or "LAZIOVHF") return 4;
        if (u is "RSGBFT4") return 2;
        if (u is "RSGBLOWPOWER" or "SEZVUSHF" or "TROFEOARI50") return 6;
        if (u is "HEMUS144" or "ALPEADRIA") return 8;
        if (u is "YOTA" or "EUHFC") return 12;
        if (u is "DX" or "DXPEDITION") return 72;
        return 24;
    }

    // ------------------------------------------------------------------ preferenze di paese per contest
    static readonly string[] Commonwealthish = { "G", "GM", "GW", "GI", "GD", "GU", "GJ", "VE", "VK", "ZL", "ZS", "VU", "9H", "5B", "VP9", "ZF", "8P", "9Y", "V3" };

    static double CountryFactor(string id, ContestDefinition def, StationInfo me, CtyMatch myCty, SimEntity e)
    {
        var mp = e.Mp; var cont = e.E.Continent;
        bool meW = myCty.Entity.MainPrefix is "K" or "VE";
        bool In(params string[] l) => l.Contains(mp, StringComparer.OrdinalIgnoreCase);
        switch (id.ToUpperInvariant())
        {
            case "ARRLDXCW": case "ARRLDXSSB": return meW ? (In("K", "VE") ? 0 : 1) : (In("K", "VE") ? 60 : 0.01);
            case "ARRL160": return meW ? 1 : (In("K", "VE") ? 60 : 0.01);
            case "CQ160CW": case "CQ160SSB": case "ARRL10": case "ARRLRTTY": return In("K", "VE", "XE") ? 3 : 1;
            case "AADXCW": case "AADXSSB": return myCty.Continent == "AS" ? (cont == "AS" ? 3 : 1) : (cont == "AS" ? 100 : 0.01);
            case "OCDXSSB": return myCty.Continent == "OC" ? 1 : (cont == "OC" ? 100 : 0.01);
            case "REFCW": case "REFSSB":
                bool fr = In("F", "TK", "FG", "FM", "FY", "FR", "FH", "FS", "FJ", "FK", "FO", "FP", "FW");
                return myCty.Entity.MainPrefix is "F" or "TK" ? (fr ? 5 : 1) : (fr ? 100 : 0.01);
            case "UBADXCW": case "UBADXSSB": return In("ON") ? 10 : 1;
            case "OKOMDXCW": return myCty.Entity.MainPrefix is "OK" or "OM" ? 1 : (In("OK", "OM") ? 100 : 0.03);
            case "9ADX": return In("9A") ? 8 : 1;
            case "SPDXRTTY": return In("SP") ? 8 : 1;
            case "EARTTY": case "KINGEACW": case "KINGEASSB": return In("EA", "EA6", "EA8", "EA9") ? 8 : 1;
            case "MEXICORTTY": return In("XE") ? 20 : 1;
            case "RDXC": return In("UA", "UA9", "UA2") ? 4 : 1;
            case "ARIDX": return myCty.Entity.MainPrefix is "I" or "IS" or "IT9" ? (In("I", "IS", "IT9", "IG9") ? 0 : 1) : (In("I", "IS", "IT9") ? 15 : 1);
            case "WAECW": case "WAESSB": return (cont == "EU") == (myCty.Continent == "EU") ? 0.005 : 1;
            case "CQMMDX": return cont == "SA" ? 4 : 1;
            case "YBDXPIFT8": return In("YB") ? 10 : 1;
            case "EUDX": return def.StationTypes.TryGetValue("UE", out var ue) && ue.Countries.Contains(mp) ? 2 : 1;
            case "RSGBCOMMONWEALTH": return Commonwealthish.Contains(mp) || IsCommonwealth(def, mp) ? 50 : 0.003;
        }
        // contest con un paese organizzatore trattato a parte (tipo per paese che non comprende il mio): più QSO con quel paese
        foreach (var t in def.StationTypes.Values)
            if (t.Countries.Count > 0 && t.Countries.Contains(mp, StringComparer.OrdinalIgnoreCase) && !t.Countries.Contains(myCty.Entity.MainPrefix, StringComparer.OrdinalIgnoreCase)
                && t.Countries.Count <= 12)
                return 6;
        if (def.Cabrillo.StartsWith("RSGB") && def.Cabrillo != "RSGB-IOTA" && !def.Cabrillo.Contains("FT4") && def.Cabrillo != "RSGB-NFD" && def.Cabrillo != "RSGB-SSB-FD")
            return In("G", "GM", "GW", "GI", "GD", "GU", "GJ") ? 15 : 1;
        return 1;
    }

    // ------------------------------------------------------------------ valori dei campi dello scambio
    static readonly Dictionary<string, string> Iso = new(StringComparer.OrdinalIgnoreCase)
    {
        ["I"] = "IT", ["IT9"] = "IT", ["IS"] = "IT", ["IG9"] = "IT", ["DL"] = "DE", ["F"] = "FR", ["TK"] = "FR", ["EA"] = "ES", ["EA6"] = "ES", ["EA8"] = "ES", ["EA9"] = "ES",
        ["SP"] = "PL", ["OK"] = "CZ", ["OM"] = "SK", ["HA"] = "HU", ["OE"] = "AT", ["ON"] = "BE", ["PA"] = "NL", ["OZ"] = "DK", ["SM"] = "SE", ["OH"] = "FI",
        ["OH0"] = "FI", ["ES"] = "EE", ["YL"] = "LV", ["LY"] = "LT", ["S5"] = "SI", ["9A"] = "HR", ["LZ"] = "BG", ["YO"] = "RO", ["SV"] = "GR", ["SV5"] = "GR",
        ["SV9"] = "GR", ["CT"] = "PT", ["CT3"] = "PT", ["CU"] = "PT", ["EI"] = "IE", ["LX"] = "LU", ["9H"] = "MT", ["5B"] = "CY",
    };

    static readonly string[] Okres = { "APH", "ABE", "AKL", "BBN", "BPR", "BRA", "BRV", "CBU", "CHE", "OLO", "PRA", "ZLI", "KAR", "LIB", "OST", "TRE" };
    static readonly string[] Oblast = { "MA", "MO", "SP", "LO", "NN", "KR", "SV", "NS", "KK", "RO", "VO", "PE", "TO", "OM", "CB", "KL" };
    static readonly string[] Powiat = { "WA", "KR", "PO", "GD", "WR", "LO", "KA", "BI", "SZ", "LU", "KI", "OL", "OP", "RZ", "TO", "ZG" };
    static readonly string[] Naval = { "MI", "FN", "GR", "IN", "MA", "MF", "CA", "PN", "RN", "YO" };
    static readonly string[] Clubs = { "NEWB", "CDXC", "BARC", "SDXC", "WARC", "HARC", "LDXC", "CARS" };
    static readonly Dictionary<string, string> HqSoc = new(StringComparer.OrdinalIgnoreCase)
    { ["I"] = "ARI", ["DL"] = "DARC", ["G"] = "RSGB", ["K"] = "ARRL", ["F"] = "REF", ["EA"] = "URE", ["JA"] = "JARL", ["SP"] = "PZK", ["OK"] = "CRK", ["UA"] = "SRR" };

    static IReadOnlyCollection<string> ListCodes(SimWorld w, string list) => list == "us_states_ve" ? w.Lists.Codes("us_states").Concat(w.Lists.Codes("ve_provinces")).ToList() : w.Lists.Codes(list);

    static string StateFor(SimWorld w, Worked s, Random r)
    {
        var mp = s.Cty.Entity.MainPrefix;
        return mp switch
        {
            "K" => Pick(r, w.Lists.Codes("us_states").Where(c => c is not ("AK" or "HI")).ToList()),
            "VE" => Pick(r, w.Lists.Codes("ve_provinces").ToList()),
            "XE" => Pick(r, w.Lists.Codes("mx_states").ToList()),
            "KH6" => "HI", "KL" => "AK",
            _ => "DX",
        };
    }

    public static string FieldValue(SimWorld w, ContestDefinition def, ExchangeField f, Worked s, DateTime t, Mode mode, Random r, List<string> hisTypes, double progress)
    {
        // valori fissi della stazione (stessi su tutte le bande): si scelgono una volta
        string Fixed(Func<string> gen) { var k = f.Id + "|" + f.Kind; if (!s.Values.TryGetValue(k, out var v)) s.Values[k] = v = gen(); return v; }
        var mp = s.Cty.Entity.MainPrefix;
        switch (f.Kind)
        {
            case "rst":
                if (mode is Mode.FT8 or Mode.FT4) { int db = r.Next(-20, 6); return (db >= 0 ? "+" : "-") + Math.Abs(db).ToString("00"); }
                bool ph = mode is Mode.SSB or Mode.FM or Mode.AM;
                return r.NextDouble() < 0.05 ? (ph ? "57" : "579") : (ph ? "59" : "599");
            case "serial":
                return Math.Max(1, (int)(progress * s.TotalQsos) + 1).ToString();
            case "cqzone": return Fixed(() => s.Cty.CqZone.ToString());
            case "ituzone": return Fixed(() => s.Cty.ItuZone.ToString());
            case "locator": return s.Locator;
            case "locator4": return s.Locator[..4];
            case "iota": return s.Iota;
        }
        var typeRx = def.StationTypes.Values.Where(t => t.Field == f.Id && t.Regex != null).Select(t => t.Regex!).ToList();
        bool IsType(string v) => typeRx.Any(x => System.Text.RegularExpressions.Regex.IsMatch(v, x, System.Text.RegularExpressions.RegexOptions.IgnoreCase));
        if (f.List != null && typeRx.Count > 0)
        {
            // elenco che decide anche il tipo (contee dei QSO party): ~25% "in-state", gli altri stato/provincia o DX
            return Fixed(() =>
            {
                var codes = ListCodes(w, f.List).ToList();
                var yes = codes.Where(IsType).ToList(); var no = codes.Where(c => !IsType(c)).ToList();
                if (r.NextDouble() < 0.25 && yes.Count > 0) return Pick(r, yes);
                // l'elenco può contenere solo i valori "in-state" (contee): gli altri passano stato/provincia o DX
                var st = StateFor(w, s, r);
                if (no.Contains(st) || (no.Count == 0 && st != "DX")) return st;
                if (no.Contains(mp)) return mp;
                if (no.Contains("DX") || no.Count == 0) return "DX";
                return Pick(r, no);
            });
        }
        if (f.List != null)
        {
            return Fixed(() =>
            {
                var codes = ListCodes(w, f.List).ToList();
                if (codes.Count == 0) return Letters(r, 2);
                switch (f.List)
                {
                    case "us_states_ve": case "us_states": case "arrl10_mults": case "us_ve13": case "arrl_rookie": case "naqp_mults": case "nccc_mults": case "cq160_mults": return StateFor(w, s, r) is var st && st != "DX" ? st : Pick(r, codes);
                    case "f_dept":
                        if (hisTypes.Contains("DOMTOM") && codes.Contains(mp)) return mp;
                        return Pick(r, codes.Where(c => char.IsDigit(c[0])).ToList());
                    case "eu_regions":
                        var iso = Iso.GetValueOrDefault(mp, "");
                        var reg = codes.Where(c => iso.Length > 0 && c.StartsWith(iso)).ToList();
                        return reg.Count > 0 ? Pick(r, reg) : Pick(r, codes);
                    case "uba_sections": return r.NextDouble() < 0.1 ? "XXX" : Pick(r, codes.Where(c => c is not ("XXX" or "UBA")).ToList());
                    case "ea_prov": return Pick(r, codes.Where(c => c != "SMR").ToList());
                    default: return Pick(r, codes);
                }
            });
        }
        switch (f.Kind)
        {
            case "state": return Fixed(() => StateFor(w, s, r));
            case "province": return Fixed(() => Pick(r, Powiat));
            case "section": return Fixed(() => Letters(r, 3));
            case "asc": return Fixed(() => Pick(r, w.Lists.Codes("asc").ToList()));
            case "power": return Fixed(() => Pick(r, new[] { "100", "1K", "KW", "500", "5", "400", "1500", "200", "50" }));
            case "number":
                return f.Id switch
                {
                    "age" when def.Cabrillo == "YOTA" => Fixed(() => (r.NextDouble() < 0.35 ? r.Next(8, 26) : r.Next(26, 80)).ToString()),
                    "age" => Fixed(() => r.NextDouble() < 0.15 ? "01" : r.Next(16, 85).ToString()),
                    "yr" => Fixed(() => r.Next(0, 100).ToString("00")),
                    "time" => t.ToString("HHmm"),
                    _ => Fixed(() => r.Next(1, 100).ToString()),
                };
        }
        // campi che decidono un tipo di stazione (socio, QRP, HQ, YL...): ~25% dei corrispondenti ha un valore che lo attiva
        if (typeRx.Count > 0 && f.Id is not ("zone" or "iota" or "reg" or "age"))
        {
            return Fixed(() =>
            {
                var pool = Candidates(r, s, t);
                bool member = r.NextDouble() < 0.25;
                var rx = Pick(r, typeRx);
                var yes = pool.Where(c => System.Text.RegularExpressions.Regex.IsMatch(c, rx, System.Text.RegularExpressions.RegexOptions.IgnoreCase)).ToList();
                var no = pool.Where(c => !typeRx.Any(x => System.Text.RegularExpressions.Regex.IsMatch(c, x, System.Text.RegularExpressions.RegexOptions.IgnoreCase))).ToList();
                var rich = yes.Where(c => c.Any(char.IsDigit) && c.Any(char.IsLetter)).ToList();
                if (member && rich.Count > 0 && r.NextDouble() < 0.8) return Pick(r, rich);
                if (member && yes.Count > 0) return Pick(r, yes);
                var plain = PlainValue(w, def, f, s, t, mode, r, progress);
                if (plain.Length > 0) return plain;
                if (f.Optional) return "";
                return no.Count > 0 ? Pick(r, no) : yes.Count > 0 ? Pick(r, yes) : plain;
            });
        }
        return PlainValue(w, def, f, s, t, mode, r, progress);
    }

    static readonly string[] Names = { "TOM", "ANNA", "OTTO", "PIERO", "JAN", "ROSEL", "LUCA", "MARIA", "HANS", "IVAN", "JOSE", "KEN" };

    /// <summary>Valori candidati per i campi che decidono un tipo (classi, categorie, numeri di socio...).</summary>
    static List<string> Candidates(Random r, Worked s, DateTime t)
    {
        var l = new List<string> { "A", "B", "C", "VLP", "QRP", "MP", "QRO", "LP", "YL", "OM", "Y", "M", "Q", "HQ", "H", "CM", "NC", "N", "NM", "XX",
            s.Cty.Continent, s.Cty.Continent + "M", s.Cty.Continent + "Q", s.Cty.Continent + "Y", "5W", "10W", "1W5" };
        foreach (var p in Naval.Concat(new[] { "MC", "IN", "MF", "RN" })) l.Add(p + r.Next(1, 2000));
        for (int i = 0; i < 6; i++) l.Add(r.Next(1, 3000).ToString());
        for (int i = 0; i < 4; i++) l.Add(r.Next(1, 100).ToString());
        return l;
    }

    static string PlainValue(SimWorld w, ContestDefinition def, ExchangeField f, Worked s, DateTime t, Mode mode, Random r, double progress)
    {
        string Fixed(Func<string> gen) { var k = f.Id + "|" + f.Kind + "|plain"; if (!s.Values.TryGetValue(k, out var v)) s.Values[k] = v = gen(); return v; }
        var mp = s.Cty.Entity.MainPrefix;
        string Serial() => Math.Max(1, (int)(progress * s.TotalQsos) + 1).ToString();
        if (f.Kind == "year") return Fixed(() => r.Next(1955, 2026).ToString());
        // campi di testo: dipendono dal contest
        return f.Id switch
        {
            "name" => Fixed(() => Pick(r, Names)),
            "coords" => Fixed(() =>
            {
                var (lo, la) = Locator.Center(s.Locator);
                return $"{Math.Abs(Math.Round(la)):0}{(la >= 0 ? "N" : "S")}{Math.Abs(Math.Round(lo)):0}{(lo >= 0 ? "O" : "W")}";
            }),
            "prec" => Fixed(() => Pick(r, new[] { "A", "B", "Q", "U", "M", "S" })),
            "chk" => Fixed(() => r.Next(0, 100).ToString("00")),
            "dok" or "ldk" => Fixed(() => (char)('A' + r.Next(26)) + r.Next(1, 60).ToString("00")),
            "bez" => Fixed(() => Letters(r, 2)),
            "agb" or "member" or "br" => f.Optional ? "" : "NM",
            "cat" => Fixed(() => Pick(r, new[] { "A", "B", "C" })),
            "yl" => Fixed(() => r.NextDouble() < 0.15 ? "YL" : "OM"),
            "pw" => Fixed(() => r.NextDouble() < 0.3 ? "QRP" : "QRO"),
            "qth" => Fixed(() => StateFor(w, s, r) is var st && st != "DX" ? st : mp),
            "sq" or "ex" or "col" => Fixed(() => Letters(r, 3)),
            "class" => Fixed(() => Pick(r, new[] { "A", "B", "B", "C", "C", "C" })),
            "cls" => "QRO",
            "cont" => s.Cty.Continent,
            "nr" => Serial(),
            "zone" => Fixed(() => r.NextDouble() < 0.03 ? HqSoc.GetValueOrDefault(mp, Pick(r, new[] { "AC", "R1", "R2", "R3" })) : s.Cty.ItuZone.ToString()),
            "okres" => Fixed(() => Pick(r, Okres)),
            "obl" => Fixed(() => Pick(r, Oblast)),
            "status" => "NC",
            "club" => s.Values.TryGetValue("status|text", out var stt) && stt is "HQ" or "H" or "CM" or "C" ? Fixed(() => Pick(r, Clubs)) : "",
            "hq" => "",
            "pwr" => "QRO",
            _ => f.Optional ? "" : Fixed(() => Letters(r, 3)),
        };
    }

    // ------------------------------------------------------------------ generazione del log
    public static SimLog Generate(SimWorld w, string id, ContestDefinition def, SimStation st)
    {
        var r = new Random(StableHash(id + "|" + st.Label));
        var me = st.Info;
        var eng = new ScoringEngine(def, st.Clone(), w.Cty);
        var myCty = w.Cty.Lookup(me.Call)!;
        double hours = HoursFor(id, def);
        bool vhf = IsVhfContest(def);
        bool distance = def.Distance != null;
        int target = vhf || (distance && def.Distance!.Method != "stew")
            ? (int)Math.Clamp(hours * 45 * (0.7 + 0.6 * r.NextDouble()), 200, 600)
            : (int)Math.Clamp(hours * 62 * (0.75 + 0.5 * r.NextDouble()), 200, 3000);
        var start = new DateTime(2026, 12, 19, id == "9ADX" ? 14 : 12, 0, 0, DateTimeKind.Utc);
        var log = new SimLog { Def = def, Station = st, Start = start, Hours = hours };

        // paesi lavorabili, pesati
        var (myLon, myLat) = Locator.Center(me.Locator.Length >= 4 ? me.Locator : "JN70");
        double maxKm = vhf ? (def.Bands.Contains("6") && def.Bands.Count <= 2 && !def.Bands.Contains("2") ? 2500 : 1300) : 1e9;
        if (id is "ARRLEME") maxKm = 1e9;
        var pool = w.Entities.Select(e =>
        {
            double wt = e.Weight * CountryFactor(id, def, me, myCty, e);
            if (vhf || distance && def.Distance!.Method != "stew")
            {
                double km = e.Mp == myCty.Entity.MainPrefix ? 0 : Locator.GreatCircleKm(myLat, myLon, e.E.Lat, e.E.Lon);
                if (km > maxKm) wt = 0;
                else wt *= km < 300 ? 6 : km < 700 ? 3 : 1;
                if (e.Mp == myCty.Entity.MainPrefix) wt *= 12;
            }
            if (ItalianOnly.Contains(id)) wt = e.Mp is "I" or "IS" or "IT9" ? (e.Mp == "I" ? 10 : 1) : (id == "SEZVUSHF" ? wt * 0.02 : 0);
            return (E: e, W: wt);
        }).Where(x => x.W > 0).ToList();

        var modes = def.Modes.Select(ParseMode).Distinct().ToList();
        if (modes.Count == 0) modes.Add(Mode.CW);
        double ModeW(Mode m) => m switch { Mode.CW => 1, Mode.SSB => 1, Mode.FM => 0.15, _ => modes.Count == 1 ? 1 : 0.4 };
        var bands = def.Bands.Count > 0 ? def.Bands : new List<string> { "20" };

        var stations = new List<Worked>();
        var callsUsed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { me.Call };
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var serialByBand = new Dictionary<string, int>();
        int serial = 0;
        bool isCqVhf = def.Cabrillo.StartsWith("CQ-VHF");
        bool hasMm = def.StationTypes.Values.Any(t => t.CallSuffixes.Contains("/MM"));
        bool hasPort = def.StationTypes.Values.Any(t => t.CallSuffixes.Contains("/P"));
        bool iota = def.Rcvd.Values.Any(l => l.Any(f => f.Kind == "iota"));
        var allSuffixes = def.StationTypes.Values.SelectMany(t => t.CallSuffixes).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var otherSuffixes = allSuffixes.Where(x => x.StartsWith('/') && x is not ("/MM" or "/R" or "/P" or "/AM")).ToList();
        var specialCalls = allSuffixes.Where(x => !x.StartsWith('/') && x.Any(char.IsDigit) && x.Any(char.IsLetter)).ToList();

        Worked NewStation()
        {
            for (int tries = 0; tries < 200; tries++)
            {
                var (e, _) = PickWeighted(r, pool, x => x.W);
                var stem = Pick(r, e.Stems);
                var call = stem + Letters(r, r.NextDouble() < 0.25 ? 2 : 3);
                // /MM solo da paesi che il regolamento non tratta a parte (un JA/MM non passa la prefettura)
                bool mm = hasMm && r.NextDouble() < 0.01 && !def.StationTypes.Values.Any(t => t.Countries.Contains(e.Mp, StringComparer.OrdinalIgnoreCase)), rover = isCqVhf && r.NextDouble() < 0.03;
                bool port = !mm && !rover && hasPort && r.NextDouble() < 0.2;
                var m = w.Cty.Lookup(call);
                if (m == null || !ReferenceEquals(m.Entity, e.E)) continue;
                if (r.NextDouble() < 0.01 && !mm && !rover && e.Mp != "K")
                {
                    // ogni tanto un nominativo con prefisso portatile (es. EA8/DL1ABC): il paese è quello del prefisso
                    var host = Pick(r, w.Entities.Where(x => x.Weight >= 0.5 && x.E.Continent == e.E.Continent).ToList());
                    var hostPfx = host.Stems[0].TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
                    var c2 = (hostPfx.Length > 0 ? hostPfx : host.Stems[0]) + "/" + call;
                    var m2 = w.Cty.Lookup(c2);
                    if (m2 != null && pool.Any(p => ReferenceEquals(p.E.E, m2.Entity))) { call = c2; m = m2; }
                }
                if (mm) { call += "/MM"; m = w.Cty.Lookup(call) ?? m; }
                if (rover) call += "/R";
                if (port) call += "/P";
                // altri suffissi che il regolamento tratta a parte (/BB, /QRP, /M...): ~10% dei nominativi
                if (!mm && !rover && !port && otherSuffixes.Count > 0 && r.NextDouble() < 0.1) call += Pick(r, otherSuffixes);
                // stazioni speciali indicate per nominativo (G6XX, F8UFT, RAEM...): ogni tanto proprio loro
                if (specialCalls.Count > 0 && r.NextDouble() < 0.004)
                {
                    var sc0 = Pick(r, specialCalls);
                    var ms = w.Cty.Lookup(sc0);
                    if (ms != null && !callsUsed.Contains(sc0)) { call = sc0; m = ms; }
                }
                if (!callsUsed.Add(call)) continue;
                var s = new Worked { Call = call, Cty = m, IsMm = mm, IsRover = rover, TotalQsos = r.Next(50, 3000) };
                // locatore vicino al centro del paese (Italia: tutta la penisola)
                double lat, lon;
                if (m.Entity.MainPrefix == "I") { lat = 38 + r.NextDouble() * 8; lon = 7.5 + r.NextDouble() * 10.5; }
                else if (m.Entity.MainPrefix == "K") { lat = 30 + r.NextDouble() * 17; lon = -122 + r.NextDouble() * 52; }
                else { lat = m.Lat + (r.NextDouble() - 0.5) * 3; lon = m.Lon + (r.NextDouble() - 0.5) * 4; }
                s.Locator = Locator.FromLonLat(Math.Clamp(lon, -179.9, 179.9), Math.Clamp(lat, -89.9, 89.9));
                if (iota)
                {
                    bool island = m.Entity.MainPrefix is "G" or "GM" or "GW" or "GI" or "GD" or "GU" or "GJ" or "EI" or "IT9" or "IS" or "EA8" or "EA6" or "CT3" or "CU" or "SV9" or "OH0" or "JA" or "VK" or "ZL" or "KH6" or "9H" or "5B"
                                  || r.NextDouble() < 0.2;
                    if (island) s.Iota = m.Continent + "-" + r.Next(1, 200).ToString("000");
                }
                stations.Add(s);
                return s;
            }
            throw new InvalidOperationException("Nessun nominativo generabile: pool vuoto?");
        }

        var times = new List<DateTime>();
        double step = hours * 3600.0 / target;
        double tt = 30;
        for (int i = 0; i < target; i++) { tt += Math.Max(1, step * (0.3 + 1.4 * r.NextDouble())); times.Add(start.AddSeconds(Math.Round(tt))); }
        long nextId = 1;

        Qso Build(Worked s, string band, Mode mode, DateTime t, double progress)
        {
            var fields = eng.FieldsFor(s.Call);
            var types = TypesByCall(def, s);
            string[] rc = fields.Select(f => FieldValue(w, def, f, s, t, mode, r, types, progress)).ToArray();
            var f2 = eng.FieldsFor(s.Call, rc);
            if (f2.Count != fields.Count || !f2.Select(x => x.Id).SequenceEqual(fields.Select(x => x.Id)))
            {
                fields = f2;
                rc = fields.Select(f => FieldValue(w, def, f, s, t, mode, r, types, progress)).ToArray();
            }
            int ri = fields.ToList().FindIndex(x => x.Kind == "rst");
            int nr = distance ? (serialByBand[band] = serialByBand.GetValueOrDefault(band) + 1) : ++serial;
            return new Qso
            {
                Id = nextId++, TimeUtc = t, FreqKHz = FreqFor(band, mode, r), Band = band, Mode = mode, Call = s.Call,
                RcvdExch = rc, RcvdRst = ri >= 0 && ri < rc.Length ? rc[ri] : "", SentNr = nr, SentExch = eng.SentExchange(nr, mode),
                SentRst = mode is Mode.SSB or Mode.FM or Mode.AM ? "59" : "599", Operator = me.Call, IsRun = r.NextDouble() < 0.6,
            };
        }

        for (int i = 0; i < target; i++)
        {
            var t = times[i];
            double progress = (t - start).TotalSeconds / (hours * 3600);
            // doppio voluto (~2%)
            if (log.Qsos.Count > 20 && r.NextDouble() < 0.02)
            {
                // nei contest a periodi (AGB, ES Open) il doppio dev'essere nello stesso periodo
                var cands = def.DupePeriodMinutes is int pm && pm > 0
                    ? log.Qsos.Where(q => ExpectedDupeKey(def, q.Call, q.Band, q.Mode, q.TimeUtc) == ExpectedDupeKey(def, q.Call, q.Band, q.Mode, t)).ToList()
                    : log.Qsos;
                var src = cands.Count > 0 ? cands[r.Next(cands.Count)] : null;
                if (src != null && !log.InjectedDupeIds.Contains(src.Id) && !log.RoverMoveIds.Contains(src.Id))
                {
                    var s0 = stations.First(x => x.Call == src.Call);
                    var d = Build(s0, src.Band, src.Mode, t, progress);
                    d.RcvdExch = (string[])src.RcvdExch.Clone(); d.RcvdRst = src.RcvdRst;
                    log.Qsos.Add(d); log.InjectedDupeIds.Add(d.Id);
                    if (s0.IsMm) log.MmIds.Add(d.Id);
                    continue;
                }
            }
            // rover che cambia quadrato e si fa rilavorare sulla stessa banda
            if (isCqVhf && r.NextDouble() < 0.01)
            {
                var rv = stations.Where(x => x.IsRover).ToList();
                var prev = rv.Count > 0 ? log.Qsos.LastOrDefault(q => rv.Any(x => x.Call == q.Call) && !log.InjectedDupeIds.Contains(q.Id)) : null;
                if (prev != null)
                {
                    var s0 = rv.First(x => x.Call == prev.Call);
                    var (lo, la) = Locator.Center(s0.Locator);
                    s0.Locator = Locator.FromLonLat(lo + 2.1, la);   // quadrato accanto
                    var q = Build(s0, prev.Band, prev.Mode, t, progress);
                    if (keys.Add(ExpectedDupeKey(def, q.Call, q.Band, q.Mode, t) + "|" + s0.Locator[..4]))
                    {
                        log.Qsos.Add(q); log.RoverMoveIds.Add(q.Id);
                        continue;
                    }
                }
            }
            for (int tries = 0; tries < 50; tries++)
            {
                var band = PickWeighted(r, bands, b => BandWeight.GetValueOrDefault(b, 0.02));
                var mode = PickWeighted(r, modes, ModeW);
                // stazione già lavorata (su un'altra banda/modo) o nuova
                Worked s = stations.Count > 30 && r.NextDouble() < 0.45 ? stations[r.Next(stations.Count)] : NewStation();
                var key = ExpectedDupeKey(def, s.Call, band, mode, t) + (s.IsRover ? "|" + s.Locator[..4] : "");
                if (!keys.Add(key)) continue;
                var q = Build(s, band, mode, t, progress);
                log.Qsos.Add(q);
                if (s.IsMm) log.MmIds.Add(q.Id);
                break;
            }
        }

        // QTC del WAE
        if (def.Qtc is { Enabled: true } rule)
        {
            bool meEu = myCty.Continent == "EU";
            var perStation = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            int series = 0;
            foreach (var q in log.Qsos.Where(q => !log.InjectedDupeIds.Contains(q.Id)))
            {
                var hc = w.Cty.Lookup(q.Call)!;
                bool other = (hc.Continent == "EU") != meEu;
                if (!other || r.NextDouble() > 0.12 || log.Qtcs.Count > log.Qsos.Count / 2) continue;
                int have = perStation.GetValueOrDefault(q.Call);
                int n = Math.Min(rule.MaxPerStation - have, r.Next(1, 11));
                if (n <= 0) continue;
                bool iSend = rule.Direction == "euFromDx" ? !meEu : r.NextDouble() < 0.5;
                series++;
                for (int k = 0; k < n; k++)
                {
                    var past = log.Qsos[r.Next(log.Qsos.Count)];
                    log.Qtcs.Add(new Qtc
                    {
                        TimeUtc = q.TimeUtc.AddSeconds(20 + k), Band = q.Band, Mode = q.Mode,
                        ReceiverCall = iSend ? q.Call : me.Call, SenderCall = iSend ? me.Call : q.Call,
                        Group = $"{series}/{n}", QsoTime = past.TimeUtc.ToString("HHmm"), QsoCall = past.Call, QsoNr = past.SentNr.ToString("000"), Sent = iSend,
                    });
                }
                perStation[q.Call] = have + n;
            }
            for (int i = 0; i < log.Qtcs.Count; i++) log.Qtcs[i].Id = i + 1;
        }
        return log;
    }

    /// <summary>Copia di un QSO con i soli dati inseriti (niente campi calcolati dal motore).</summary>
    public static Qso CloneInput(Qso q) => new()
    {
        Id = q.Id, TimeUtc = q.TimeUtc, FreqKHz = q.FreqKHz, Band = q.Band, Mode = q.Mode, Call = q.Call, SentRst = q.SentRst, SentExch = q.SentExch,
        RcvdRst = q.RcvdRst, RcvdExch = (string[])q.RcvdExch.Clone(), SentNr = q.SentNr, Operator = q.Operator, Radio = q.Radio, IsRun = q.IsRun,
        Comment = q.Comment, Station = q.Station,
    };
}
