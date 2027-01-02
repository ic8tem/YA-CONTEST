// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

public class ScoringTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    [Fact] public void Cty_Basics()
    {
        Assert.Equal("I", Cty.Lookup("IK8ABC")!.Entity.MainPrefix);
        Assert.Equal("OH", Cty.Lookup("OH2BH")!.Entity.MainPrefix);
        Assert.Equal("EU", Cty.Lookup("DL1ABC")!.Continent);
        Assert.Equal("K", Cty.Lookup("W1AW")!.Entity.MainPrefix);
        Assert.Equal("NA", Cty.Lookup("VE3ABC")!.Continent);
    }

    [Fact] public void Locator_Iaru()
    {
        Assert.True(Locator.IsValid("JN70FQ")); Assert.True(Locator.IsValid("IO91GI44")); Assert.False(Locator.IsValid("JO50P"));
        int km = Locator.IaruKm("JN70FQ", "JN86AW");
        Assert.InRange(km, 650, 760);
        Assert.Equal(1, Locator.IaruKm("JN70FQ", "JN70FQ"));
    }

    [Fact] public void Wpx_Prefixes()
    {
        Assert.Equal("N8", Wpx.Prefix("N8BJQ")); Assert.Equal("WD8", Wpx.Prefix("WD8ABC")); Assert.Equal("HG19", Wpx.Prefix("HG19ABC"));
        Assert.Equal("9A1", Wpx.Prefix("9A1A")); Assert.Equal("4X6", Wpx.Prefix("4X6TT")); Assert.Equal("2E0", Wpx.Prefix("2E0ABC"));
        Assert.Equal("7K1", Wpx.Prefix("7K1ABC")); Assert.Equal("8J20", Wpx.Prefix("8J20A")); Assert.Equal("3DA0", Wpx.Prefix("3DA0RS"));
        Assert.Equal("PA0", Wpx.Prefix("PA/N8BJQ")); Assert.Equal("XE0", Wpx.Prefix("XEFTJW")); Assert.Equal("N8", Wpx.Prefix("N8BJQ/P"));
    }

    [Fact] public void CqWw_Points_And_Mults()
    {
        var e = new ScoringEngine(Def("CQWWCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        var log = new List<Qso> { Q("DL1ABC", "20", Mode.CW, "599", "14"), Q("K3XYZ", "20", Mode.CW, "599", "05"), Q("I2XYZ", "20", Mode.CW, "599", "15"), Q("DL1ABC", "20", Mode.CW, "599", "14"), Q("DL1ABC", "40", Mode.CW, "599", "14") };
        var r = e.Score(log);
        Assert.Equal(1, r.Dupes); Assert.Equal(4, r.Qsos);
        Assert.Equal(1 + 3 + 0 + 1, r.Points);
        // zone 14,5,15 su 20 + 14 su 40 = 4; paesi DL,K,I su 20 + DL su 40 = 4
        Assert.Equal(8, r.Mults);
        Assert.Equal(5 * 8, r.Score);
    }

    [Fact] public void CqWw_MaritimeMobile_solo_zona()
    {
        // CQ WW: le /MM non hanno DXCC, contano solo come moltiplicatore di zona
        var e = new ScoringEngine(Def("CQWWCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] { Q("DL1ABC/MM", "20", Mode.CW, "599", "33"), Q("K3XYZ", "20", Mode.CW, "599", "05") });
        Assert.Equal(2, r.Qsos);
        Assert.Equal(3, r.Mults);   // zone 33 e 5 + paese K; nessun paese per la /MM
    }

    [Fact] public void Cq160_Points_And_Mults()
    {
        var e = new ScoringEngine(Def("CQ160CW"), new StationInfo { Call = "IK8ABC", CqZone = 15 }, Cty);
        Assert.Equal("599 15", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] { Q("I2XYZ", "160", Mode.CW, "599", "15"), Q("DL1ABC", "160", Mode.CW, "599", "14"), Q("DL2XYZ", "160", Mode.CW, "599", "14"),
                                Q("K1AR", "160", Mode.CW, "599", "MA"), Q("W1AW", "160", Mode.CW, "599", "CT"), Q("VE3XYZ", "160", Mode.CW, "599", "ON"), Q("K1AR", "160", Mode.CW, "599", "MA") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(2 + 5 + 5 + 10 + 10 + 10, r.Points);
        Assert.Equal(2 + 3, r.Mults);   // paesi I, DL; MA, CT, ON
    }

    [Fact] public void CqVhf_Grids()
    {
        var e = new ScoringEngine(Def("CQVHFSSBCW"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        Assert.Equal("JN70", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] { Q("I4ABC", "6", Mode.SSB, "JN54"), Q("I5ABC", "6", Mode.SSB, "JN54"), Q("I4ABC", "2", Mode.SSB, "JN54"), Q("9A1A", "2", Mode.CW, "JN75") });
        Assert.Equal(1 + 1 + 2 + 2, r.Points);
        Assert.Equal(1 + 2, r.Mults);
        Assert.Equal(6 * 3, r.Score);
    }

    [Fact] public void Inorc_NavalPointsAndMults()
    {
        var e = new ScoringEngine(Def("INORC"), new StationInfo { Call = "IK8ABC", MemberNr = "INORC 123" }, Cty);
        Assert.Equal("599 INORC 123", e.SentExchange(5, Mode.CW));
        var r = e.Score(new[] { Q("I0ABC", "40", Mode.CW, "599", "INORC 45"), Q("I0ABC", "20", Mode.CW, "599", "INORC 45"), Q("DL1ABC", "40", Mode.CW, "599", "MF 12"), Q("K1AR", "20", Mode.CW, "599", "017") });
        Assert.Equal(10 + 10 + 10 + 1, r.Points);
        Assert.Equal(2, r.Mults);   // I0ABC una volta sola, DL1ABC
    }

    [Fact] public void Lazio_AreaFactor()
    {
        var e = new ScoringEngine(Def("LAZIOVHF"), new StationInfo { Call = "IC8TEM", Locator = "JN70DS", Province = "NA" }, Cty);
        var a = e.Score(new[] { Q("I4ABC", "2", Mode.SSB, "59", "001", "JN54AB", "BO") });
        var km = a.Points / 4;   // Sud ×4 vale anche verso il Nord (si prende il coefficiente più alto)
        Assert.Equal(km * 4, a.Points);
        var n = new ScoringEngine(Def("LAZIOVHF"), new StationInfo { Call = "I4XYZ", Locator = "JN54AB", Province = "BO" }, Cty);
        Assert.Equal(km * 1, n.Score(new[] { Q("I2ABC", "2", Mode.SSB, "59", "001", "JN70DS", "MI") }).Points);   // Nord-Nord ×1
        Assert.Equal(km * 2, n.Score(new[] { Q("I0ABC", "2", Mode.SSB, "59", "001", "JN70DS", "PG") }).Points);   // IØ Umbria ×2
        Assert.Equal(km * 4, n.Score(new[] { Q("I0ABC", "2", Mode.SSB, "59", "001", "JN70DS", "RM") }).Points);   // IØ Lazio ×4
        Assert.Equal(km * 2, n.Score(new[] { Q("9A1A", "2", Mode.SSB, "59", "001", "JN70DS", "") }).Points);      // estero ×2
    }

    [Fact] public void Cqmm_PointsAndMults()
    {
        var e = new ScoringEngine(Def("CQMMDX"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 EU", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] { Q("I2XYZ", "20", Mode.CW, "599", "EU"), Q("DL1ABC", "40", Mode.CW, "599", "EU"), Q("PY2ABC", "20", Mode.CW, "599", "SA"),
                                Q("PY2ABC", "40", Mode.CW, "599", "SA"), Q("LU1ABC", "15", Mode.CW, "599", "SAM"), Q("K1AR", "20", Mode.CW, "599", "NAQ") });
        Assert.Equal(1 + 4 + 3 + 6 + 10 + 10, r.Points);
        Assert.Equal(3 + 5, r.Mults);   // prefissi SA: PY2 su 20 e su 40, LU1 su 15; DXCC una volta: I, DL, PY, LU, K
    }

    [Fact] public void AriDx_DxStation()
    {
        var e = new ScoringEngine(Def("ARIDX"), new StationInfo { Call = "DL1ABC" }, Cty);
        var r = e.Score(new[] { Q("I8ABC", "20", Mode.CW, "599", "NA"), Q("I8ABC", "20", Mode.SSB, "59", "NA"), Q("DL2XYZ", "20", Mode.CW, "599", "001"),
                                Q("F5ABC", "20", Mode.CW, "599", "002"), Q("K1AR", "40", Mode.CW, "599", "003"), Q("IT9ABC", "40", Mode.CW, "599", "PA") });
        Assert.Equal(10 + 10 + 0 + 1 + 3 + 10, r.Points);
        Assert.Equal(1 + 2 + 1 + 1, r.Mults);   // NA su 20 una volta; DL e F su 20; K e PA su 40
    }

    [Fact] public void AriDx_ItalianStation()
    {
        var e = new ScoringEngine(Def("ARIDX"), new StationInfo { Call = "IC8TEM", Province = "NA" }, Cty);
        Assert.Equal("599 NA", e.SentExchange(1, Mode.CW));   // l'italiano passa la provincia, non il progressivo
        var r = e.Score(new[] { Q("DL1ABC", "20", Mode.CW, "599", "001"), Q("F5ABC", "20", Mode.CW, "599", "002"), Q("K1AR", "20", Mode.CW, "599", "003"), Q("K1AR", "40", Mode.CW, "599", "004") });
        Assert.Equal(1 + 1 + 3 + 3, r.Points);
        Assert.Equal(3 + 1, r.Mults);   // paesi DXCC per banda: DL, F, K su 20; K su 40
        // italiano con italiano: nessun punto e nessun moltiplicatore
        var ii = e.Score(new[] { Q("I2XYZ", "20", Mode.CW, "599", "MI") });
        Assert.Equal(0, ii.Points); Assert.Equal(0, ii.Mults);
    }

    [Fact] public void Lombardia_anelli_di_quadrati()
    {
        Assert.Equal(1, ScoringEngine.SquareRing("JN45AA", "JN45XX"));
        Assert.Equal(2, ScoringEngine.SquareRing("JN45AA", "JN56AA"));
        Assert.Equal(3, ScoringEngine.SquareRing("JN45", "JN63"));
        Assert.Equal(2, ScoringEngine.SquareRing("JN49", "JO40"));   // attraverso il bordo del campo
    }

    [Fact] public void Ferragosto_km_per_referenze_piu_uno()
    {
        var d = Def("FERRAGOSTOFD");
        Assert.Equal(1, d.MultOffset);
    }

    [Fact] public void Holyland_punti_e_moltiplicatori()
    {
        var e = new ScoringEngine(Def("HOLYLAND"), new StationInfo { Call = "IC8TEM" }, Cty);
        var r = e.Score(new[] { Q("4X1AB", "20", Mode.CW, "599", "F15RH"), Q("4X1AB", "20", Mode.SSB, "59", "F15RH"), Q("4Z5CD", "40", Mode.CW, "599", "G12AB"),
                                Q("I2XYZ", "20", Mode.CW, "599", "001"), Q("DL1ABC", "20", Mode.CW, "599", "002"), Q("K1AR", "20", Mode.CW, "599", "003"),
                                Q("DL1ABC/MM", "15", Mode.CW, "599", "004") });
        Assert.Equal(8 + 8 + 8 + 1 + 2 + 4 + 4, r.Points);
        // Area per banda (F15RH su 20 una volta sola anche in due modi, G12AB su 40) + DXCC per banda (4X, I, DL, K su 20; 4X su 40); /MM nessuno
        Assert.Equal(2 + 5, r.Mults);
    }

    [Fact] public void OkomDx_straniero_conta_distretti_e_paesi()
    {
        var e = new ScoringEngine(Def("OKOMDXCW"), new StationInfo { Call = "IC8TEM" }, Cty);
        var r = e.Score(new[] { Q("OK1ABC", "20", Mode.CW, "599", "APB"), Q("OM3XYZ", "20", Mode.CW, "599", "BAA"), Q("DL1ABC", "20", Mode.CW, "599", "001"),
                                Q("K1AR", "20", Mode.CW, "599", "002"), Q("I2XYZ", "20", Mode.CW, "599", "003"), Q("DL1ABC/MM", "40", Mode.CW, "599", "004") });
        Assert.Equal(10 + 10 + 3 + 5 + 1 + 5, r.Points);
        Assert.Equal(2 + 5, r.Mults);   // distretti APB e BAA; paesi OK, OM, DL, K, I su 20; la /MM niente
    }

    [Fact] public void Vermont_bassa_potenza_fino_a_150_W()
    {
        var e = new ScoringEngine(Def("QP_VT"), new StationInfo { Call = "IC8TEM", PowerW = 150 }, Cty);
        var hi = new ScoringEngine(Def("QP_VT"), new StationInfo { Call = "IC8TEM", PowerW = 151 }, Cty);
        var log = new[] { Q("W1ABC", "20", Mode.CW, "599", "WAS"), Q("W1ABC", "20", Mode.SSB, "59", "WAS") };
        Assert.True(hi.Score(log).Score > 0);
        Assert.Equal(hi.Score(log).Score * 3 / 2, e.Score(log).Score);
    }

    [Fact] public void BartgHf_CountryPlusAreasPerBand()
    {
        var e = new ScoringEngine(Def("BARTGHF"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] { Q("K1AR", "20", Mode.RTTY, "599", "001", "1200"), Q("W2XYZ", "20", Mode.RTTY, "599", "002", "1201"),
                                Q("K1AR", "40", Mode.RTTY, "599", "003", "1202"), Q("DL1ABC", "20", Mode.RTTY, "599", "004", "1203") });
        Assert.Equal(4, r.Points);
        Assert.Equal(2 + 2 + 2, r.Mults);   // su 20: K, DL + aree K1, K2; su 40: K + area K1
    }

    [Fact] public void Wpx_LowBandDoubling()
    {
        var e = new ScoringEngine(Def("CQWPXCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] { Q("K3XYZ", "40", Mode.CW, "599", "1"), Q("K3XYZ", "20", Mode.CW, "599", "2"), Q("DL1ABC", "80", Mode.CW, "599", "3"), Q("I2XYZ", "20", Mode.CW, "599", "4") });
        Assert.Equal(6 + 3 + 2 + 1, r.Points);
        Assert.Equal(3, r.Mults); // K3, DL1, I2
    }

    [Fact] public void Wae_Weights_And_Qtc()
    {
        var e = new ScoringEngine(Def("WAECW"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] { Q("W1ABC", "80", Mode.CW, "599", "1"), Q("K3ABC", "80", Mode.CW, "599", "2"), Q("JA1ABC", "20", Mode.CW, "599", "3"), Q("DL1ABC", "20", Mode.CW, "599", "4") },
            new[] { new Qtc(), new Qtc(), new Qtc() });
        // W1 e K3 sono aree diverse sugli 80 (×4 ciascuna), JA1 sui 20 (×2); DL non vale per un europeo
        Assert.Equal(4 + 4 + 2, r.Mults);
        Assert.Equal((3 + 3) * 10, r.Score);
    }

    [Fact] public void Vhf_Distance_Sum()
    {
        var e = new ScoringEngine(Def("IARUR1VHF"), new StationInfo { Call = "IK8ABC", Locator = "JN70FQ" }, Cty);
        var r = e.Score(new[] { Q("9A5ABC", "2", Mode.SSB, "59", "001", "JN86AW"), Q("S50ABC", "2", Mode.SSB, "59", "002", "JN76HD") });
        Assert.Equal(Locator.IaruKm("JN70FQ", "JN86AW") + Locator.IaruKm("JN70FQ", "JN76HD"), r.Score);
    }

    [Fact] public void Iac_Bonus_Once()
    {
        var e = new ScoringEngine(Def("IAC"), new StationInfo { Call = "IK8ABC", Locator = "JN70FQ" }, Cty);
        var r = e.Score(new[] { Q("IZ8AAA", "2", Mode.SSB, "59", "JN70DT"), Q("IZ8BBB", "2", Mode.SSB, "59", "JN70EE") });
        Assert.Equal(1000 + r.Points - 1000, r.Score); Assert.True(r.Points > 1000);
    }

    [Fact] public void Ari4080_ModePoints_And_Mults()
    {
        var e = new ScoringEngine(Def("ARI4080"), new StationInfo { Call = "IK8ABC", Section = "SA" }, Cty);
        var r = e.Score(new[] { Q("IK2ABC", "40", Mode.CW, "599", "MI"), Q("IK2ABC", "40", Mode.SSB, "59", "MI"), Q("IK2ABC", "40", Mode.RTTY, "599", "MI"), Q("IK2ABC", "40", Mode.CW, "599", "MI") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3 + 1 + 2, r.Points);
        Assert.Equal(3, r.Mults);
    }

    [Fact] public void Iaru_Hq_And_Zones()
    {
        var e = new ScoringEngine(Def("IARUHF"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] { Q("DL1ABC", "20", Mode.CW, "599", "28"), Q("DA0HQ", "20", Mode.CW, "599", "DARC"), Q("K3XYZ", "20", Mode.CW, "599", "8") });
        Assert.Equal(1 + 1 + 5, r.Points);
        Assert.Equal(3, r.Mults);
    }

    [Fact] public void Evaluate_Dupe_And_NewMult()
    {
        var e = new ScoringEngine(Def("CQWWCW"), new StationInfo { Call = "IK8ABC", Locator = "JN70FQ" }, Cty);
        var log = new List<Qso> { Q("DL1ABC", "20", Mode.CW, "599", "14") };
        e.Score(log);
        var ev = e.Evaluate(Q("DL1ABC", "20", Mode.CW, "599", "14"), log);
        Assert.True(ev.IsDupe);
        var ev2 = e.Evaluate(Q("OH2BH", "20", Mode.CW, "599", "15"), log);
        Assert.False(ev2.IsDupe); Assert.Contains(ev2.NewMults, m => m.Contains("15"));
        Assert.Equal("dupe", e.Evaluate(Q("DL1ABC", "20", Mode.CW), log).BandStatus["20"]);
        Assert.Equal("599 15", e.SentExchange(1, Mode.CW));
    }

    [Fact] public void All_Definitions_Load()
    {
        var all = ContestDefinition.LoadFolder(Path.Combine(Root, "data", "contests"));
        Assert.True(all.Count >= 40);
        foreach (var d in all) { var e = new ScoringEngine(d, new StationInfo { Call = "IK8ABC", Locator = "JN70FQ" }, Cty); e.Score(Array.Empty<Qso>()); }
    }

    /// <summary>La banda delle categorie è un codice Cabrillo (come AppServices.CategoryBands): «144» non verrebbe mai riconosciuto.</summary>
    [Fact] public void Bande_delle_categorie_in_codice_Cabrillo()
    {
        var ok = new HashSet<string> { "ALL", "160M", "80M", "40M", "20M", "15M", "10M", "6M", "4M", "2M", "222", "432", "902", "1.2G", "2.3G", "3.4G", "5.7G", "10G", "24G", "47G", "75G", "122G", "134G", "241G", "LIGHT", "VHF-3-BAND", "VHF-FM-ONLY" };
        var bad = ContestDefinition.LoadFolder(Path.Combine(Root, "data", "contests"))
            .SelectMany(d => (d.Rules?.Categories ?? new()).Where(c => !string.IsNullOrEmpty(c.Band) && !ok.Contains(c.Band!)).Select(c => $"{d.Id}:{c.Id}={c.Band}"))
            .ToList();
        Assert.True(bad.Count == 0, string.Join(", ", bad));
    }

    [Fact] public void AllAsian_NonAsian_Points_And_Wpx()
    {
        var e = new ScoringEngine(Def("AADXCW"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        var r = e.Score(new[] {
            Q("JA1ABC", "20", Mode.CW, "599", "45"), Q("JA1XYZ", "20", Mode.CW, "599", "60"), Q("JA1ABC", "160", Mode.CW, "599", "45"),
            Q("BY1AA", "80", Mode.CW, "599", "01"), Q("DL1ABC", "20", Mode.CW, "599", "50"), Q("JA1ABC", "20", Mode.CW, "599", "45") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(7, r.Points);   // 1 + 1 + 3 (160) + 2 (80) + 0 (non asiatico)
        Assert.Equal(3, r.Mults);    // JA1 su 20 e 160, BY1 su 80
        Assert.Equal(21, r.Score);
    }

    [Fact] public void AllAsian_Asian_Station()
    {
        var e = new ScoringEngine(Def("AADXSSB"), new StationInfo { Call = "JA1ABC" }, Cty);
        var r = e.Score(new[] {
            Q("JA2XYZ", "20", Mode.SSB, "59", "40"), Q("BY1AA", "20", Mode.SSB, "59", "30"), Q("DL1ABC", "20", Mode.SSB, "59", "50"),
            Q("K1ABC", "160", Mode.SSB, "59", "01"), Q("BY1AA", "10", Mode.SSB, "59", "30") });
        Assert.Equal(15, r.Points);  // 0 (stessa entità) + 1 + 3 + 9 + 2
        Assert.Equal(4, r.Mults);    // BY e DL su 20, K su 160, BY su 10
        Assert.Equal(60, r.Score);
    }

    [Fact] public void SpDxRtty_UaEw_Zero_And_Continents()
    {
        var e = new ScoringEngine(Def("SPDXRTTY"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        var r = e.Score(new[] {
            Q("SP5ABC", "20", Mode.RTTY, "599", "WA"), Q("IZ8AAA", "20", Mode.RTTY, "599", "001"), Q("UA3ABC", "20", Mode.RTTY, "599", "010"),
            Q("K1ABC", "20", Mode.RTTY, "599", "100"), Q("SP5ABC", "40", Mode.RTTY, "599", "WA"), Q("UA9ABC", "40", Mode.RTTY, "599", "020"),
            Q("EW1AA", "15", Mode.RTTY, "599", "030") });
        Assert.Equal(22, r.Points);    // 5 + 2 + 0 + 10 + 5 + 0 + 0
        Assert.Equal(6, r.Mults);      // SP+WA, I, K su 20; SP+WA su 40
        Assert.Equal(2, r.Continents); // EU, NA (UA9/EW a 0 punti non contano)
        Assert.Equal(22 * 6 * 2, r.Score);
    }

    [Fact] public void MexicoRtty_States_And_Points()
    {
        var e = new ScoringEngine(Def("MEXICORTTY"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        var r = e.Score(new[] {
            Q("XE1ABC", "20", Mode.RTTY, "599", "JAL"), Q("XE2ABC", "20", Mode.RTTY, "599", "JAL"), Q("IZ8AAA", "20", Mode.RTTY, "599", "001"),
            Q("DL1ABC", "20", Mode.RTTY, "599", "002"), Q("XE1ABC", "40", Mode.RTTY, "599", "JAL") });
        Assert.Equal(17, r.Points);   // 4 + 4 + 2 + 3 + 4
        Assert.Equal(6, r.Mults);     // XE+JAL, I, DL su 20; XE+JAL su 40
        Assert.Equal(102, r.Score);
    }

    static Qso At(Qso q, int day, int h, int m) { q.TimeUtc = new DateTime(2026, 12, day, h, m, 0, DateTimeKind.Utc); return q; }

    [Fact] public void NineA_Dx_Foreign_Station()
    {
        var e = new ScoringEngine(Def("9ADX"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        var r = e.Score(new[] {
            At(Q("9A1A", "40", Mode.CW, "599", "ZG"), 19, 14, 0), At(Q("9A1A", "40", Mode.SSB, "59", "ZG"), 19, 14, 5), At(Q("9A1A", "20", Mode.CW, "599", "ZG"), 19, 15, 0),
            At(Q("DL1ABC", "40", Mode.CW, "599", "28"), 19, 16, 0), At(Q("K1ABC", "20", Mode.CW, "599", "8"), 19, 17, 0),
            At(Q("S50ABC", "80", Mode.CW, "599", "28"), 19, 23, 30), At(Q("9A1A", "40", Mode.CW, "599", "ZG"), 20, 5, 0) });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(35, r.Points);   // 10 + 10 + 6 + 2 + 3 + (2 + 2 di notte)
        Assert.Equal(12, r.Mults);    // per banda e modo: 40CW ZG 9A DL z28; 40SSB ZG 9A; 20CW ZG 9A K z8; 80CW S5 z28
        Assert.Equal(420, r.Score);
        Assert.Equal("599 28", e.SentExchange(1, Mode.CW));   // RST + zona ITU
    }

    [Fact] public void NineA_Dx_Croatian_Station()
    {
        var e = new ScoringEngine(Def("9ADX"), new StationInfo { Call = "9A2L", Province = "VZ", Locator = "JN75" }, Cty);
        var r = e.Score(new[] {
            At(Q("9A5W", "20", Mode.CW, "599", "ZG"), 19, 14, 0), At(Q("RW3DY", "20", Mode.CW, "599", "29"), 19, 14, 1),
            At(Q("K1ABC", "80", Mode.CW, "599", "8"), 19, 22, 0), At(Q("JA1ABC", "40", Mode.CW, "599", "45"), 19, 21, 0),
            At(Q("DL1ABC", "80", Mode.CW, "599", "28"), 20, 4, 59), At(Q("DL2ABC", "80", Mode.CW, "599", "28"), 20, 5, 0) });
        Assert.Equal(1 + 2 + 10 + 8 + (4 + 2) + 4, r.Points);   // 9A 1, EU 2/4, fuori EU 10 (80) / 8 (40); 04:59 ancora di notte
        Assert.Equal("599 VZ", e.SentExchange(1, Mode.CW));
    }

    [Fact] public void Agcw_Vhf_Class_From_Power_And_Km()
    {
        var d = Def("AGCWVHF");
        Assert.Equal("599 001 A JO31XX", new ScoringEngine(d, new StationInfo { Call = "DL1ABC", Locator = "JO31XX", PowerW = 5 }, Cty).SentExchange(1, Mode.CW));
        Assert.Equal("599 001 B JO31XX", new ScoringEngine(d, new StationInfo { Call = "DL1ABC", Locator = "JO31XX", PowerW = 50 }, Cty).SentExchange(1, Mode.CW));
        var e = new ScoringEngine(d, new StationInfo { Call = "DL1ABC", Locator = "JO31XX", PowerW = 100 }, Cty);
        Assert.Equal("599 001 C JO31XX", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] { Q("DK1AA", "2", Mode.CW, "579", "001", "A", "JO40AA"), Q("DK1AA", "70cm", Mode.CW, "579", "002", "A", "JO40AA"), Q("DK1AA", "2", Mode.CW, "579", "003", "A", "JO40AA") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(2 * Locator.IaruKm("JO31XX", "JO40AA"), r.Score);
    }

    [Fact] public void Bartg_Sprint75_And_Psk63()
    {
        foreach (var (id, m) in new[] { ("BARTGSPRINT75", Mode.RTTY), ("BARTGPSK63", Mode.PSK) })
        {
            var e = new ScoringEngine(Def(id), new StationInfo { Call = "IK8ABC" }, Cty);
            var r = e.Score(new[] { Q("DL1ABC", "20", m, "001"), Q("DL1ABC", "40", m, "002"), Q("K1ABC", "20", m, "003"), Q("K2ABC", "20", m, "004"), Q("DL1ABC", "20", m, "005") });
            Assert.Equal(1, r.Dupes);
            Assert.Equal(4, r.Points);
            Assert.Equal(4, r.Mults);       // DL, paese W + aree W1 e W2, una sola volta nel contest
            Assert.Equal(2, r.Continents);  // EU, NA
            Assert.Equal(32, r.Score);
            Assert.Equal("001", e.SentExchange(1, m));
        }
    }

    /// <summary>SARTG e BARTG Sprint: "ogni paese DXCC, compreso il primo QSO con VK, VE, JA e W, più ogni area di
    /// chiamata VK, VE, JA, W": il paese conta anche per W/VE/JA/VK, e le aree solo per questi quattro (non ZL, ZS...).</summary>
    [Fact] public void Sartg_Bartg_Country_Plus_Call_Areas()
    {
        var e = new ScoringEngine(Def("SARTGRTTY"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("K1ABC", "20", Mode.RTTY, "599", "001"), Q("W1XYZ", "20", Mode.RTTY, "599", "002"), Q("K9ABC/1", "20", Mode.RTTY, "599", "003"),
            Q("N9ABC", "20", Mode.RTTY, "599", "004"), Q("ZL2ABC", "20", Mode.RTTY, "599", "005"), Q("ZL3ABC", "20", Mode.RTTY, "599", "006"),
            Q("K1ABC", "15", Mode.RTTY, "599", "007") });
        Assert.Equal(7 * 15, r.Points);
        Assert.Equal(6, r.Mults);   // 20 m: K, K1, K9, ZL (niente aree ZL); 15 m: K, K1
        var b = new ScoringEngine(Def("BARTGSPRINT"), new StationInfo { Call = "IK8ABC" }, Cty);
        r = b.Score(new[] { Q("JA1ABC", "20", Mode.RTTY, "001"), Q("JA2ABC", "15", Mode.RTTY, "002"), Q("DL1ABC", "20", Mode.RTTY, "003") });
        Assert.Equal(4, r.Mults);   // JA, JA1, JA2, DL
        Assert.Equal(3 * 4 * 2, r.Score);
    }

    /// <summary>IOTA: "EU031" e "EU-031" sono lo stesso riferimento (stesso moltiplicatore, e stessa isola per i punti).</summary>
    [Fact] public void Iota_Reference_Normalized()
    {
        Assert.Equal("EU-031", ScoringEngine.NormIota("eu031"));
        Assert.Equal("OC-001", ScoringEngine.NormIota("OC 1"));
        var e = new ScoringEngine(Def("IOTA"), new StationInfo { Call = "IK8ABC", IotaRef = "EU-031", IsIsland = true }, Cty);
        var r = e.Score(new[] {
            Q("IK8XYZ", "20", Mode.CW, "599", "001", "EU031"), Q("G4ABC", "20", Mode.CW, "599", "002", "EU-005"),
            Q("M0ABC", "20", Mode.CW, "599", "003", "EU005"), Q("DL1ABC", "20", Mode.CW, "599", "004") });
        Assert.Equal(5 + 15 + 15 + 5, r.Points);   // stessa isola 5, altra isola 15, continente 5
        Assert.Equal(2, r.Mults);                  // EU-031, EU-005
    }

    [Fact] public void Ure_EaRtty_And_KingOfSpain()
    {
        var ea = new ScoringEngine(Def("EARTTY"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        var r = ea.Score(new[] {
            Q("K1ABC", "20", Mode.RTTY, "599", "001"), Q("JA1ABC", "20", Mode.RTTY, "599", "002"),
            Q("EA3ABC", "20", Mode.RTTY, "599", "B"), Q("W1XYZ", "20", Mode.RTTY, "599", "003") });
        Assert.Equal(6, r.Points);    // 1 + 1 + 3 + 1
        Assert.Equal(6, r.Mults);     // K+K1, JA+JA1, EA+B
        Assert.Equal(36, r.Score);
        var k = new ScoringEngine(Def("KINGEACW"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        r = k.Score(new[] {
            Q("EA5ABC", "20", Mode.CW, "599", "V"), Q("EF0F", "20", Mode.CW, "599", "SMR"),
            Q("EA8ABC", "20", Mode.CW, "599", "GC"), Q("DL1ABC", "20", Mode.CW, "599", "012") });
        Assert.Equal(10, r.Points);   // 3 + 3 + 3 + 1
        Assert.Equal(6, r.Mults);     // EA+V, SMR, EA8+GC, DL
        Assert.Equal(60, r.Score);
    }
    [Fact] public void VoltaRtty_ZoneTable_CallAreas_ExtraMult()
    {
        var e = new ScoringEngine(Def("VOLTARTTY"), new StationInfo { Call = "IK2LOL" }, Cty);
        Assert.Equal("599 001 15", e.SentExchange(1, Mode.RTTY));
        var log = new List<Qso> {
            Q("M0CHK", "20", Mode.RTTY, "599", "117", "14"),     // tabella 15→14 = 3 (esempio del tracciato Cabrillo)
            Q("IK2XYZ", "20", Mode.RTTY, "599", "001", "15"),    // stesso paese: 0 punti, nessun moltiplicatore
            Q("IT9ABC", "20", Mode.RTTY, "599", "002", "15"),    // Sicilia è DXCC I: 0 punti
            Q("AA5AU", "10", Mode.RTTY, "599", "001", "4"),      // 15→4 = 21, ×2 fuori continente su 10 m
            Q("AA5AU", "15", Mode.RTTY, "599", "002", "4"),
            Q("AA5AU", "20", Mode.RTTY, "599", "003", "4"),
            Q("AA5AU", "40", Mode.RTTY, "599", "004", "4"),      // quarta banda: +1 moltiplicatore extra
            Q("DF4OR", "10", Mode.RTTY, "599", "001", "14"),     // Europa: niente doppio, niente extra
            Q("DF4OR", "15", Mode.RTTY, "599", "002", "14"),
            Q("DF4OR", "20", Mode.RTTY, "599", "003", "14"),
            Q("DF4OR", "40", Mode.RTTY, "599", "004", "14"),
            Q("W5XYZ", "80", Mode.RTTY, "599", "005", "4"),      // 21 ×2 su 80 m; K5 su 80, l'extra resta uno
        };
        var r = e.Score(log);
        Assert.Equal(new[] { 3, 0, 0, 42, 21, 21, 21, 3, 3, 3, 3, 42 }, log.Select(q => q.Points).ToArray());
        Assert.Equal(162, r.Points);
        Assert.Equal(11, r.Mults);                                   // G + K5×5 + 1 extra + DL×4
        Assert.Equal(1, r.MultsById["country+"]);
        Assert.Contains("Extra Paese/area K5", log[6].NewMults);
        Assert.DoesNotContain(log, q => q.NewMults.Any(m => m.EndsWith(" K") || m.EndsWith(" I")));   // W non conta come paese, I non vale
        Assert.Equal(10L * 162 * 11, r.Score);                       // QSO validi × punti × moltiplicatori
        Assert.Equal("10 × 162 × 11", r.Formula);

        // valutazione in inserimento: la quarta banda di AA5AU annuncia l'extra
        var ev = e.Evaluate(Q("AA5AU", "40", Mode.RTTY, "599", "009", "4"), log.Take(6).ToList());
        Assert.Contains("Paese/area K5", ev.NewMults);
        Assert.Contains("Extra Paese/area K5", ev.NewMults);

        // stazione W5: la propria area vale 0, le altre aree W sono paesi
        var k = new ScoringEngine(Def("VOLTARTTY"), new StationInfo { Call = "K5ZD", CqZone = 4 }, Cty);
        var kl = new List<Qso> { Q("W5AAA", "20", Mode.RTTY, "599", "001", "4"), Q("W1AW", "20", Mode.RTTY, "599", "002", "5"), Q("N1ABC/5", "20", Mode.RTTY, "599", "003", "4") };
        var kr = k.Score(kl);
        Assert.Equal(new[] { 0, 3, 0 }, kl.Select(q => q.Points).ToArray());   // 4→5 = 3; N1ABC/5 è in area 5
        Assert.Equal(1, kr.Mults);
        Assert.Equal(1L * 3 * 1, kr.Score);
    }

    [Fact] public void IaruR1_50e70MHz_Locatore4ConMM()
    {
        // VHF Handbook: a 50 e 70 MHz, QSO fuori dalla Regione 1 con locatore di 4 caratteri, si completa con MM
        foreach (var (id, band) in new[] { ("IARUR170", "4"), ("IARUR1VHF", "6"), ("IARUR1VHF", "4") })
        {
            var e = new ScoringEngine(Def(id), new StationInfo { Call = "IK8ABC", Locator = "JN70FQ" }, Cty);
            var r4 = e.Score(new[] { Q("W1AW", band, Mode.CW, "599", "001", "FN31") });
            var e6 = new ScoringEngine(Def(id), new StationInfo { Call = "IK8ABC", Locator = "JN70FQ" }, Cty);
            var r6 = e6.Score(new[] { Q("W1AW", band, Mode.CW, "599", "001", "FN31MM") });
            Assert.True(r4.Points > 6000, $"{id} {band}: {r4.Points}");
            Assert.Equal(r6.Points, r4.Points);
            Assert.Equal(band == "6", e.AllowsLocator4(band, "W1AW"));   // Handbook 11.01: di 4 caratteri solo a 50 MHz
        }
        var v = new ScoringEngine(Def("IARUR1VHF"), new StationInfo { Call = "IK8ABC", Locator = "JN70FQ" }, Cty);
        Assert.False(v.AllowsLocator4("2"));   // a 145 MHz il locatore resta di 6 caratteri
    }

    [Fact] public void Jarl_AreaDallUltimaCifraDelPrefisso()
    {
        // JARL WW RTTY: l'area è l'ultima cifra del prefisso: 7K1 = JA1, 8J20 = JA0, JA1RL/3 = JA3, VK/JA1YRL = VK0
        double M(params string[] calls)
        {
            var e = new ScoringEngine(Def("JARLRTTY"), new StationInfo { Call = "IK8ABC" }, Cty);
            return e.Score(calls.Select(c => Q(c, "20", Mode.RTTY, "599", "45")).ToArray()).Mults;
        }
        Assert.Equal(M("JA1XYZ"), M("JA1XYZ", "7K1ABC"));    // stessa area JA1
        Assert.Equal(M("JA1XYZ") + 1, M("JA1XYZ", "8J20A"));  // JA0, area nuova
        Assert.Equal(M("JA3XYZ"), M("JA3XYZ", "JA1RL/3"));
    }
}

