// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>Modi non previsti, sigle equivalenti, zone e sigle HQ, QSO non ammessi, aree del SAC, anni con i numeri tagliati.</summary>
public class HfZoneScoringTests
{
    static readonly DateTime Start = new(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
    static ContestDefinition Def(string id) => SimWorld.Instance.Defs.First(d => d.File == id).Def;
    static ScoringEngine Engine(string id, string call = "IK8ABC") => new(Def(id), new StationInfo { Call = call }, SimWorld.Instance.Cty);
    int _min;
    Qso Q(string call, string band, Mode mode, params string[] rcvd) => new() { Call = call, Band = band, Mode = mode, RcvdExch = rcvd, TimeUtc = Start.AddMinutes(_min++) };

    // ------------------------------------------------------------------ modo non previsto
    [Fact]
    public void ModoNonPrevisto_ValeZero_ENonOccupaIlPosto()
    {
        var e = Engine("CQWWCW");
        var ssb = Q("DL1ABC", "20", Mode.SSB, "59", "14");
        var log = new List<Qso> { ssb };
        e.Score(log);
        foreach (var l in new[] { log, log.ToList() })   // con lo stato del motore e senza
        {
            var ev = e.Evaluate(Q("DL1ABC", "20", Mode.CW, "599", "14"), l);
            Assert.False(ev.IsDupe); Assert.Equal(2, ev.NewMults.Count); Assert.Equal("mult", ev.BandStatus["20"]); Assert.Empty(ev.RuleWarnings);
        }
        var cw = Q("DL1ABC", "20", Mode.CW, "599", "14");
        log.Add(cw);
        var r = e.ScoreAppended(log)!;
        var alone = Engine("CQWWCW").Score(new[] { Q("DL1ABC", "20", Mode.CW, "599", "14") });
        foreach (var x in new[] { r, e.Score(log) })
            Assert.Equal((alone.Score, alone.Points, alone.Mults, 2, 0), (x.Score, x.Points, x.Mults, x.Qsos, x.Dupes));
        Assert.Equal(0, ssb.Points); Assert.Empty(ssb.NewMults); Assert.Empty(e.MultValuesOf(ssb));
        Assert.Equal(1, cw.Points); Assert.Equal(2, cw.NewMults.Count);
    }

    [Fact]
    public void ModoNonPrevisto_AvvisoNellaRiga()
    {
        var e = Engine("CQWWCW");
        var log = new List<Qso> { Q("DL1ABC", "20", Mode.CW, "599", "14") };
        var ev = e.Evaluate(Q("DL1ABC", "20", Mode.SSB, "59", "14"), log);
        Assert.False(ev.IsDupe); Assert.Equal(0, ev.Points); Assert.Empty(ev.NewMults); Assert.Equal("", ev.BandStatus["40"]);
        Assert.Equal("SSB non previsto da questo contest: 0 punti", Assert.Single(ev.RuleWarnings));
        Assert.Contains(RiskyQsos.Find(e, new[] { Q("DL1ABC", "20", Mode.SSB, "59", "14") }, _ => true), x => x.ReasonText.Contains("SSB non previsto"));
    }

    [Theory]
    [InlineData("CQWWCW", "CW")]
    [InlineData("CQWWSSB", "SSB,FM,AM")]
    [InlineData("CQWWRTTY", "RTTY,DIGI")]
    [InlineData("OKFMCONTEST", "FM")]
    [InlineData("WWDIGI", "FT8,FT4,DIGI")]
    [InlineData("IAC", "CW,SSB,FM,AM,RTTY,PSK,FT8,FT4,DIGI,MSK144,JT6M,FSK441")]
    [InlineData("QP_TX", "CW,SSB,FM,AM,RTTY,PSK,FT8,FT4,DIGI,MSK144,JT6M,FSK441")]   // «digitale» è un modo solo
    [InlineData("FT8ACTIVITY", "RTTY,PSK,FT8,FT4,DIGI,MSK144,JT6M,FSK441")]   // a 23 cm qualsiasi modo digitale
    [InlineData("HELVETIA", "CW,SSB,FM,AM,RTTY,PSK,DIGI")]
    [InlineData("DX", "CW,SSB,FM,AM,RTTY,PSK,FT8,FT4,DIGI,MSK144,JT6M,FSK441")]
    [InlineData("DXPEDITION", "CW,SSB,FM,AM,RTTY,PSK,FT8,FT4,DIGI,MSK144,JT6M,FSK441")]
    public void ModiAmmessi(string id, string modes) =>
        Assert.Equal(modes.Split(',').OrderBy(x => x), Enum.GetValues<Mode>().Where(Def(id).AllowsMode).Select(m => m.ToString()).OrderBy(x => x));

    [Fact]
    public void ModiAmmessi_TuttiQuelliScrittiNelleDefinizioni()
    {
        foreach (var (_, d) in SimWorld.Instance.Defs.Select(x => (x.File, x.Def)))
            foreach (var m in d.Modes)
                Assert.True(d.AllowsMode(Enum.TryParse<Mode>(m == "PH" ? "SSB" : m, out var x) ? x : Mode.DIGI), $"{d.Id} {m}");
        Assert.True(new ContestDefinition().AllowsMode(Mode.FT8));   // senza elenco di modi
        Assert.True(new ContestDefinition { Id = "STATION", Modes = { "CW" } }.AllowsMode(Mode.FT8));   // log di stazione
    }

    // ------------------------------------------------------------------ sigle equivalenti
    [Theory]
    [InlineData("ARRLDXCW", Mode.CW, "NF")]
    [InlineData("ARRLDXSSB", Mode.SSB, "NF")]
    [InlineData("ARRLRTTY", Mode.RTTY, "NF")]
    [InlineData("ARRL10", Mode.CW, "NF")]
    [InlineData("RACWINTER", Mode.CW, "NL")]
    public void NfENl_UnMoltiplicatoreSolo(string id, Mode mode, string counted)
    {
        var e = Engine(id);
        var band = Def(id).Bands.Contains("20") ? "20" : "10";
        var log = new List<Qso> { Q("VO1AAA", band, mode, "599", "NL"), Q("VO1BBB", band, mode, "599", "NF"), Q("VO1CCC", band, mode, "599", "NL") };
        var mults = new Func<ScoreResult, int>(r => r.MultsById.Where(k => k.Key is "st" or "prov").Sum(k => k.Value));
        Assert.Equal(1, mults(e.Score(log)));
        Assert.EndsWith(" " + counted, log[0].NewMults.Last(m => m.EndsWith("NF") || m.EndsWith("NL")));
        Assert.Equal("NL", log[0].RcvdExch[1]);   // il log resta com'è scritto
        Assert.DoesNotContain(e.Evaluate(Q("VO1DDD", band, mode, "599", "NF"), log).NewMults, m => m.EndsWith("NF"));
        // la stessa stazione che manda prima NL e poi NF non è da rivedere
        var twice = new[] { Q("VO1AAA", band, mode, "599", "NL"), Q("VO1AAA", band == "20" ? "40" : "10", mode, "599", "NF") };
        Assert.DoesNotContain(RiskyQsos.Find(e, twice, _ => true), x => x.ReasonText.Contains("negli altri QSO"));
    }

    [Fact]
    public void SigleEquivalenti_StannoTutteNellElenco()
    {
        foreach (var f in SimWorld.Instance.Defs.SelectMany(d => d.Def.Rcvd.Values).SelectMany(l => l).Where(f => f.Same != null && !string.IsNullOrEmpty(f.List)))
            foreach (var (from, to) in f.Same!)
            {
                Assert.True(SimWorld.Instance.Lists.IsValid(f.List!, from) && SimWorld.Instance.Lists.IsValid(f.List!, to), $"{f.List} {from} {to}");
                Assert.Equal(to, f.Canonical(from)); Assert.Equal(to, f.Canonical(to));
            }
    }

    [Fact]
    public void SigleSeparate_RestanoSeparate()
    {
        var r = Engine("CQ160CW").Score(new[] { Q("VO1AAA", "160", Mode.CW, "599", "VO1"), Q("VO2BBB", "160", Mode.CW, "599", "VO2") });
        Assert.Equal(2, r.Mults);
        r = Engine("ARRLDXCW").Score(new[] { Q("VO1AAA", "20", Mode.CW, "599", "NL"), Q("VO2BBB", "20", Mode.CW, "599", "LB") });
        Assert.Equal(2, r.Mults);
    }

    // ------------------------------------------------------------------ IARU HF
    [Fact]
    public void Iaru_ZonaRicevuta()
    {
        var e = Engine("IARUHF");
        var log = new List<Qso>
        {
            Q("K3XYZ", "20", Mode.CW, "599", "8"), Q("K4XYZ", "20", Mode.CW, "599", "08"), Q("K1XYZ", "20", Mode.CW, "599", "T8"),   // una zona sola
            Q("K5XYZ", "20", Mode.CW, "599", "128"),                                                                    // zona che non esiste
        };
        var r = e.Score(log);
        Assert.Equal(1, r.Mults);
        Assert.Equal("Zona ITU 8", Assert.Single(log[0].NewMults));
        Assert.Equal(20, r.Points);
        // i punti dalla zona ricevuta: una stazione tedesca che manda 27 non è nella mia zona (28), una francese che manda 28 sì
        log = new List<Qso> { Q("DL1ABC", "20", Mode.CW, "599", "27"), Q("F5ABC", "20", Mode.CW, "599", "28") };
        e.Score(log);
        Assert.Equal((3, 1), (log[0].Points, log[1].Points));
        // campo ancora vuoto: la zona proposta è quella di cty.dat
        Assert.Contains("Zona ITU 18", e.Evaluate(Q("SM5ABC", "20", Mode.CW, "599", ""), log).NewMults);
    }

    [Fact]
    public void Iaru_SigleHq()
    {
        var log = new List<Qso> { Q("DA0HQ", "20", Mode.CW, "599", "DARC"), Q("DL1AC", "20", Mode.CW, "599", "AC"), Q("G3R", "20", Mode.CW, "599", "R1"), Q("NU1AW", "20", Mode.CW, "599", "R2"), Q("K1HQ", "20", Mode.CW, "599", "R3"), Q("PA0HQ", "20", Mode.CW, "599", "NATO") };
        var r = Engine("IARUHF").Score(log);
        Assert.Equal((6, 6, 0), (r.Points, r.MultsById["hq"], r.MultsById.GetValueOrDefault("zone")));
        var f = Engine("IARUHF").FieldsFor("DA0HQ");
        foreach (var (line, v) in new[] { ("TU 5NN DARC", "DARC"), ("599 R1 R1", "R1"), ("DL1ABC 599 28", "28"), ("599 08", "08") })
            Assert.Equal(v, ExchangeLineParser.Parse(line, f).Values[1]);
        Assert.Null(ExchangeLineParser.Parse("599 128", f).Values[1]);
    }

    [Fact]
    public void Iaru_ZonaDiversaDaQuellaAttesa()
    {
        var risky = RiskyQsos.Find(Engine("IARUHF"), new[] { Q("DL1ABC", "20", Mode.CW, "599", "27"), Q("DL2ABC", "20", Mode.CW, "599", "28"), Q("DA0HQ", "20", Mode.CW, "599", "DARC"), Q("UA4ABC", "20", Mode.CW, "599", "30") }, _ => true);
        Assert.Equal("zona ITU 27, attesa 28 (cty.dat)", Assert.Single(risky).ReasonText);
    }

    // ------------------------------------------------------------------ QSO non ammessi
    [Fact]
    public void Euhfc_SoloFraEuropei_EAnniConINumeriTagliati()
    {
        var log = new List<Qso> { Q("K1ABC", "20", Mode.CW, "599", "77"), Q("DL1ABC", "20", Mode.CW, "599", "T5"), Q("DL2ABC", "20", Mode.CW, "599", "05"), Q("DL3ABC", "20", Mode.CW, "599", "5"), Q("DL4ABC", "20", Mode.CW, "599", "TT"), Q("DL5ABC", "20", Mode.CW, "599", "00") };
        var r = Engine("EUHFC").Score(log);
        Assert.Equal((5, 2), (r.Points, r.Mults));
        Assert.Equal(0, log[0].Points); Assert.Empty(log[0].NewMults);
        Assert.Equal("Anno 05", Assert.Single(log[1].NewMults)); Assert.Equal("T5", log[1].RcvdExch[1]);
        Assert.Equal(0, Engine("EUHFC", "K1AR").Score(new[] { Q("DL1ABC", "20", Mode.CW, "599", "05") }).Score);
    }

    [Fact]
    public void Ari4080_EsteroZeroPunti()
    {
        var log = new List<Qso> { Q("DL1ABC", "40", Mode.CW, "599", "MI"), Q("IK2ABC", "40", Mode.CW, "599", "MI"), Q("IT9ABC", "40", Mode.RTTY, "599", "PA"), Q("IS0ABC", "40", Mode.SSB, "59", "CA"), Q("IK3ABC", "40", Mode.DIGI, "599", "VE") };
        var r = Engine("ARI4080").Score(log);
        Assert.Equal(new[] { 0, 3, 2, 1, 2 }, log.Select(q => q.Points));
        Assert.Empty(log[0].NewMults); Assert.Equal(4, r.Mults);
    }

    // ------------------------------------------------------------------ aree di chiamata
    [Theory]
    [InlineData("SM3ABC", "SM3")]
    [InlineData("SM100A", "SM1")]
    [InlineData("7S3A", "SM3")]
    [InlineData("8S3A", "SM3")]
    [InlineData("SK3W", "SM3")]
    [InlineData("SM3ABC/5", "SM5")]
    [InlineData("SM3/DL1ABC", "SM3")]
    [InlineData("SM/DL1ABC", "SM0")]
    [InlineData("8S/DL1ABC", "SM0")]
    [InlineData("5P5A", "OZ5")]
    [InlineData("OZ25ABC", "OZ2")]
    [InlineData("LA/G3XYZ", "LA0")]
    [InlineData("OH2BH", "OH2")]
    public void Sac_PrimaCifraDelPrefisso(string call, string area)
    {
        var q = Q(call, "20", Mode.CW, "599", "001");
        Engine("SACCW").Score(new[] { q });
        Assert.Equal("Area scandinava " + area, Assert.Single(q.NewMults));
    }

    [Theory]
    [InlineData("JARLRTTY", "7K1ABC", "JA1")]
    [InlineData("JARLRTTY", "8J20XYZ", "JA0")]   // qui vale l'ultima cifra
    [InlineData("JARLRTTY", "JA1RL/3", "JA3")]
    [InlineData("SARTGNY", "7S3A", "SM3")]
    public void AltriContest_AreaComePrima(string id, string call, string area)
    {
        var q = Q(call, "40", Mode.RTTY, "599", "30", "X");
        Engine(id).Score(new[] { q });
        Assert.Contains(q.NewMults, m => m.EndsWith(" " + area));
    }
}
