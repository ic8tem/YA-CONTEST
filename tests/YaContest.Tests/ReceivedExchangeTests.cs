// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.LogCheck;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>Progressivi per banda secondo la categoria (CQ WPX), zone mai ricevute, zona ITU del Gagarin, sigle equivalenti nel confronto fra log.</summary>
public class ReceivedExchangeTests
{
    static ContestDefinition Def(string id) => SimWorld.Instance.Defs.First(d => d.File == id).Def;
    static ScoringEngine Engine(string id, string call = "IK8ABC") => new(Def(id), new StationInfo { Call = call, CqZone = 15, ItuZone = 28 }, SimWorld.Instance.Cty);
    static int _n;
    static Qso Q(string call, string band, params string[] rx) => new() { Call = call, Band = band, Mode = Mode.CW, TimeUtc = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc).AddSeconds(++_n), RcvdExch = rx };

    // ------------------------------------------------------------------ progressivo per categoria
    [Theory]
    [InlineData("SINGLE-OP ALL HIGH NON-ASSISTED", false)]
    [InlineData("MULTI-OP ONE ALL HIGH", false)]
    [InlineData("MULTI-OP ALL HIGH", false)]            // trasmettitori non scelti: numerazione unica
    [InlineData("MULTI-OP TWO ALL HIGH", true)]
    [InlineData("MULTI-OP UNLIMITED ALL HIGH", true)]
    [InlineData("MULTI-OP DISTRIBUTED ALL HIGH", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void CqWpx_ProgressivoPerBandaSoloM2EMM(string? category, bool perBand)
    {
        foreach (var id in new[] { "CQWPXCW", "CQWPXSSB", "CQWPXRTTY" }) Assert.Equal(perBand, Def(id).IsSerialPerBandIn(category));
        Assert.False(Def("CQWPXCW").IsSerialPerBand);
        Assert.True(Def("IARUR1VHF").IsSerialPerBandIn(category));      // dove lo dice il contest la categoria non cambia niente
        Assert.False(Def("CQWWCW").IsSerialPerBandIn(category));
        var log = new[] { new Qso { Band = "20", SentNr = 7 }, new Qso { Band = "40", SentNr = 2 } };
        Assert.Equal(perBand ? 3 : 8, SerialNumbers.Next(Def("CQWPXCW"), log, "40", category));
        Assert.Equal(8, SerialNumbers.Next(Def("CQWPXCW"), log, "40"));
    }

    [Fact]
    public void ProgressivoPerBanda_OgniCategoriaDelRegolamento()
    {
        static string Cabrillo(CategoryRule c) => string.Join(" ", new[] { c.Operator, c.Transmitter, c.Band, c.Power, c.Mode, c.Station, c.Assisted }.Where(x => !string.IsNullOrEmpty(x)).Select(x => x!.Split('|')[0]));
        var with = SimWorld.Instance.Defs.Where(d => d.Def.Rules?.Categories.Any(c => c.SerialPerBand != null) == true).ToList();
        Assert.Equal(new[] { "ARIDX", "CQWPXCW", "CQWPXRTTY", "CQWPXSSB", "OKOMDXCW", "OKOMDXSSB", "RDXC", "TRANSTASMAN" }, with.Select(d => d.File).OrderBy(x => x, StringComparer.Ordinal));
        foreach (var (file, d) in with.Select(x => (x.File, x.Def)))
            foreach (var c in d.Rules!.Categories.Where(c => c.Operator is "SINGLE-OP" or "MULTI-OP" && string.IsNullOrEmpty(c.Overlay)))
                Assert.True((c.SerialPerBand == true) == d.IsSerialPerBandIn(Cabrillo(c)), $"{file} {c.Id}: {Cabrillo(c)}");
    }

    [Fact]
    public void CqWpx_LaSessioneSegueLaCategoriaDelLog()
    {
        var f = Path.Combine(Path.GetTempPath(), "yac_wpx_" + Guid.NewGuid().ToString("N") + ".yalog");
        try
        {
            ContestSession.Create(f, "CQWPXCW", new ContestHeader { Category = "MULTI-OP TWO ALL HIGH" });
            var s = new ContestSession(Def("CQWPXCW"), new StationInfo { Call = "IK8ABC" }, SimWorld.Instance.Cty, f);
            Assert.True(s.SerialPerBand);
            var q = Q("K1ABC", "20", "599", "12"); q.SentNr = s.NextSerial("20"); s.Add(q);
            Assert.Equal((2, 1), (s.NextSerial("20"), s.NextSerial("40")));
        }
        finally { File.Delete(f); }
    }

    [Fact]
    public void CqWpx_ProgressiviRicevutiDaUnMM_NonSonoErrori()
    {
        var a = Q("K3LR", "20", "599", "900"); var b = Q("K3LR", "40", "599", "12"); var c = Q("K3LR", "20", "599", "850");
        b.TimeUtc = a.TimeUtc.AddMinutes(10); c.TimeUtc = a.TimeUtc.AddMinutes(20);
        bool Warned(params Qso[] log) => RulesChecker.Check(Engine("CQWPXCW"), log, "SINGLE-OP ALL HIGH").Any(m => m.Contains("progressivi ricevuti"));
        Assert.False(Warned(a, b));
        Assert.True(Warned(a, b, c));
    }

    // ------------------------------------------------------------------ Gagarin
    [Fact]
    public void Gagarin_ZonaItuUnaSola_ESigleSpeciali()
    {
        var e = Engine("GAGARIN");
        var log = new[] { Q("K1AR", "80", "599", "08"), Q("K1BB", "80", "599", "8"), Q("RT2C", "80", "599", "CU"), Q("DL1ABC", "80", "599", "128") };
        var r = e.Score(log);
        Assert.Equal(new[] { 1, 1 }, new[] { r.MultsById["itu"], r.MultsById["special"] });
        Assert.Equal("Zona ITU 8", Assert.Single(log[0].NewMults));
        Assert.Equal("08", log[0].RcvdExch[1]);
    }

    // ------------------------------------------------------------------ confronto fra log
    [Theory]
    [InlineData("NF", "NL", QsoVerdict.Good)]
    [InlineData("NL", "NF", QsoVerdict.Good)]
    [InlineData("ON", "NL", QsoVerdict.BadExchange)]
    [InlineData("LB", "NL", QsoVerdict.BadExchange)]        // nell'ARRL DX Labrador è un'altra voce
    public void ConfrontoLog_SigleEquivalenti(string written, string sent, QsoVerdict want)
    {
        static StationLog L(string call, string q) => LogFolder.FromCabrillo($"START-OF-LOG: 3.0\nCONTEST: ARRL-DX-CW\nCALLSIGN: {call}\n{q}END-OF-LOG:\n");
        var a = L("IC8TEM", $"QSO: 14025 CW 2026-02-21 0001 IC8TEM 599 100 VO1AA 599 {written}\n");
        var b = L("VO1AA", $"QSO: 14025 CW 2026-02-21 0001 VO1AA 599 {sent} IC8TEM 599 100\n");
        var r = CrossCheck.Run(Def("ARRLDXCW"), SimWorld.Instance.Cty, new[] { a, b });
        Assert.Equal(want, r.Single(x => x.Log.Call == "IC8TEM").Qsos.Single().Verdict);
    }

    // ------------------------------------------------------------------ zona mai ricevuta
    [Theory]
    [InlineData("")]
    [InlineData("1?")]
    public void ZonaNonRicevuta_NienteMoltiplicatore_PuntiUguali(string zone)
    {
        var e = Engine("CQWWCW");
        var q = Q("K1ABC", "20", "599", zone);
        var r = e.Score(new[] { q });
        Assert.Equal(3, q.Points); Assert.Equal(1, r.Mults);                 // resta il paese
        Assert.DoesNotContain(e.MultValuesOf(q), m => m.Id == "zone");
        var next = e.Evaluate(Q("K2ABC", "20", "599", "5"), new[] { q });     // la zona 5 manca ancora
        Assert.Contains(next.NewMults, m => m.EndsWith(" 5"));
        Assert.Contains(e.Evaluate(Q("K2ABC", "20", "599", ""), new[] { q }).NewMults, m => m.EndsWith(" 5"));   // spot e riga: previsione da cty.dat
        Assert.Equal(1, Engine("CQWWCW").Score(new[] { new Qso { Call = "K1ABC", Band = "20", Mode = Mode.CW } }).Mults);   // importato senza scambio
    }

    [Fact]
    public void ZonaFuoriDalloScambio_RestaQuellaDelNominativo()
    {
        var d = ContestDefinition.FromJson("{\"id\":\"X\",\"rcvd\":{\"*\":[{\"id\":\"rst\",\"kind\":\"rst\"}]},\"points\":[{\"when\":{\"rel\":\"any\"},\"points\":1}],\"mults\":[{\"id\":\"z\",\"source\":\"cqzone\",\"per\":\"band\"}]}");
        var e = new ScoringEngine(d, new StationInfo { Call = "IK8ABC" }, SimWorld.Instance.Cty);
        Assert.Equal(1, e.Score(new[] { Q("K1ABC", "20", "599") }).Mults);
    }
}
