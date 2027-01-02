// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest digitali, RTTY e russi/CSI: EA PSK63, EU PSK DX, UBA PSK63, WW Digi, IG-RY, Makrothen, SARTG New Year,
/// JARL WW RTTY, RAEM, CQ-M, AGB, Open Ukraine RTTY (regolamenti letti il 2026-12-20).</summary>
public class ScoringTests_Digi
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static Qso QT(string hhmm, string call, string band, Mode m, params string[] x) =>
        new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = new DateTime(2027, 1, 1, int.Parse(hhmm[..2]), int.Parse(hhmm[2..]), 0, DateTimeKind.Utc) };
    static int _t;
    static StationInfo Me() => new() { Call = "IK8ABC", Locator = "JN70DS", CqZone = 15, ItuZone = 28 };

    [Fact] public void EaPsk63_DxStation()
    {
        var e = new ScoringEngine(Def("EAPSK63"), Me(), Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.PSK));
        var r = e.Score(new[] {
            Q("EA1ABC", "20", Mode.PSK, "599", "M"), Q("EA8XYZ", "20", Mode.PSK, "599", "GC"), Q("K1AR", "20", Mode.PSK, "599", "001"),
            Q("DL1ABC", "20", Mode.PSK, "599", "002"), Q("EA4URE", "40", Mode.PSK, "599", "HQ"), Q("EA1ABC", "20", Mode.PSK, "599", "M") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3 + 3 + 1 + 1 + 3, r.Points);
        Assert.Equal(7 + 2, r.Mults);   // 20: EA M EA8 GC K K1 DL; 40: EA HQ
        Assert.Equal(99, r.Score);
    }

    [Fact] public void EuPsk_EuropeanAndDxStation()
    {
        var me = Me(); me.Section = "ITCANA";
        var e = new ScoringEngine(Def("EUPSKDX"), me, Cty);
        Assert.Equal("599 ITCANA", e.SentExchange(1, Mode.PSK));
        var r = e.Score(new[] {
            Q("I2ABC", "20", Mode.PSK, "599", "ITLOMI"), Q("DL1ABC", "20", Mode.PSK, "599", "DEBYMU"), Q("K1AR", "20", Mode.PSK, "599", "001"),
            Q("DL2XYZ", "40", Mode.PSK, "599", "DEBYMU"), Q("W1AW/MM", "40", Mode.PSK, "599", "002") });
        Assert.Equal(1 + 2 + 3 + 2 + 3, r.Points);
        Assert.Equal(5 + 2, r.Mults);
        Assert.Equal(77, r.Score);
        var dx = new ScoringEngine(Def("EUPSKDX"), new StationInfo { Call = "K1AR" }, Cty);
        Assert.Equal("599 001", dx.SentExchange(1, Mode.PSK));
        var r2 = dx.Score(new[] { Q("DL1ABC", "20", Mode.PSK, "599", "DEBYMU"), Q("K2XYZ", "20", Mode.PSK, "599", "001"),
            Q("VE3ABC", "20", Mode.PSK, "599", "002"), Q("JA1ABC", "20", Mode.PSK, "599", "003") });
        Assert.Equal(5 + 1 + 2 + 3, r2.Points);
    }

    [Fact] public void UbaPsk63_PrefixesAndSections()
    {
        var e = new ScoringEngine(Def("UBAPSK63"), Me(), Cty);
        var r = e.Score(new[] {
            Q("ON4ABC", "20", Mode.PSK, "599", "ACC"), Q("ON5XYZ", "20", Mode.PSK, "599", "XXX"), Q("DL1ABC", "20", Mode.PSK, "599", "001"),
            Q("UA3ABC", "20", Mode.PSK, "599", "002"), Q("ON4ABC", "40", Mode.PSK, "599", "ACC") });
        Assert.Equal(4, r.Points);   // Russia 0
        Assert.Equal(4 + 2, r.Mults); // 20: ON4 ACC ON5 DL1; 40: ON4 ACC
        Assert.Equal(24, r.Score);
    }

    [Fact] public void WwDigi_DistanceStepsAndGridFields()
    {
        var e = new ScoringEngine(Def("WWDIGI"), Me(), Cty);
        Assert.Equal("JN70", e.SentExchange(1, Mode.FT8));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.FT8, "JO62"),   // 1343 km: 1
            Q("K1AR", "20", Mode.FT4, "FN42"),     // 6834 km: 3
            Q("W1AW", "20", Mode.FT8, "FN31"),     // 7033 km: 3
            Q("K1AR", "20", Mode.FT8, "FN42"),     // doppio: una volta per banda, FT4 o FT8
            Q("JA1ABC", "40", Mode.FT8, "PM95") }); // 9811 km: 4
        Assert.Equal(1, r.Dupes);
        Assert.Equal(11, r.Points);
        Assert.Equal(3, r.Mults);   // 20: JO FN; 40: PM
        Assert.Equal(33, r.Score);
    }

    [Fact] public void IgRy_LicenceYears()
    {
        var me = Me(); me.MemberNr = "1985";
        var e = new ScoringEngine(Def("IGRYRTTY"), me, Cty);
        Assert.Equal("599 1985", e.SentExchange(1, Mode.RTTY));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.RTTY, "599", "1975"), Q("K1AR", "20", Mode.RTTY, "599", "1960"), Q("I2ABC", "20", Mode.RTTY, "599", "1975"),
            Q("I2ABC", "40", Mode.RTTY, "599", "1975"), Q("DL1ABC", "20", Mode.RTTY, "599", "1975") });
        Assert.Equal(4, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(12, r.Score);
    }

    [Fact] public void Makrothen_KmBandFactorSameSquare()
    {
        var e = new ScoringEngine(Def("MAKROTHEN"), Me(), Cty);
        Assert.Equal("JN70", e.SentExchange(1, Mode.RTTY));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.RTTY, "JO62"),  // 1344 km
            Q("I2ABC", "40", Mode.RTTY, "JN45"),   // 740 × 1,5 = 1110
            Q("IK8XYZ", "80", Mode.RTTY, "JN70"),  // stesso quadrato: 100 senza fattore
            Q("G3ABC", "80", Mode.RTTY, "IO91"),   // 1733 × 2 = 3466
            Q("DL1ABC", "20", Mode.RTTY, "JO62") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(6020, r.Score);
        // esempio del regolamento: CM87–EL49 = 3084 km, 40 m 4626, 80 m 6168
        var w = new ScoringEngine(Def("MAKROTHEN"), new StationInfo { Call = "K6TU", Locator = "CM87" }, Cty);
        var r2 = w.Score(new[] { Q("W4ABC", "20", Mode.RTTY, "EL49"), Q("W4ABC", "40", Mode.RTTY, "EL49"), Q("W4ABC", "80", Mode.RTTY, "EL49") });
        Assert.Equal(3084 + 4626 + 6168, r2.Score);
    }

    [Fact] public void SartgNewYear_ScandinavianAreas()
    {
        var me = Me(); me.Name = "MARIO";
        var e = new ScoringEngine(Def("SARTGNY"), me, Cty);
        Assert.Equal("599 001 MARIO", e.SentExchange(1, Mode.RTTY));
        var r = e.Score(new[] {
            Q("SM3ABC", "80", Mode.RTTY, "599", "001", "JAN"), Q("SK3XYZ", "80", Mode.RTTY, "599", "002", "OLA"),
            Q("SM5ABC", "80", Mode.RTTY, "599", "003", "PER"), Q("LA1ABC", "80", Mode.RTTY, "599", "004", "ARNE"),
            Q("DL1ABC", "80", Mode.RTTY, "599", "005", "HANS"), Q("OZ1ABC", "40", Mode.RTTY, "599", "006", "SOREN"),
            Q("DL1ABC", "40", Mode.RTTY, "599", "007", "HANS") });
        Assert.Equal(7, r.Points);
        Assert.Equal(4 + 2, r.Mults);   // 80: SM3 SM5 LA1 DL; 40: OZ1 DL
        Assert.Equal(42, r.Score);
    }

    [Fact] public void JarlRtty_EntitiesAndCallAreas()
    {
        var me = Me(); me.MemberNr = "45";
        var e = new ScoringEngine(Def("JARLRTTY"), me, Cty);
        Assert.Equal("599 45", e.SentExchange(1, Mode.RTTY));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.RTTY, "599", "50"), Q("I2ABC", "20", Mode.RTTY, "599", "60"), Q("K1AR", "20", Mode.RTTY, "599", "01"),
            Q("W6ABC", "20", Mode.RTTY, "599", "40"), Q("JA1ABC", "20", Mode.RTTY, "599", "70"), Q("7K1ABC", "15", Mode.RTTY, "599", "30"),
            Q("K1AR", "20", Mode.RTTY, "599", "01") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(2 + 2 + 3 + 3 + 3 + 3, r.Points);
        Assert.Equal(5 + 1, r.Mults);   // 20: DL I K1 K6 JA1; 15: JA1
        Assert.Equal(96, r.Score);
    }

    [Fact] public void Raem_CoordinatePoints()
    {
        var e = new ScoringEngine(Def("RAEM"), Me(), Cty);
        Assert.Equal("001 41N14O", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("UA9ABC", "20", Mode.CW, "001", "57N85O"),   // 50 + 16 + 71
            Q("RAEM", "40", Mode.CW, "002", "69N33O"),     // 50 + 28 + 19 + 100 polare + 300 RAEM
            Q("K1AR", "20", Mode.CW, "003", "42N71W"),     // 50 + 1 + 85
            Q("ZL2XYZ", "20", Mode.CW, "001", "40S175E") }); // 50 + 81 + 161
        Assert.Equal(137 + 497 + 136 + 292, r.Score);
    }

    [Fact] public void CqM_EurasiaOneContinent()
    {
        var e = new ScoringEngine(Def("CQM"), Me(), Cty);
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.CW, "599", "001"), Q("UA9ABC", "20", Mode.CW, "599", "002"), Q("JA1ABC", "20", Mode.SSB, "59", "003"),
            Q("K1AR", "20", Mode.CW, "599", "004"), Q("DL1ABC", "20", Mode.SSB, "59", "005"), Q("DL1ABC", "40", Mode.CW, "599", "006") });
        Assert.Equal(0, r.Dupes);
        Assert.Equal(13, r.Points);   // Europa–Asia 2, Nord America 3
        Assert.Equal(4 + 1, r.Mults);
        Assert.Equal(65, r.Score);
    }

    [Fact] public void Agb_FifteenMinutePeriods()
    {
        var e = new ScoringEngine(Def("AGBNYSB"), Me(), Cty);
        var r = e.Score(new[] {
            QT("0001", "EU1AA", "80", Mode.CW, "599", "001", "060"), QT("0002", "EU1AA", "80", Mode.SSB, "59", "002", "060"),
            QT("0005", "EU1AA", "80", Mode.CW, "599", "003", "060"), QT("0016", "EU1AA", "80", Mode.CW, "599", "004", "060"),
            QT("0020", "DL1ABC", "80", Mode.CW, "599", "012"), QT("0021", "K1AR", "80", Mode.CW, "599", "033") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(5 + 5 + 5 + 1 + 3, r.Points);
        Assert.Equal(4, r.Mults);   // socio 060, EU, DL, K
        Assert.Equal(76, r.Score);
    }

    /// <summary>FT8 e FT4: QSO senza numero, 1 punto anche fuori continente, nessun moltiplicatore; ogni modo digitale è un QSO a parte.</summary>
    [Theory]
    [InlineData("AGBNYSB", "80")]
    [InlineData("AGBNEMIGA", "40")]
    [InlineData("AGBPARTY", "40")]
    public void Agb_Ft8OnePointNoMult(string id, string band)
    {
        var e = new ScoringEngine(Def(id), Me(), Cty);
        var r = e.Score(new[] {
            QT("0001", "DL1ABC", band, Mode.CW, "599", "012"), QT("0002", "K1AR", band, Mode.FT8), QT("0003", "K1AR", band, Mode.FT4),
            QT("0004", "DL1ABC", band, Mode.RTTY, "599", "013"), QT("0005", "K1AR", band, Mode.FT8) });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(1 + 1 + 1 + 1, r.Points);
        Assert.Equal(1, r.Mults);   // DL, una volta
    }

    [Fact] public void UkraineRtty_ToursAndRegionBonus()
    {
        var me = Me(); me.Province = "ZP";
        var e = new ScoringEngine(Def("OPENUKRRTTY"), me, Cty);
        Assert.Equal("ZP 001", e.SentExchange(1, Mode.RTTY));
        var r = e.Score(new[] {
            QT("1705", "UT1ABC", "80", Mode.RTTY, "PO", "001"), QT("1710", "UR5XYZ", "80", Mode.RTTY, "PO", "002"),
            QT("1729", "UT1ABC", "80", Mode.RTTY, "PO", "003"), QT("1720", "UT1ABC", "40", Mode.RTTY, "PO", "004"),
            QT("1730", "UT1ABC", "80", Mode.RTTY, "PO", "010") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(8, r.Points);
        Assert.Equal(8 + 3 * 5, r.Score);   // regione PO nuova su 80 e su 40, e di nuovo su 80 nel secondo turno
    }
}
