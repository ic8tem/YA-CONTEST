// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest della lista DXLog.net che mancavano (RDA, Russian WW MultiMode/Digital/PSK, CWT, Coppa Gagarin, NA SSB Sprint,
/// NCCC Sprint, REF 160 m, DARC Ostercontest e CW Ausbildungscontest, Triathlon DX): punti e moltiplicatori dai regolamenti ufficiali
/// (verificati il 2026-12-20), calcolati a mano dal punto di vista di IK8ABC e, dove le regole cambiano, della stazione di casa.</summary>
public class ScoringTests_DxlogMancanti
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    static readonly string[] Ids = { "RDAC", "RUSWWMM", "RUSWWDIGI", "RUSWWPSK", "CWT", "GAGARIN", "NASPRINTSSB", "NCCCSPRINT", "REF160", "DARCEASTER", "DARCCWA", "TRIATHLON" };

    [Fact] public void DxlogMancanti_DefinitionsComplete()
    {
        foreach (var id in Ids)
        {
            var d = Def(id);
            Assert.Equal(id, d.Id);
            Assert.False(string.IsNullOrWhiteSpace(d.Cabrillo), id);
            Assert.StartsWith("https://", d.RulesUrl);
            Assert.Contains("verificato sul regolamento ufficiale il 2026-12-20", d.RulesVersion);
            Assert.NotEmpty(d.Bands); Assert.NotEmpty(d.Modes); Assert.NotEmpty(d.Points); Assert.NotEmpty(d.Notes);
        }
    }

    [Fact] public void Rdac_ForeignAndRussian()
    {
        var e = new ScoringEngine(Def("RDAC"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("UA3ABC", "20", Mode.CW, "599", "MO05"), Q("RA9AA", "20", Mode.CW, "599", "CB02"), Q("UA2FZ", "40", Mode.CW, "599", "KA01"),
            Q("DL1ABC", "20", Mode.CW, "599", "005"),     // non russo: 0 punti
            Q("UA3ABC", "20", Mode.SSB, "59", "MO05"),     // altro modo: valido, RDA già preso
            Q("UA3ABC", "20", Mode.CW, "599", "MO05") });  // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(40, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(120, r.Score);

        var ru = new ScoringEngine(Def("RDAC"), new StationInfo { Call = "RA3AAA", Section = "TB02" }, Cty);
        Assert.Equal("599 TB02", ru.SentExchange(1, Mode.CW));
        var rr = ru.Score(new[] {
            Q("UA3XYZ", "20", Mode.CW, "599", "MO05"),   // Russia stesso continente 1
            Q("RA9AA", "20", Mode.CW, "599", "CB02"),    // Russia altro continente 2
            Q("DL1ABC", "20", Mode.CW, "599", "001"),    // altro paese stesso continente 3
            Q("K1AR", "20", Mode.CW, "599", "002"),      // altro continente 5
            Q("DL1ABC", "40", Mode.CW, "599", "003") }); // 3
        Assert.Equal(14, rr.Points);
        Assert.Equal(7, rr.Mults);   // RDA MO05 CB02 + DXCC 20: UA UA9 DL K, 40: DL
        Assert.Equal(98, rr.Score);
    }

    [Fact] public void RusWwMultiMode_PointsDoubledOnLowBands()
    {
        var e = new ScoringEngine(Def("RUSWWMM"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("I5ABC", "20", Mode.CW, "599", "012"),      // stesso paese 1
            Q("DL1ABC", "20", Mode.CW, "599", "005"),     // altro paese 3
            Q("RA3AAA", "40", Mode.CW, "599", "MO"),      // 3 × 2
            Q("K1AR", "20", Mode.SSB, "59", "100"),       // altro continente 5
            Q("DL1ABC", "20", Mode.RTTY, "599", "006"),   // altro modo 3
            Q("DL1ABC", "20", Mode.PSK, "599", "007"),    // PSK distinto da RTTY nei doppi: 3
            Q("DL1ABC", "20", Mode.CW, "599", "008") });  // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(21, r.Points);
        Assert.Equal(6, r.Mults);   // 20 CW: I DL; 40 CW: UA MO; 20 PH: K; 20 DIG: DL
        Assert.Equal(126, r.Score);
    }

    [Fact] public void RusWwDigital_QrpAndModes()
    {
        var e = new ScoringEngine(Def("RUSWWDIGI"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.RTTY));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.RTTY, "599", "001"), Q("DL1ABC", "20", Mode.PSK, "599", "002"),
            Q("F5ABC/QRP", "80", Mode.RTTY, "599", "003"),   // /QRP 5 × 2
            Q("RA3AAA", "20", Mode.RTTY, "599", "MO") });
        Assert.Equal(19, r.Points);
        Assert.Equal(4, r.Mults);   // 20 DIG: DL UA MO; 80 DIG: F
        Assert.Equal(76, r.Score);
    }

    [Fact] public void RusWwPsk_MultsPerBand()
    {
        var e = new ScoringEngine(Def("RUSWWPSK"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("DL1ABC", "40", Mode.PSK, "599", "001"),   // 3 × 2
            Q("RA9AA", "20", Mode.PSK, "599", "NS"),     // Russia asiatica: altro continente 5
            Q("I2ABC", "20", Mode.PSK, "599", "010") });  // 1
        Assert.Equal(12, r.Points);
        Assert.Equal(4, r.Mults);   // 20: UA9 NS I; 40: DL
        Assert.Equal(48, r.Score);
    }

    [Fact] public void Cwt_CallsignMultiplier()
    {
        var e = new ScoringEngine(Def("CWT"), new StationInfo { Call = "IK8ABC", Name = "MARIO" }, Cty);
        Assert.Equal("MARIO I", e.SentExchange(1, Mode.CW));
        var m = new ScoringEngine(Def("CWT"), new StationInfo { Call = "IK8ABC", Name = "MARIO", MemberNr = "1234" }, Cty);
        Assert.Equal("MARIO 1234", m.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K1AR", "20", Mode.CW, "JOHN", "CT"), Q("K1AR", "40", Mode.CW, "JOHN", "CT"),
            Q("DL1ABC", "20", Mode.CW, "HANS", "1500"), Q("K1AR", "20", Mode.CW, "JOHN", "CT") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(6, r.Score);
    }

    [Fact] public void Gagarin_BandAndModeFactors()
    {
        var e = new ScoringEngine(Def("GAGARIN"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 28", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("I5ABC", "20", Mode.CW, "599", "28"),      // stesso paese 2
            Q("DL1ABC", "40", Mode.CW, "599", "28"),     // 3 × 2
            Q("K1AR", "80", Mode.SSB, "59", "08"),       // 4 × 3 × 2
            Q("RT2C", "20", Mode.CW, "599", "CU"),       // stazione speciale, Russia europea 3
            Q("DL1ABC", "40", Mode.SSB, "59", "28") });  // altro modo: 3 × 2 × 2
        Assert.Equal(47, r.Points);
        Assert.Equal(4, r.Mults);   // ITU 20: 28; 40: 28; 80: 08; speciale CU 20 CW
        Assert.Equal(188, r.Score);
    }

    [Fact] public void NaSsbSprint_AndNcccSprint()
    {
        var e = new ScoringEngine(Def("NASPRINTSSB"), new StationInfo { Call = "IK8ABC", Name = "MARIO" }, Cty);
        Assert.Equal("001 MARIO DX", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("K1AR", "20", Mode.SSB, "12", "JOHN", "MA"), Q("K1AR", "40", Mode.SSB, "20", "JOHN", "MA"),
            Q("VE3XYZ", "80", Mode.SSB, "5", "BOB", "ON"), Q("DL1ABC", "20", Mode.SSB, "3", "HANS", "DX") });
        Assert.Equal(3, r.Points);
        Assert.Equal(2, r.Mults);   // una volta nel contest: MA ON
        Assert.Equal(6, r.Score);

        var n = new ScoringEngine(Def("NCCCSPRINT"), new StationInfo { Call = "IK8ABC", Name = "MARIO" }, Cty);
        Assert.Equal("001 MARIO DX", n.SentExchange(1, Mode.CW));
        var rn = n.Score(new[] {
            Q("K1AR", "20", Mode.CW, "12", "JOHN", "MA"), Q("K1AR", "40", Mode.CW, "20", "JOHN", "MA"),
            Q("VE3XYZ", "80", Mode.CW, "5", "BOB", "ON"), Q("DL1ABC", "20", Mode.CW, "3", "HANS", "DX") });
        Assert.Equal(3, rn.Points);
        Assert.Equal(3, rn.Mults);   // per banda: 20 MA, 40 MA, 80 ON
        Assert.Equal(9, rn.Score);
    }

    [Fact] public void Ref160_ForeignAndFrench()
    {
        var e = new ScoringEngine(Def("REF160"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("F5ABC", "160", Mode.CW, "599", "75"), Q("FM5AA", "160", Mode.CW, "599", "FM"),
            Q("DL1ABC", "160", Mode.CW, "599", "005"), Q("F6XYZ", "160", Mode.CW, "599", "75") });
        Assert.Equal(4, r.Points);   // 1 + 2 + 0 + 1
        Assert.Equal(2, r.Mults);    // 75, FM
        Assert.Equal(8, r.Score);

        var f = new ScoringEngine(Def("REF160"), new StationInfo { Call = "F5ABC", Province = "75" }, Cty);
        Assert.Equal("599 75", f.SentExchange(1, Mode.CW));
        var rf = f.Score(new[] {
            Q("F6XYZ", "160", Mode.CW, "599", "13"), Q("FM5AA", "160", Mode.CW, "599", "FM"),
            Q("DL1ABC", "160", Mode.CW, "599", "012"), Q("K1AR", "160", Mode.CW, "599", "5") });
        Assert.Equal(24, rf.Points);  // 6 + 15 + 1 + 2
        Assert.Equal(4, rf.Mults);    // 13, FM + DXCC DL, K
        Assert.Equal(96, rf.Score);
    }

    [Fact] public void DarcEaster_AndCwAusbildung()
    {
        var e = new ScoringEngine(Def("DARCEASTER"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DL1ABC", "80", Mode.CW, "599", "B36"), Q("DL2XYZ", "80", Mode.CW, "599", "NM"),
            Q("DL1ABC", "80", Mode.SSB, "59", "B36"), Q("I2ABC", "40", Mode.CW, "599", "005") });
        Assert.Equal(4, r.Points);
        Assert.Equal(6, r.Mults);   // 80 CW: B36 DL1 DL2; 80 PH: B36 DL1; 40 CW: I2
        Assert.Equal(24, r.Score);

        var a = new ScoringEngine(Def("DARCCWA"), new StationInfo { Call = "IK8ABC" }, Cty);
        var ra = a.Score(new[] {
            Q("DL1ABC", "80", Mode.CW, "599", "B36"), Q("DL2XYZ", "80", Mode.CW, "599", "NM"),
            Q("DL3AA", "80", Mode.CW, "599", "B36"), Q("DL1ABC", "80", Mode.CW, "599", "B36") });
        Assert.Equal(1, ra.Dupes);
        Assert.Equal(3, ra.Points);
        Assert.Equal(4, ra.Mults);  // DOK B36 + prefissi DL1 DL2 DL3
        Assert.Equal(12, ra.Score);
    }

    [Fact] public void Triathlon_GreekBonusAndStations()
    {
        var e = new ScoringEngine(Def("TRIATHLON"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("I5ABC", "20", Mode.CW, "599", "010"),     // stesso paese 1
            Q("DL1ABC", "20", Mode.CW, "599", "011"),    // stesso continente 2
            Q("SV1ABC", "20", Mode.CW, "599", "012"),    // 2 + 3 greco
            Q("SV9XYZ", "40", Mode.SSB, "59", "013"),    // Creta: 2 + 3
            Q("K1AR", "20", Mode.RTTY, "599", "014"),    // altro continente 3
            Q("DL1ABC", "20", Mode.SSB, "59", "015") }); // altro modo: 2
        Assert.Equal(18, r.Points);
        Assert.Equal(8, r.Mults);   // DXCC 20 CW: I DL SV; 40 PH: SV9; 20 DIG: K; 20 PH: DL + stazioni greche SV1ABC SV9XYZ
        Assert.Equal(144, r.Score);
    }
}
