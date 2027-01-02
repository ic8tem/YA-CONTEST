// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Europa occidentale, settentrionale e meridionale + VHF: PACC, PACCdigi, SAC, Portugal Day, TRC, Marconi Memorial,
/// Marconi Club Loano, UFT QRP, EA-QRP, EUCW 160m, UK/EI DX, Holyland, IARU R1 70 MHz (regolamenti letti il 2026-12-20).</summary>
public class ScoringTests_Ovest
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static Qso At(string utc, string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.Parse(utc, null, System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal) };
    static int _t;

    [Fact] public void Pacc_ForeignAndDutch()
    {
        var e = new ScoringEngine(Def("PACC"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("PA3ABC", "20", Mode.CW, "599", "NH"), Q("PA3ABC", "20", Mode.SSB, "59", "NH"),   // stessa banda, altro modo: valido e nuovo molt.
            Q("PD1XYZ", "20", Mode.CW, "599", "ZH"), Q("DL1ABC", "20", Mode.CW, "599", "001"), // non PA: 0 punti
            Q("PA3ABC", "20", Mode.CW, "599", "NH") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(9, r.Score);

        var pa = new ScoringEngine(Def("PACC"), new StationInfo { Call = "PA1ABC", Province = "NH" }, Cty);
        Assert.Equal("599 NH", pa.SentExchange(1, Mode.CW));
        var r2 = pa.Score(new[] {
            Q("K5ZD", "20", Mode.CW, "599", "001"), Q("K1AR", "20", Mode.CW, "599", "002"), Q("DL1ABC", "20", Mode.CW, "599", "003"),
            Q("PA3XYZ", "20", Mode.CW, "599", "ZH"), Q("W5XX", "20", Mode.CW, "599", "004") });
        Assert.Equal(5, r2.Points);
        Assert.Equal(4, r2.Mults);   // K5 K1 DL PA (W5XX = K5)
        Assert.Equal(20, r2.Score);
    }

    [Fact] public void PaccDigi_RttyAndFtSeparateMults()
    {
        var e = new ScoringEngine(Def("PACCDIGI"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("PA3ABC", "20", Mode.RTTY, "599", "NH"), Q("PA3ABC", "20", Mode.FT8, "599", "NH"), Q("DL1ABC", "20", Mode.FT8, "599", "012") });
        Assert.Equal(3 + 3 + 1, r.Points);
        Assert.Equal(2, r.Mults);   // NH in RTTY + NH in FT
        Assert.Equal(14, r.Score);
    }

    [Fact] public void Sac_NonScandinavianAndScandinavian()
    {
        var e = new ScoringEngine(Def("SACCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("SM5ABC", "20", Mode.CW, "599", "001"), Q("SA5XYZ", "20", Mode.CW, "599", "002"),   // stessa area SM5
            Q("OH2BH", "40", Mode.CW, "599", "003"), Q("DL1ABC", "20", Mode.CW, "599", "004") }); // non scandinavo: 0
        Assert.Equal(3, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(6, r.Score);

        var sm = new ScoringEngine(Def("SACCW"), new StationInfo { Call = "SM5ABC" }, Cty);
        var r2 = sm.Score(new[] { Q("DL1ABC", "20", Mode.CW, "599", "001"), Q("K1AR", "20", Mode.CW, "599", "002"), Q("OH2BH", "20", Mode.CW, "599", "003") });
        Assert.Equal(2 + 3 + 0, r2.Points);
        Assert.Equal(2, r2.Mults);
        Assert.Equal(10, r2.Score);

        var k = new ScoringEngine(Def("SACSSB"), new StationInfo { Call = "K1AR" }, Cty);
        var r3 = k.Score(new[] { Q("SM5ABC", "40", Mode.SSB, "59", "001"), Q("SM5ABC", "20", Mode.SSB, "59", "002") });
        Assert.Equal(3 + 1, r3.Points);   // extraeuropeo: 3 punti su 80/40
        Assert.Equal(8, r3.Score);
    }

    [Fact] public void PortugalDay_DxSide()
    {
        var e = new ScoringEngine(Def("PORTUGALDAY"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("CT1ABC", "20", Mode.CW, "599", "LX"), Q("CT1ABC", "20", Mode.SSB, "59", "LX"),   // altro modo: punti sì, molt. no
            Q("DL1ABC", "20", Mode.CW, "599", "005"), Q("K1AR", "20", Mode.CW, "599", "006"), Q("CU2ABC", "40", Mode.CW, "599", "PD") });
        Assert.Equal(10 + 10 + 1 + 2 + 10, r.Points);
        Assert.Equal(5 + 1 + 1 + 1 + 5 + 1, r.Mults);   // LX(5) CT DL K PD(5) CU
        Assert.Equal(33 * 14, r.Score);
    }

    /// <summary>I due log d'esempio di portugaldaycontest.rep.pt/scoring.php, riga per riga.</summary>
    [Fact] public void PortugalDay_EsempiUfficiali()
    {
        var ct = new ScoringEngine(Def("PORTUGALDAY"), new StationInfo { Call = "CT1XX" }, Cty).Score(new[] {
            Q("CT4NH", "20", Mode.SSB, "59", "LX"), Q("CT4NH", "20", Mode.CW, "599", "LX"),
            Q("CT1EGW", "20", Mode.SSB, "59", "LX"), Q("CT1EGW", "20", Mode.CW, "599", "LX"),
            Q("CT1CJJ", "20", Mode.SSB, "59", "AV"), Q("CT1CJJ", "20", Mode.CW, "599", "AV"),
            Q("CT3DL", "20", Mode.SSB, "59", "FU"), Q("CT3DL", "20", Mode.CW, "599", "FU"),
            Q("CU2CE", "20", Mode.SSB, "59", "PD"), Q("CU2CE", "20", Mode.CW, "599", "PD"),
            Q("DF1AA", "20", Mode.SSB, "59", "001"), Q("DF1AA", "20", Mode.CW, "599", "002"),
            Q("DF1AA", "15", Mode.SSB, "59", "003"), Q("DF1AA", "15", Mode.CW, "599", "004"),
            Q("JA5AQC", "15", Mode.SSB, "59", "001"), Q("JA5AQC", "15", Mode.CW, "599", "002"),
            Q("W1AW", "15", Mode.SSB, "59", "001"), Q("W1AW", "15", Mode.CW, "599", "002") });
        Assert.Equal((62, 27), (ct.Points, ct.Mults));   // con gli altri continenti 2 punti anche per i portoghesi
        Assert.Equal(1674, ct.Score);

        var dx = new ScoringEngine(Def("PORTUGALDAY"), new StationInfo { Call = "DF1AA" }, Cty).Score(new[] {
            Q("CT4NH", "20", Mode.SSB, "59", "LX"), Q("CT4NH", "20", Mode.CW, "599", "LX"),
            Q("CT1EGW", "20", Mode.SSB, "59", "LX"), Q("CT1EGW", "20", Mode.CW, "599", "LX"),
            Q("CT1CJJ", "20", Mode.SSB, "59", "AV"), Q("CT1CJJ", "20", Mode.CW, "599", "AV"),
            Q("CT3DL", "20", Mode.SSB, "59", "FU"), Q("CT3DL", "20", Mode.CW, "599", "FU"),
            Q("CU2CE", "20", Mode.SSB, "59", "PD"), Q("CU2CE", "20", Mode.CW, "599", "PD"),
            Q("DF1AB", "20", Mode.SSB, "59", "001"), Q("DF1AB", "20", Mode.CW, "599", "002"),
            Q("DF1AB", "15", Mode.SSB, "59", "003"), Q("DF1AB", "15", Mode.CW, "599", "004"),
            Q("JA5AQC", "20", Mode.SSB, "59", "001"), Q("JA5AQC", "20", Mode.CW, "599", "002"),
            Q("W1AW", "20", Mode.SSB, "59", "001"), Q("W1AW", "20", Mode.CW, "599", "002") });
        Assert.Equal((112, 27), (dx.Points, dx.Mults));
        Assert.Equal(3024, dx.Score);
    }

    /// <summary>OK-OM DX SSB, regolamento 2026: tabelle dei punti 6.1–6.3, QSO con la Russia (anche la Terra di Francesco Giuseppe) annullati.</summary>
    [Fact] public void OkOmSsb_DueLati_ERussiAnnullati()
    {
        var log = new[] { Q("OK1ABC", "20", Mode.SSB, "59", "APB"), Q("OM3XYZ", "20", Mode.SSB, "59", "BAA"), Q("DL1ABC", "20", Mode.SSB, "59", "001"), Q("K1AR", "20", Mode.SSB, "59", "002"),
            Q("DL1ABC/MM", "40", Mode.SSB, "59", "003"), Q("UA3ABC", "20", Mode.SSB, "59", "004"), Q("RI1FJ", "20", Mode.SSB, "59", "005"), Q("DL1ABC", "20", Mode.SSB, "59", "006") };
        var it = new ScoringEngine(Def("OKOMDXSSB"), new StationInfo { Call = "IK8ABC" }, Cty).Score(log);
        Assert.Equal((10 + 10 + 3 + 5 + 5, 2 + 4, 1), (it.Points, it.Mults, it.Dupes));   // APB BAA; OK OM DL K
        var ok = new ScoringEngine(Def("OKOMDXSSB"), new StationInfo { Call = "OK2XYZ" }, Cty).Score(log);
        Assert.Equal((2 + 3 + 3 + 5 + 5, 2 + 4), (ok.Points, ok.Mults));
    }

    [Fact] public void Trc_NonMemberAndMember()
    {
        var e = new ScoringEngine(Def("TRCDX"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("LZ1QZ", "20", Mode.CW, "599", "001"), Q("LZ3ZZ", "20", Mode.CW, "599", "001TRC"),
            Q("K1AAA", "20", Mode.CW, "599", "001"), Q("K1AAA", "20", Mode.SSB, "59", "002") });
        Assert.Equal(1 + 10 + 2 + 2, r.Points);
        Assert.Equal(4, r.Mults);   // LZ CW, DXCC TRC LZ CW, K CW, K PH
        Assert.Equal(60, r.Score);

        var m = new ScoringEngine(Def("TRCDXTRC"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001 TRC", m.SentExchange(1, Mode.CW));
        var r2 = m.Score(new[] { Q("LZ3ZZ", "20", Mode.CW, "599", "001TRC"), Q("K1AAA", "20", Mode.CW, "599", "001") });
        Assert.Equal(1 + 2, r2.Points);
        Assert.Equal(9, r2.Score);

        var d = new ScoringEngine(Def("TRCDIGI"), new StationInfo { Call = "IK8ABC" }, Cty).Score(new[] { Q("LZ3ZZ", "20", Mode.RTTY, "599", "005TRC"), Q("DL1ABC", "40", Mode.RTTY, "599", "001") });
        Assert.Equal(11 * 3, d.Score);
        var dm = new ScoringEngine(Def("TRCDIGITRC"), new StationInfo { Call = "IK8ABC" }, Cty).Score(new[] { Q("LZ3ZZ", "20", Mode.RTTY, "599", "005TRC"), Q("DL1ABC", "40", Mode.RTTY, "599", "001") });
        Assert.Equal(2 * 3, dm.Score);
    }

    [Fact] public void MarconiVhf_A1Contest_nell_elenco_ma_non_nel_log()
    {
        var d = Def("MARCONIVHF");
        Assert.Equal("Marconi Memorial Contest VHF 144 MHz CW (A1 Contest)", d.ListName);
        Assert.Equal("Marconi Memorial Contest VHF 144 MHz CW", d.Name);   // TName del log EDI
        Assert.Equal(Def("MARCONIHF").Name, Def("MARCONIHF").ListName);
    }

    [Fact] public void MarconiMemorial_CqwwCountriesPerBand()
    {
        var e = new ScoringEngine(Def("MARCONIHF"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] { Q("DL1ABC", "20", Mode.CW, "599", "001"), Q("IT9ABC", "20", Mode.CW, "599", "002"), Q("DL2XYZ", "20", Mode.CW, "599", "003"), Q("DL1ABC", "40", Mode.CW, "599", "004") });
        Assert.Equal(4, r.Points);
        Assert.Equal(3, r.Mults);   // DL e IT9 (paese CQ WW) su 20, DL su 40
        Assert.Equal(12, r.Score);
    }

    [Fact] public void MarconiClubLoano_MembersFivePoints()
    {
        var e = new ScoringEngine(Def("MCQPD"), new StationInfo { Call = "IK8ABC", MemberNr = "MC123" }, Cty);
        Assert.Equal("599 MC123", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] { Q("IK1QBT", "20", Mode.CW, "599", "MC260"), Q("IU1XXX", "20", Mode.CW, "599", "001"), Q("IK1QBT", "40", Mode.CW, "599", "MC260") });
        Assert.Equal(11, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(22, r.Score);

        var s = new ScoringEngine(Def("MCSLOWCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 007", s.SentExchange(7, Mode.CW));
        Assert.Equal(6 * 1, s.Score(new[] { Q("IK1QBT", "80", Mode.CW, "599", "MC260"), Q("IU1XXX", "80", Mode.CW, "599", "001") }).Score);
    }

    [Fact] public void UftQrp_QrpStation()
    {
        var e = new ScoringEngine(Def("UFTQRP"), new StationInfo { Call = "IK8ABC/QRP", MemberNr = "123" }, Cty);
        Assert.Equal("599 QRP 123", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("F6CEL", "20", Mode.CW, "599", "QRO", "12"), Q("F5AKL", "20", Mode.CW, "599", "QRP", "661"), Q("DL6MK", "20", Mode.CW, "599", "QRP", "NM"),
            Q("F8UFT", "40", Mode.CW, "599", "QRO", "1"), Q("K1AR", "20", Mode.CW, "599", "QRP", "NM") });   // altro continente × 2
        Assert.Equal(5 + 10 + 10 + 20 + 20, r.Points);
        Assert.Equal(3, r.Mults);   // F6CEL F5AKL su 20, F8UFT su 40
        Assert.Equal(195, r.Score);
    }

    [Fact] public void EaQrp_CategoriesAndMembers()
    {
        var e = new ScoringEngine(Def("EAQRP"), new StationInfo { Call = "IK8ABC", MemberNr = "BM" }, Cty);
        Assert.Equal("599 BM", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("I2ABC", "20", Mode.CW, "599", "B"), Q("EA3ABC", "20", Mode.CW, "599", "BM"), Q("K1AR", "20", Mode.CW, "599", "A"),
            Q("EA5XYZ", "40", Mode.CW, "599", "C"), Q("DL1ABC", "40", Mode.CW, "599", "DM") });
        Assert.Equal(1 + 2 + 5 + 10 + 5, r.Points);
        Assert.Equal(7, r.Mults);   // 20: I, EA3ABC, EA, K; 40: EA, DL1ABC, DL
        Assert.Equal(23 * 7, r.Score);
    }

    [Fact] public void Eucw160_ClubsPerDay()
    {
        var e = new ScoringEngine(Def("EUCW160"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            At("2027-01-02 20:10", "I2ABC", "160", Mode.CW, "599", "MARIO", "INORC", "12"),
            At("2027-01-02 20:20", "DL1ABC", "160", Mode.CW, "599", "ED", "AGCW", "1"),
            At("2027-01-02 20:30", "F8UFT", "160", Mode.CW, "599", "JO", "UFT", "1"),
            At("2027-01-02 20:40", "K1AR", "160", Mode.CW, "599", "BOB", "NM"),
            At("2027-01-03 04:10", "G4ABC", "160", Mode.CW, "599", "JOHN", "FOC", "100"),
            At("2027-01-03 04:20", "I2ABC", "160", Mode.CW, "599", "MARIO", "INORC", "12") });   // domenica: per il programma è un doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(1 + 2 + 10 + 5 + 2, r.Points);
        Assert.Equal(4, r.Mults);   // sabato INORC AGCW UFT (NM no), domenica FOC
        Assert.Equal(80, r.Score);
    }

    [Fact] public void UkeiDx_EuropeanAndUkStation()
    {
        var e = new ScoringEngine(Def("UKEIDXCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001 --", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("G3ABC", "40", Mode.CW, "599", "001", "AB"), Q("DL1ABC", "40", Mode.CW, "599", "002"), Q("K1AR", "20", Mode.CW, "599", "003"),
            Q("EI7CC", "20", Mode.CW, "599", "004", "DU"), Q("I2XYZ", "20", Mode.CW, "599", "005") });
        Assert.Equal(4 + 2 + 2 + 2 + 1, r.Points);
        Assert.Equal(5, r.Mults);
        Assert.Equal(55, r.Score);

        var g = new ScoringEngine(Def("UKEIDXSSB"), new StationInfo { Call = "G3XYZ", Section = "OX" }, Cty);
        Assert.Equal("59 001 OX", g.SentExchange(1, Mode.SSB));
        var r2 = g.Score(new[] {
            At("2026-10-31 13:38", "ON4SS", "20", Mode.SSB, "59", "018"),
            At("2026-10-31 13:41", "GM4SID", "20", Mode.SSB, "59", "130", "AB"),
            At("2026-11-01 02:00", "W3LPL", "40", Mode.SSB, "59", "036") });   // 01:00-04:59: doppio
        Assert.Equal(2 + 2 + 16, r2.Points);
        Assert.Equal(3, r2.Mults);   // ON, distretto AB, K
        Assert.Equal(60, r2.Score);
    }

    [Fact] public void Holyland_regolamento_2027()
    {
        var r = new ScoringEngine(Def("HOLYLAND"), new StationInfo { Call = "IK8ABC" }, Cty)
            .Score(new[] { Q("4X1AB", "20", Mode.CW, "599", "H15"), Q("DL1ABC", "20", Mode.CW, "599", "001") });
        Assert.Equal((8 + 2) * (1 + 2), r.Score);   // Area H15 + paesi 4X e DL
        Assert.DoesNotContain("DA VERIFICARE", Def("HOLYLAND").RulesVersion);
    }

    [Fact] public void Iaru70_KilometresPlusOne()
    {
        var d = Def("IARUR170");
        Assert.Equal(new[] { "4" }, d.Bands);
        var e = new ScoringEngine(d, new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        Assert.Equal("599 001 JN70DS", e.SentExchange(1, Mode.CW));
        // JN70DT è 2,5' più a nord: 0,041667° × 111,2 = 4,63 km → 4 + 1 = 5; stesso quadratino → 0 + 1 = 1
        var r = e.Score(new[] { Q("IK8XYZ", "4", Mode.CW, "599", "001", "JN70DT"), Q("IK8ZZZ", "4", Mode.SSB, "59", "002", "JN70DS") });
        Assert.Equal(6, r.Score);
    }
}
