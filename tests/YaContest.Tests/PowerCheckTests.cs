// YA-CONTEST — GPL-3.0-or-later
// Watt dei dati contro la categoria di potenza, e lo stesso avviso nei controlli del Cabrillo.
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class PowerCheckTests
{
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", id + ".json")));

    [Theory]
    [InlineData("CQWWCW", "SINGLE-OP NON-ASSISTED ALL LOW CW ONE", 1000, "1000 W superano il limite della categoria LOW (100 W)")]
    [InlineData("CQWWCW", "SINGLE-OP NON-ASSISTED ALL LOW CW ONE", 100, null)]
    [InlineData("CQWWCW", "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE", 1000, null)]
    [InlineData("CQWWCW", "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE", 2000, "2000 W superano il limite della categoria HIGH (1500 W)")]
    [InlineData("CQWWCW", "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE", 5, null)]              // meno potenza del massimo si può sempre
    [InlineData("CQWWCW", "SINGLE-OP NON-ASSISTED ALL QRP CW ONE", 10, "10 W superano il limite della categoria QRP (5 W)")]
    [InlineData("QP_TX", "SINGLE-OP NON-ASSISTED ALL LOW MIXED ONE", 150, null)]           // qui LOW è 150 W e QRP 10 W
    [InlineData("QP_TX", "SINGLE-OP NON-ASSISTED ALL QRP MIXED ONE", 10, null)]
    [InlineData("ARI4080", "SINGLE-OP ALL LOW", 500, "500 W superano il limite della categoria LOW (100 W)")]   // la definizione non lo dice
    [InlineData("ARI4080", "SINGLE-OP ALL HIGH", 2000, null)]
    [InlineData("CQWWCW", "SINGLE-OP NON-ASSISTED ALL LOW CW ONE", 0, null)]               // watt non scritti
    public void Avviso(string id, string cat, double w, string? text) => Assert.Equal(text, PowerCheck.Warning(Def(id), cat, w));

    [Fact]
    public void NeiControlliDelCabrillo()
    {
        const string cat = "SINGLE-OP NON-ASSISTED ALL LOW CW ONE";
        var me = new StationInfo { Call = "IC8TEM", Name = "Test", Email = "test@example.com", CqZone = 15, ItuZone = 28, PowerW = 1000 };
        var eng = new ScoringEngine(Def("CQWWCW"), me, null);
        List<EdiFinding> Run() => CabrilloCheck.Check(eng, me, Array.Empty<Qso>(), new CabrilloOptions { Contest = "CQ-WW-CW", Category = ContestCategory.Parse(cat), Location = "DX" }, cat, null);
        var f = Assert.Single(Run(), x => x.Message.Contains("superano il limite"));
        Assert.Equal(EdiSeverity.Warning, f.Severity);
        me.PowerW = 100;
        Assert.DoesNotContain(Run(), x => x.Message.Contains("superano il limite"));
    }
}
