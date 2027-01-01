// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>«Già collegato come IK1ABC»: stessa stazione con e senza /P, /QRP, /M, /A.</summary>
public class CallVariantsTests
{
    static ScoringEngine Engine(string id) => new(SimWorld.Instance.Defs.First(d => d.File == id).Def, new StationInfo { Call = "IK8ABC", CqZone = 15 }, SimWorld.Instance.Cty);
    static Qso Q(string call, string band, Mode mode, int min = 0) => new() { Call = call, Band = band, Mode = mode, TimeUtc = new DateTime(2026, 11, 28, 12, 34, 0, DateTimeKind.Utc).AddMinutes(min), RcvdExch = new[] { mode == Mode.SSB ? "59" : "599", "15" } };

    [Theory]
    [InlineData("IK1ABC", "IK1ABC/P", true)]
    [InlineData("IK1ABC/QRP", "IK1ABC/P", true)]
    [InlineData("IK1ABC/M", "ik1abc/a", true)]
    [InlineData("DL/IK1ABC/P", "DL/IK1ABC", true)]
    [InlineData("IK1ABC", "IK1ABC", false)]
    [InlineData("IK1ABC", "DL/IK1ABC", false)]
    [InlineData("IK1ABC", "IK1ABC/4", false)]
    [InlineData("IK1ABC", "IK1ABC/MM", false)]
    [InlineData("IK1ABC", "IK1ABD/P", false)]
    public void StessaStazione(string a, string b, bool same) => Assert.Equal(same, CallVariants.AreVariants(a, b));

    [Fact]
    public void AvvisoSullaStessaBanda_MaDueStazioni()
    {
        var e = Engine("CQWWCW"); var log = new List<Qso> { Q("IK1ABC", "20", Mode.CW) };
        e.Score(log);
        Assert.Equal("IK1ABC", e.WorkedVariant(Q("IK1ABC/P", "20", Mode.CW, 5), log)?.Call);
        Assert.Null(e.WorkedVariant(Q("IK1ABC/P", "40", Mode.CW, 5), log));
        Assert.Null(e.WorkedVariant(Q("IK1ABC", "20", Mode.CW, 5), log));          // quello è un doppio
        Assert.False(e.Evaluate(Q("IK1ABC/P", "20", Mode.CW, 5), log).IsDupe);      // nessun blocco
        log[0].XQso = true; Assert.Null(e.WorkedVariant(Q("IK1ABC/P", "20", Mode.CW, 5), log));
    }

    [Fact]
    public void IlModoContaDoveContaPerIDoppi()
    {
        var log = new List<Qso> { Q("IK1ABC", "20", Mode.CW) };
        Assert.Null(Engine("IARUHF").WorkedVariant(Q("IK1ABC/P", "20", Mode.SSB), log));
        Assert.NotNull(Engine("IARUHF").WorkedVariant(Q("IK1ABC/P", "20", Mode.CW), log));
        var station = new ScoringEngine(new ContestDefinition { Id = "STATION", Dupe = "none" }, new StationInfo { Call = "IK8ABC" }, SimWorld.Instance.Cty);
        Assert.Null(station.WorkedVariant(Q("IK1ABC/P", "20", Mode.CW), log));      // log di stazione: niente doppi, niente avviso
    }

    [Fact]
    public void LaCoppiaVaFraIQsoDaRivedere()
    {
        var e = Engine("CQWWCW"); var log = new[] { Q("IK1ABC", "20", Mode.CW), Q("IK1ABC/P", "20", Mode.CW, 6), Q("IK1ABC/P", "40", Mode.CW, 60) };
        var r = RiskyQsos.Find(e, log, _ => true);
        Assert.Equal(new[] { "collegato anche come IK1ABC/P alle 12:40", "collegato anche come IK1ABC alle 12:34" }, r.Select(x => x.ReasonText));
        Assert.Empty(RiskyQsos.Find(e, log, _ => true, variants: false));
    }
}
