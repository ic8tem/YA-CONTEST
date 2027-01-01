// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>Eccezioni dell'operatore al paese di cty.dat e avviso «paese sconosciuto».</summary>
public class CallExceptionsTests
{
    static readonly DateTime T = new(2026, 11, 28, 12, 34, 0, DateTimeKind.Utc);
    /// <summary>cty.dat a parte: le eccezioni non devono toccare quello condiviso fra le prove.</summary>
    static CtyDat Cty(string exceptions = "")
    {
        var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "data", "cty.dat"))) d = Path.GetDirectoryName(d)!;
        var c = CtyDat.Load(Path.Combine(d, "data", "cty.dat")); c.Exceptions = CallExceptions.Parse(exceptions); return c;
    }
    static ScoringEngine Engine(CtyDat c) => new(SimWorld.Instance.Defs.First(d => d.File == "CQWWCW").Def, new StationInfo { Call = "IK8ABC", CqZone = 15 }, c);
    static Qso Q(string call, string zone) => new() { Call = call, Band = "20", Mode = Mode.CW, TimeUtc = T, RcvdExch = new[] { "599", zone } };

    [Fact]
    public void File_SiRileggeUguale()
    {
        var e = CallExceptions.Parse("# commento\nTX5X = FO/m (31) [63]\r\n ab1cde=dl \nriga sbagliata\nK9XX = ZL (99)\n");
        Assert.Equal(new[] { new CallException("AB1CDE", "dl"), new CallException("K9XX", "ZL"), new CallException("TX5X", "FO/m", 31, 63) }, e.All);
        Assert.Equal(e.All, CallExceptions.Parse(e.ToString()).All);
        var f = Path.Combine(Path.GetTempPath(), "yac_ecc_" + Guid.NewGuid().ToString("N"), CallExceptions.FileName);
        try { e.Save(f); Assert.Equal(e.All, CallExceptions.Load(f).All); Assert.Empty(CallExceptions.Load(f + ".no").All); }
        finally { Directory.Delete(Path.GetDirectoryName(f)!, true); }
        Assert.True(e.Remove("tx5x")); Assert.False(e.Remove("TX5X")); Assert.Equal(2, e.Count);
    }

    [Fact]
    public void Paese_Zona_EPunteggio()
    {
        var c = Cty("DL1ABC = ZL (32)\nDL2ABC = DL\nDL3ABC = NONESISTE");
        Assert.Equal(("ZL", "OC", 32), (c.Lookup("DL1ABC")!.Entity.MainPrefix, c.Lookup("DL1ABC")!.Continent, c.Lookup("DL1ABC")!.CqZone));
        Assert.Equal("ZL", c.Lookup("DL1ABC/P")!.Entity.MainPrefix);
        Assert.Equal("F", c.Lookup("F/DL1ABC")!.Entity.MainPrefix);      // lì conta il prefisso del paese
        Assert.Equal("DL", c.Lookup("DL1ABCD")!.Entity.MainPrefix);
        Assert.Equal(14, c.Lookup("DL2ABC")!.CqZone);
        Assert.Equal("DL", c.Lookup("DL3ABC")!.Entity.MainPrefix);       // paese che cty.dat non ha: come se non ci fosse
        var q = Q("DL1ABC", "32"); var e = Engine(c); e.Score(new[] { q });
        Assert.Equal(3, q.Points); Assert.Equal("ZL", q.Country);
        c.Exceptions!.Remove("DL1ABC"); e.Score(new[] { q });
        Assert.Equal(1, q.Points); Assert.Equal("DL", q.Country);
    }

    [Fact]
    public void ZonaDellEccezione_PrimaDellaCallHistory()
    {
        var h = new Dictionary<string, string> { ["CQZone"] = "14" };
        var c = Cty("DL1ABC = ZL (32)\nDL2ABC = ZL");
        Assert.Equal(32, EntryLine.ProposedZone("DL1ABC", true, c.Lookup("DL1ABC"), h));
        Assert.Equal(60, EntryLine.ProposedZone("DL1ABC", false, c.Lookup("DL1ABC"), h));   // zona ITU non scritta: quella del paese
        Assert.Equal(14, EntryLine.ProposedZone("DL2ABC", true, c.Lookup("DL2ABC"), h));
        Assert.Equal(32, RiskyQsos.ExpectedZone("DL1ABC", true, c, h, out var from)); Assert.Equal("mie eccezioni", from);
        Assert.DoesNotContain("zona CQ", RiskyQsos.Find(Engine(c), new[] { Q("DL1ABC", "32") }, _ => true).SelectMany(r => r.Reasons));
    }

    [Fact]
    public void PaeseSconosciuto_AvvisoEPuntiComePrima()
    {
        var c = Cty(); var e = Engine(c); var q = Q("Q1ABC", "15");
        Assert.True(e.IsUnknownCountry("Q1ABC")); Assert.False(e.IsUnknownCountry("IK1ABC"));
        Assert.False(e.IsUnknownCountry("Q1ABC/MM"));       // /MM nel CQ WW: senza paese per regolamento
        Assert.False(new ScoringEngine(e.Def, new StationInfo { Call = "IK8ABC" }, null).IsUnknownCountry("Q1ABC"));   // cty.dat non caricato
        e.Score(new[] { q }); Assert.Equal(3, q.Points);
        Assert.Contains("paese sconosciuto: controlla il nominativo", RiskyQsos.Find(e, new[] { q }, _ => true).Single().Reasons);
        Assert.Empty(RiskyQsos.Find(e, new[] { q }, _ => true, unknownCountry: false));
    }
}
