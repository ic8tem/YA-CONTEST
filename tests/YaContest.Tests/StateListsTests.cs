// YA-CONTEST — GPL-3.0-or-later
using System.Text.RegularExpressions;
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>Sigle di stati, province, sezioni e oblast: elenco ed equivalenze di ogni contest, dal suo regolamento.</summary>
public class StateListsTests
{
    static readonly DateTime Start = new(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
    static ContestDefinition Def(string id) => SimWorld.Instance.Defs.First(d => d.File == id).Def;
    static ScoringEngine Engine(string id, string call = "IK8ABC") => new(Def(id), new StationInfo { Call = call }, SimWorld.Instance.Cty);

    /// <summary>QSO con la sola sigla nel campo <paramref name="field"/>; gli altri campi hanno un valore qualsiasi.</summary>
    static (Qso Q, string[] Warn) Make(ScoringEngine e, string call, string field, string value)
    {
        var d = e.Def;
        var fs = e.FieldsFor(call);
        var q = new Qso { Call = call, Band = d.Bands[0], TimeUtc = Start, RcvdExch = fs.Select(f => f.Id == field ? value : f.Kind == "rst" ? "599" : f.Kind == "cqzone" ? "5" : "1").ToArray() };
        q.Mode = d.Modes.Contains("CW") ? Mode.CW : d.Modes.Contains("RTTY") ? Mode.RTTY : Mode.SSB;
        return (q, RiskyQsos.OffListWarnings(e, call, q.RcvdExch, SimWorld.Instance.Lists).ToArray());
    }

    static string[] Mults(string id, string my, string field, params (string Call, string Value)[] qsos)
    {
        var e = Engine(id, my);
        var log = qsos.Select(x => Make(e, x.Call, field, x.Value).Q).ToList();
        e.Score(log);
        Assert.Equal(qsos.Select(x => x.Value), log.Select(q => q.RcvdExch[e.FieldsFor(q.Call).ToList().FindIndex(f => f.Id == field)]));   // il log non cambia
        var labels = e.Def.Mults.Where(m => m.Source == "rcvd:" + field).Select(m => m.Label + " ").ToList();
        return log.SelectMany(q => q.NewMults).Select(m => labels.FirstOrDefault(m.StartsWith) is { } l ? m[l.Length..] : "").Where(x => x.Length > 0).ToArray();
    }

    [Theory]
    [InlineData("ARRLDXCW", "st")]
    [InlineData("ARRLRTTY", "st")]
    [InlineData("CQWWRTTY", "qth")]
    [InlineData("ARRL10", "st")]
    public void Arrl_E_CqWwRtty_TerranovaELabradorSeparati(string id, string f) =>
        Assert.Equal(new[] { "NF", "LB", "QC", "PE", "NT" }, Mults(id, "IK8ABC", f, ("VO1AA", "NL"), ("VO1BB", "NF"), ("VO2AA", "LB"),
            ("VE2AA", "PQ"), ("VE2BB", "QC"), ("VE2CC", "QUE"), ("VY2AA", "PEI"), ("VY2BB", "PE"), ("VE8AA", "NWT"), ("K8AA", "OHO")));

    [Fact] public void Cq160_AreeVo1EVo2() =>
        Assert.Equal(new[] { "VO1", "VO2", "QC", "PE", "ON" }, Mults("CQ160CW", "IK8ABC", "sp", ("VO1AA", "NF"), ("VO1BB", "VO1"), ("VO2AA", "LB"), ("VE2AA", "VE2"), ("VE2BB", "QC"),
            ("VY2AA", "PEI"), ("VE3AA", "ON"), ("K8AA", "OHO")));

    [Theory]
    [InlineData("NAQPCW", "loc")]
    [InlineData("NASPRINTCW", "qth")]
    [InlineData("NASPRINTSSB", "qth")]
    [InlineData("ARRLRRCW", "qth")]
    [InlineData("ARRLSCR", "qth")]
    public void TrediciProvince_TerranovaELabradorInsieme(string id, string f) =>
        Assert.Equal(new[] { "NL", "QC", "HI", "AK" }, Mults(id, "K1ABC", f, ("VO1AA", "NF"), ("VO2AA", "LB"), ("VO1BB", "NL"), ("VE2AA", "PQ"), ("VE2BB", "QC"), ("KH6AA", "HI"), ("KL7AA", "AK"), ("K8AA", "OHO")));

    [Theory]
    [InlineData("NAQPCW", "loc")]
    [InlineData("NASPRINTSSB", "qth")]
    public void Naqp_PaesiDelNordAmerica(string id, string f)
    {
        Assert.Equal(new[] { "HI", "HI", "XE", "KP4" }, Mults(id, "K1ABC", f, ("KH6AA", "HI"), ("HI8AA", "HI"), ("XE1AA", "XE"), ("XE2AA", "MEX"), ("KP4AA", "KP4")));
        var e = Engine(id, "K1ABC");
        Assert.EndsWith(" MEX non in elenco", Assert.Single(Make(e, "XE2AA", f, "MEX").Warn));
        if (id == "NASPRINTSSB") Assert.Empty(Make(e, "DL1AA", f, "DX").Warn);
    }

    [Theory]
    [InlineData("ARRLSSCW")]
    [InlineData("ARRL160")]
    public void SezioniArrl(string id)
    {
        Assert.Equal(new[] { "NL", "QC", "ONE", "TER" }, Mults(id, "K1ABC", "sec", ("VO1AA", "NF"), ("VO1BB", "NL"), ("VE2AA", "PQ"), ("VE3AA", "ONE"), ("VE8AA", "TER"), ("VE3BB", "ON"), ("K8AA", "OHO")));
        Assert.Equal("sezione ON non in elenco", Assert.Single(Make(Engine(id, "K1ABC"), "VE3BB", "sec", "ON").Warn));   // Ontario ha quattro sezioni: quale, lo dice lui
    }

    [Fact] public void Rdxc_SoloLeRegioniDellElenco()
    {
        Assert.Equal(new[] { "MO" }, Mults("RDXC", "IK8ABC", "obl", ("UA3AA", "MO"), ("UA3BB", "123"), ("UA3CC", "XX")));
        Assert.Equal("Oblast XX non in elenco", Assert.Single(Make(Engine("RDXC"), "UA3CC", "obl", "XX").Warn));
    }

    [Theory]
    [InlineData("QP_TX", "TX", "MD")]      // «Washington DC QSOs count as Maryland»
    [InlineData("QP_NE", "CT", "MD")]
    [InlineData("QP_MI", "MI", "DC,MD")]   // qui DC è un moltiplicatore a sé
    [InlineData("QP_QC", "QC", "DC,MD")]
    public void QsoParty_DcEMaryland(string id, string state, string want)
    {
        var d = Def(id);
        var county = Regex.Match(d.StationTypes["IN"].Regex ?? "", "[A-Z]{3,5}").Value;
        var e = new ScoringEngine(d, new StationInfo { Call = state == "QC" ? "VE2AA" : "K1AA", State = state, Province = county }, SimWorld.Instance.Cty);
        var log = new[] { Make(e, "W3AA", "qth", "DC").Q, Make(e, "W3BB", "qth", "MD").Q };
        e.Score(log);
        Assert.Equal(want.Split(','), log.SelectMany(q => q.NewMults).Select(m => m.Split(' ')[^1]));
    }

    [Fact] public void QsoParty_AvvisoSoloPerSigleSconosciute()
    {
        var e = Engine("QP_TX", "K5AA");
        foreach (var (call, v) in new[] { ("K5BB", "HARR"), ("W1AA", "CT"), ("W3AA", "DC"), ("VE3AA", "ON"), ("DL1AA", "DL"), ("DL1AA", "DX") }) Assert.Empty(Make(e, call, "qth", v).Warn);
        Assert.Equal("Contea/Stato/DX OHO non in elenco", Assert.Single(Make(e, "K8AA", "qth", "OHO").Warn));
        Assert.All(SimWorld.Instance.Defs.Where(d => d.File.StartsWith("QP_")), d => Assert.All(d.Def.Rcvd.Values.SelectMany(x => x).Where(f => f.List != null), f => Assert.True(f.ListWarnOnly, d.File)));
    }

    [Fact] public void Alaska_E_StatoNonPaese()
    {
        // cty.dat la chiama KL: con «KL7» fra i paesi delle definizioni finiva fra le stazioni DX
        foreach (var (_, d) in SimWorld.Instance.Defs.Select(x => (x.File, x.Def))) Assert.DoesNotContain("KL7", d.StationTypes.Values.SelectMany(t => t.Countries).Concat(d.EligibleCountries));
        Assert.Equal(new[] { "AK" }, Mults("ARRL10", "IK8ABC", "st", ("KL7AA", "AK")));
    }

    [Fact] public void ElenchiERegole_Coincidono()
    {
        var lists = SimWorld.Instance.Lists;
        foreach (var (id, field) in new[] { ("ARRLDXCW", "st"), ("ARRLDXSSB", "st"), ("ARRLRTTY", "st"), ("CQWWRTTY", "qth"), ("ARRL10", "st"), ("ARRLRRCW", "qth"), ("ARRLRRSSB", "qth"), ("ARRLRRRTTY", "qth"),
            ("ARRLSCR", "qth"), ("ARRL160", "sec"), ("ARRLSSCW", "sec"), ("ARRLSSSSB", "sec"), ("CQ160CW", "sp"), ("CQ160SSB", "sp"), ("NAQPCW", "loc"), ("NAQPSSB", "loc"), ("NAQPRTTY", "loc"),
            ("NASPRINTCW", "qth"), ("NASPRINTRTTY", "qth"), ("NASPRINTSSB", "qth"), ("NCCCSPRINT", "qth"), ("RDXC", "obl") })
        {
            var d = Def(id);
            var f = d.Rcvd.Values.SelectMany(x => x).First(x => x.Id == field);
            var codes = d.Mults.Where(m => m.Source == "rcvd:" + field).SelectMany(m => m.Regex!.Trim('^', '$').Trim('(', ')').Split('|')).Distinct().OrderBy(x => x, StringComparer.Ordinal);
            Assert.Equal(lists.Codes(f.List!).OrderBy(x => x, StringComparer.Ordinal), codes);
            Assert.All(f.Same ?? new(), s => { Assert.Contains(s.Value, codes); Assert.False(lists.IsValid(f.List!, s.Key)); });
        }
        Assert.Equal((63, 97, 70, 85, 63, 64), (lists.Codes("us_states_ve").Count, lists.Codes("arrl10_mults").Count, lists.Codes("arrl_rookie").Count, lists.Codes("arrl_sections").Count, lists.Codes("cq160_mults").Count, lists.Codes("us_ve13").Count));
    }
}
