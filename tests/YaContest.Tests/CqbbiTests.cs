// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

/// <summary>CQ Bande Basse Italia 2027 (https://www.mdxc.org/cqbbi/regolamento/).</summary>
public class CqbbiTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "data", "cty.dat"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly YaContest.Core.Geo.CtyDat Cty = YaContest.Core.Geo.CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static readonly ContestDefinition Def = ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", "CQBBI.json")));

    static ScoringEngine Engine() => new(Def, new StationInfo { Call = "IU2XYZ", Province = "MI" }, Cty);

    static Qso Q(string hhmm, string call, string band, Mode m, params string[] r) => new()
    {
        TimeUtc = new DateTime(2027, 1, 9, int.Parse(hhmm[..2]), int.Parse(hhmm[2..]), 0, DateTimeKind.Utc), Call = call, Band = band, Mode = m,
        FreqKHz = band == "160" ? 1840 : band == "80" ? 3700 : 7100, SentRst = "59", RcvdRst = "59", SentExch = "59 MI", RcvdExch = r,
    };

    [Theory]
    [InlineData("IZ0PMV", Mode.SSB, "RM", "", 1)] [InlineData("IZ0PMV", Mode.CW, "RM", "", 2)]
    [InlineData("IZ1SUZ", Mode.SSB, "TO", "689", 10)] [InlineData("IZ1SUZ", Mode.CW, "TO", "689", 10)]
    [InlineData("IQ5BA", Mode.SSB, "LI", "", 10)] [InlineData("IY4FGM", Mode.CW, "BO", "", 10)] [InlineData("IQ5BA", Mode.SSB, "LI", "55", 20)]
    [InlineData("I4/DL2AAA", Mode.SSB, "BO", "", 1)] [InlineData("HB9/IZ2KXC", Mode.SSB, "TI", "", 1)]
    public void Punti(string call, Mode m, string prov, string mdxc, int pts)
    {
        var r = Engine().Score(new[] { Q("1300", call, "40", m, "59", prov, mdxc) });
        Assert.Equal(pts, r.Points); Assert.Equal(1, r.Mults);
    }

    [Fact]
    public void Sei_volte_per_stazione_e_moltiplicatori_per_banda_e_modo()
    {
        var log = new[] { "160", "80", "40" }.SelectMany((b, i) => new[] { Q($"14{i}0", "IZ0PMV", b, Mode.SSB, "59", "RM", ""), Q($"14{i}5", "IZ0PMV", b, Mode.CW, "59", "RM", "") }).ToList();
        var r = Engine().Score(log);
        Assert.Equal((0, 9, 6, 54L), (r.Dupes, r.Points, r.Mults, (long)r.Score));
    }

    [Fact]
    public void Avvisi_su_barra_P_stranieri_e_segmento()
    {
        var e = Engine(); var none = new List<Qso>();
        Assert.Contains(e.Evaluate(Q("1300", "IZ2KXC/P", "40", Mode.SSB, "59", "MI"), none).RuleWarnings, w => w.StartsWith("/P non ammesso"));
        Assert.Empty(e.Evaluate(Q("1300", "IZ2KXC/2", "40", Mode.SSB, "59", "MI"), none).RuleWarnings);
        Assert.NotNull(e.ForbiddenReason(Q("1300", "DL1ABC", "40", Mode.SSB, "59", "MI")));
        Assert.Null(e.ForbiddenReason(Q("1300", "T77C", "40", Mode.SSB, "59", "RSM")));
        var q = Q("1300", "IZ0PMV", "160", Mode.SSB, "59", "RM"); q.FreqKHz = 1860;
        Assert.NotNull(e.SegmentWarning(q));
    }

    static readonly BandSession Rule = new() { Band = "160" };
    static DateTime T(string hhmm) => Q(hhmm, "X", "160", Mode.CW).TimeUtc;
    static Qso B(string hhmm, string band) => Q(hhmm, "IZ0PMV", band, Mode.CW);

    [Fact]
    public void Dieci_e_dieci_come_nell_esempio_del_regolamento()
    {
        var log = new List<Qso> { B("1833", "160"), B("1842", "160") };
        Assert.Equal(T("1843"), BandSessionStatus.Compute(Rule, log, T("1842")).OpenUntilUtc);
        Assert.Equal(T("1853"), BandSessionStatus.Compute(Rule, log, T("1843")).FreeAtUtc);
        Assert.Null(BandSessionStatus.Compute(Rule, log, T("1853")).FreeAtUtc);
        log.Add(B("1843", "160"));
        Assert.Single(BandSessionStatus.Compute(Rule, log, T("1853")).Violations);
        log[2] = B("1853", "160");
        Assert.Empty(BandSessionStatus.Compute(Rule, log, T("1853")).Violations);
    }

    [Fact]
    public void Un_QSO_su_un_altra_banda_chiude_la_sessione()
    {
        var log = new List<Qso> { B("1833", "160"), B("1835", "80") };
        Assert.Equal(T("1844"), BandSessionStatus.Compute(Rule, log, T("1836")).FreeAtUtc);
        Assert.Contains(Engine().Evaluate(B("1838", "160"), log).RuleWarnings, w => w.Contains("pausa obbligatoria"));
        log.Add(B("1838", "160"));
        Assert.Single(BandSessionStatus.Compute(Rule, log, T("1900")).Violations);
    }

    [Fact]
    public void Cabrillo_come_l_esempio_del_regolamento()
    {
        var o = new CabrilloOptions { Contest = Def.Cabrillo, V2 = Def.CabrilloV2, Category = new() { Operator = "MULTI-OP" } };
        var t = CabrilloWriter.Write(new StationInfo { Call = "IU2XYZ" }, o, new[] { Q("1300", "IZ0PMV", "40", Mode.SSB, "59", "RM", ""), Q("1301", "IZ1SUZ", "40", Mode.SSB, "59", "TO", "689") });
        Assert.StartsWith("START-OF-LOG: 2.0\r\n", t);
        Assert.Contains("CONTEST: CQBB\r\n", t); Assert.Contains("CATEGORY: MULTI-ONE\r\nCATEGORY-MEMBER: NOTMEMBER\r\n", t);
        Assert.Matches(@"QSO:  7100 PH 2027-01-09 1300 IU2XYZ +59 MI IZ0PMV +59 RM\r\n", t);
        Assert.Matches(@"IZ1SUZ +59 TO 689\r\n", t);
    }

    [Fact]
    public void Data_2027() => Assert.Equal(new DateOnly(2027, 1, 9), ContestDates.Next(Def, new DateOnly(2027, 1, 1)).Start);

    [Fact]
    public void Ogni_provincia_dell_elenco_e_valida() => Assert.All(new[] { "NA", "TI", "GRI", "SCV", "RSM", "SMM" },
        p => Assert.Contains(File.ReadLines(Path.Combine(Root, "data", "lists", "cqbbi_prov.csv")), l => l.StartsWith(p + ";")));
}
