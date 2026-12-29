// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest QRP e di club mancanti (QRP ARCI, PODXS Ø7Ø, SMIRK, Wake-Up! QRP Sprint, WIPOTA, SBMS 2,3 GHz e su):
/// punti e moltiplicatori dai regolamenti ufficiali (verificati il 2026-12-20), calcolati a mano.</summary>
public class ScoringTests_QrpClubMancanti
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static Qso QT(string call, string band, string hhmm, params string[] x) =>
        new() { Call = call, Band = band, Mode = Mode.CW, RcvdExch = x, TimeUtc = new DateTime(2027, 3, 6, int.Parse(hhmm[..2]), int.Parse(hhmm[2..]), 0, DateTimeKind.Utc) };
    static int _t;

    static readonly string[] Arci = { "QRPARCISPRING", "QRPARCIFALL", "QRPARCIHOOTOWL", "QRPARCISUMMERHB", "QRPARCIHOLIDAYHB" };
    static readonly string[] Ids = { "QRPARCISPRING", "QRPARCIFALL", "QRPARCIHOOTOWL", "QRPARCISUMMERHB", "QRPARCIHOLIDAYHB", "QRPARCITOPBAND",
        "PODXS160", "PODXS40", "PODXS80", "PODXSPSKFEST", "PODXSSTPAT", "PODXSTDW", "PODXSTRIPLE", "PODXSVALENTINE",
        "SMIRK", "WAKEUPQRP", "WIPOTA", "SBMS2G" };

    [Fact] public void QrpClubMancanti_DefinitionsComplete()
    {
        foreach (var id in Ids)
        {
            var d = Def(id);
            Assert.Equal(id, d.Id);
            Assert.False(string.IsNullOrWhiteSpace(d.Cabrillo), id);
            Assert.StartsWith("http", d.RulesUrl);
            Assert.Contains("verificato sul regolamento ufficiale il 2026-12-20", d.RulesVersion);
            Assert.NotEmpty(d.Bands); Assert.NotEmpty(d.Modes);
            Assert.True(d.Points.Count > 0 || d.Distance != null, id);
            Assert.False(string.IsNullOrWhiteSpace(d.Notes), id);
        }
    }

    [Fact] public void QrpArci_MemberContinentAndPowerMultiplier()
    {
        foreach (var id in Arci)
        {
            // IK8ABC non socio, 5 W: manda la potenza; ×7
            var e = new ScoringEngine(Def(id), new StationInfo { Call = "IK8ABC", Section = "I", PowerW = 5 }, Cty);
            Assert.Equal("599 I 5", e.SentExchange(1, Mode.CW));
            var r = e.Score(new[] {
                Q("K1AR", "20", Mode.CW, "599", "MA", "1234"),    // socio: 5, MA
                Q("K1AR", "40", Mode.CW, "599", "MA", "1234"),    // altra banda: 5, MA già contato
                Q("VE3XYZ", "20", Mode.CW, "599", "ON", "5W"),    // non socio, altro continente: 4, ON
                Q("DL1ABC", "20", Mode.CW, "599", "DL", "5W"),    // non socio, stesso continente: 2, DL
                Q("OK1ABC", "20", Mode.CW, "599", "OK", "2001"),  // socio: 5, OK
                Q("DL1ABC", "20", Mode.CW, "599", "DL", "5W") }); // doppio
            Assert.Equal(1, r.Dupes);
            Assert.Equal(21, r.Points);
            Assert.Equal(4, r.Mults);
            Assert.Equal(21 * 4 * 7, r.Score);
        }
        // K1ABC socio 777, 100 W: ×1; KH6 è OC (altro continente) ma HI è uno stato
        var w = new ScoringEngine(Def("QRPARCIFALL"), new StationInfo { Call = "K1ABC", Section = "CT", MemberNr = "777", PowerW = 100 }, Cty);
        Assert.Equal("599 CT 777", w.SentExchange(1, Mode.CW));
        var rw = w.Score(new[] { Q("W1AW", "20", Mode.CW, "599", "CT", "5W"), Q("IK8ABC", "20", Mode.CW, "599", "I", "5W"), Q("KH6LC", "20", Mode.CW, "599", "HI", "100W") });
        Assert.Equal(2 + 4 + 4, rw.Points); Assert.Equal(3, rw.Mults); Assert.Equal(30, rw.Score);
    }

    [Fact] public void QrpArci_TopBandMixedModeMults()
    {
        var e = new ScoringEngine(Def("QRPARCITOPBAND"), new StationInfo { Call = "IK8ABC", Section = "I", PowerW = 5 }, Cty);
        var r = e.Score(new[] {
            Q("K1AR", "160", Mode.CW, "599", "MA", "1234"), Q("K1AR", "160", Mode.SSB, "59", "MA", "1234"),   // CW e SSB: due QSO, MA per modo
            Q("DL1ABC", "160", Mode.CW, "599", "DL", "5W"), Q("K1AR", "160", Mode.CW, "599", "MA", "1234") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(12, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(12 * 3 * 7, r.Score);
    }

    [Fact] public void Podxs_SpcFirstUsAndVeCountTwice()
    {
        foreach (var (id, band) in new[] { ("PODXS160", "160"), ("PODXS40", "40"), ("PODXS80", "80"), ("PODXSPSKFEST", "20"), ("PODXSSTPAT", "20") })
        {
            var e = new ScoringEngine(Def(id), new StationInfo { Call = "IK8ABC", Section = "I" }, Cty);
            Assert.Equal("I", e.SentExchange(1, Mode.PSK));
            var r = e.Score(new[] {
                Q("K1AR", band, Mode.PSK, "MA"), Q("VE3XYZ", band, Mode.PSK, "ON"), Q("K1ZZ", band, Mode.PSK, "MA"),
                Q("DL1ABC", band, Mode.PSK, "DL"), Q("IK2XYZ", band, Mode.PSK, "I"), Q("K1AR", band, Mode.PSK, "MA") });
            Assert.Equal(1, r.Dupes);
            Assert.Equal(5, r.Points);
            Assert.Equal(6, r.Mults);   // MA+K, ON+VE, DL, I
            Assert.Equal(30, r.Score);
        }
    }

    [Fact] public void Podxs_TriplePlayBandPoints()
    {
        var e = new ScoringEngine(Def("PODXSTRIPLE"), new StationInfo { Call = "K1ABC", Section = "CT" }, Cty);
        Assert.Equal("CT", e.SentExchange(1, Mode.PSK));
        var r = e.Score(new[] {
            Q("K1AR", "160", Mode.PSK, "MA"), Q("VE3XYZ", "80", Mode.PSK, "ON"), Q("DL1ABC", "40", Mode.PSK, "DL"),
            Q("K1AR", "80", Mode.PSK, "MA"), Q("K1AR", "160", Mode.PSK, "MA") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3 + 2 + 1 + 2, r.Points);
        Assert.Equal(5, r.Mults);
        Assert.Equal(40, r.Score);
    }

    [Fact] public void Podxs_ValentineYlDoublePoints()
    {
        var yl = new ScoringEngine(Def("PODXSVALENTINE"), new StationInfo { Call = "IK8ABC", Section = "I", MemberNr = "YL" }, Cty);
        Assert.Equal("YL I", yl.SentExchange(1, Mode.PSK));
        var om = new ScoringEngine(Def("PODXSVALENTINE"), new StationInfo { Call = "IK8ABC", Section = "I" }, Cty);
        Assert.Equal("OM I", om.SentExchange(1, Mode.PSK));
        var r = om.Score(new[] {
            Q("K1AR", "40", Mode.PSK, "OM", "MA"), Q("W1YL", "40", Mode.PSK, "YL", "CT"),
            Q("DL1ABC", "40", Mode.PSK, "YL", "DL"), Q("K1AR", "80", Mode.PSK, "OM", "MA") });
        Assert.Equal(1 + 2 + 2 + 1, r.Points);
        Assert.Equal(4, r.Mults);   // MA, K, CT, DL
        Assert.Equal(24, r.Score);
    }

    [Fact] public void Podxs_TdwClubNumbersAndBonusStations()
    {
        var e = new ScoringEngine(Def("PODXSTDW"), new StationInfo { Call = "IK8ABC", MemberNr = "1234" }, Cty);
        Assert.Equal("1234", e.SentExchange(1, Mode.PSK));
        var r = e.Score(new[] {
            Q("W3HF", "20", Mode.PSK, "25"), Q("W3HF", "40", Mode.PSK, "25"),   // stazione bonus su due bande: +100 +100
            Q("K1AR", "20", Mode.PSK, "0000"), Q("DL1ABC", "20", Mode.PSK, "0000"),
            Q("N8TCP", "15", Mode.PSK, "2693") });
        Assert.Equal(5, r.Points);
        Assert.Equal(3, r.Mults);   // 25, 0000, 2693
        Assert.Equal(300, r.Bonus);
        Assert.Equal(5 * 3 + 300, r.Score);
    }

    [Fact] public void Smirk_MembersAndGridsOncePerMode()
    {
        var e = new ScoringEngine(Def("SMIRK"), new StationInfo { Call = "IK8ABC", Locator = "JN70FQ" }, Cty);
        Assert.Equal("JN70", e.SentExchange(1, Mode.CW));
        var w = new ScoringEngine(Def("SMIRK"), new StationInfo { Call = "K1ABC", Locator = "FN31PR", MemberNr = "4567" }, Cty);
        Assert.Equal("FN31 4567", w.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("K1AR", "6", Mode.CW, "FN42", "1234"), Q("K1AR", "6", Mode.SSB, "FN42", "1234"), Q("K1AR", "6", Mode.CW, "FN42", "1234"),
            Q("DL1ABC", "6", Mode.FT8, "JO40"), Q("EA8AA", "6", Mode.FT8, "IL18"), Q("DL1ABC", "6", Mode.SSB, "JO40") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(2 + 2 + 1 + 1 + 1, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(21, r.Score);
    }

    [Fact] public void WakeUp_KmTimesStationsPerBandAndHalfHourPeriods()
    {
        var e = new ScoringEngine(Def("WAKEUPQRP"), new StationInfo { Call = "IK8ABC", Locator = "JN70FQ", PowerW = 5 }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        int km = (int)Math.Round(Locator.Km("JN70FQ", "KO59FU"), MidpointRounding.AwayFromZero);
        var r = e.Score(new[] {
            QT("UA1AFT", "40", "0605", "599", "001", "QRP", "KO59FU"),
            QT("UA1AFT", "40", "0610", "599", "002", "XYZ", "KO59FU"),   // stesso periodo, stessa banda: doppio
            QT("UA1AFT", "40", "0635", "599", "005", "ABC", "KO59FU"),   // periodo nuovo: valido, nessun molt. nuovo
            QT("UA1AFT", "20", "0640", "599", "006", "DEF", "KO59FU"),   // altra banda: molt. nuovo
            QT("RA1M", "20", "0645", "599", "010", "GHI") });            // senza locatore: 0 km, ma molt.
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3 * km, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(3L * km * 3, r.Score);
    }

    [Fact] public void Wipota_ParksAndOncePerExactMode()
    {
        var e = new ScoringEngine(Def("WIPOTA"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("W9AV", "20", Mode.SSB, "US-5579"), Q("W9AV", "20", Mode.AM, "US-5579"), Q("W9AV", "20", Mode.SSB, "US-5579"),
            Q("K1AR", "20", Mode.FT8, ""), Q("K1AR", "20", Mode.FT4, ""), Q("N9EEE", "40", Mode.CW, "US4343"),
            Q("W1ABC", "40", Mode.CW, "US-0001") });   // parco del Maine: non vale come moltiplicatore
        Assert.Equal(1, r.Dupes);
        Assert.Equal(6, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(12, r.Score);
    }

    [Fact] public void Sbms_RulesExampleAndEuropeZero()
    {
        // esempio del regolamento (6.6): N6TEB DM13co lavora WA6CGR DM04ms ("170 km") su 2,3, 3,4, 5,7, 10 e 24 GHz:
        // 5 × 100 + 4 × km + 3 × km = 1690 con 170 km; tra i centri dei locatori a 6 caratteri sono 168 km → 1676
        var e = new ScoringEngine(Def("SBMS2G"), new StationInfo { Call = "N6TEB", Locator = "DM13CO" }, Cty);
        Assert.Equal("DM13CO", e.SentExchange(1, Mode.CW));
        int km = (int)Math.Round(Locator.Km("DM13CO", "DM04MS"), MidpointRounding.AwayFromZero);
        Assert.InRange(km, 167, 171);
        var r = e.Score(new[] { "13cm", "9cm", "6cm", "3cm", "1.2cm" }.Select(b => Q("WA6CGR", b, Mode.CW, "DM04MS")).ToArray());
        Assert.Equal(500 + 4 * km + 3 * km, r.Score);
        var it = new ScoringEngine(Def("SBMS2G"), new StationInfo { Call = "IK8ABC", Locator = "JN70FQ" }, Cty);
        Assert.Equal(0, it.Score(new[] { Q("IK8XYZ", "3cm", Mode.CW, "JN70GQ") }).Score);
    }
}
