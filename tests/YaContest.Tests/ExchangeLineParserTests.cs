// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Clic su una riga del testo RTTY: tutto lo scambio in una volta, ripetizioni prese una volta sola.</summary>
public class ExchangeLineParserTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static readonly ValueLists Lists = ValueLists.LoadFolder(Path.Combine(Root, "data", "lists"));
    static ScoringEngine E(string id) => new(ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json"))), new StationInfo { Call = "IC8TEM", Locator = "JN70DS" }, Cty);

    static ExchangeLineResult P(string id, string call, string line, int? hint = null)
        => ExchangeLineParser.Parse(line, E(id).FieldsFor(call), new[] { "IC8TEM", call }, (l, v) => Lists.IsValid(l, v), hint);

    [Fact] public void Serial_Repeated_Once()
    {
        var r = P("SPDXRTTY", "DL1ABC", "IC8TEM 599 123 123 DL1ABC");
        Assert.Equal(new[] { "599", "123" }, r.Values);
        Assert.False(r.IsUncertain);
        r = P("SPDXRTTY", "DL1ABC", "TU 5NN-0042-0042 BK");
        Assert.Equal(new[] { "599", "0042" }, r.Values);
    }

    [Fact] public void Powiat_Repeated_Once()
    {
        var r = P("SPDXRTTY", "SP5ABC", "IC8TEM 599 KR KR");
        Assert.Equal(new[] { "599", "KR" }, r.Values);
        Assert.False(r.IsUncertain);
        // «DE» è anche il powiat di Dębica: ripetuto non è una parola di servizio
        r = P("SPDXRTTY", "SP9XYZ", "IC8TEM 599 DE DE SP9XYZ");
        Assert.Equal("DE", r.Values[1]);
        r = P("SPDXRTTY", "SP9XYZ", "IC8TEM DE SP9XYZ 599 BY BY");
        Assert.Equal("BY", r.Values[1]);
    }

    [Fact] public void Disagreeing_Repeats_Are_Uncertain()
    {
        var r = P("SPDXRTTY", "DL1ABC", "599 123 128");
        Assert.Equal("599", r.Values[0]);
        Assert.Equal("123", r.Values[1]);
        Assert.True(r.IsUncertain);
        Assert.Equal(new[] { "123", "128" }, r.Alternatives[1]);
        // vicino al progressivo atteso
        Assert.Equal("128", P("SPDXRTTY", "DL1ABC", "599 123 128", hint: 130).Values[1]);
        // il più ripetuto vince
        r = P("SPDXRTTY", "DL1ABC", "599 128 123 123");
        Assert.Equal("123", r.Values[1]); Assert.True(r.IsUncertain);
        // powiat: quello in elenco vince su quello letto male, senza incertezza
        r = P("SPDXRTTY", "SP5ABC", "599 KR XQ");
        Assert.Equal("KR", r.Values[1]); Assert.False(r.IsUncertain);
    }

    [Fact] public void Lost_Figures_Converted()
    {
        // cambio FIGS perso: «TOO QWE QWE» = 599 123 123
        var r = P("SPDXRTTY", "DL1ABC", "TOO QWE QWE");
        Assert.Equal(new[] { "599", "123" }, r.Values);
    }

    [Fact] public void Cqww_Rtty_Zone_And_State()
    {
        var r = P("CQWWRTTY", "W1ABC", "IC8TEM 599 05 MA 05 MA");
        Assert.Equal("599", r.Values[0]);
        Assert.Equal("05", r.Values[1]);
        Assert.Equal("MA", r.Values[2]);
        Assert.False(r.IsUncertain);
    }

    [Fact] public void Powiaty_List_Has_380_Codes()
    {
        Assert.Equal(380, Lists.Codes("sp_powiaty").Count);
        Assert.True(Lists.IsValid("sp_powiaty", "BY"));
        Assert.False(Lists.IsValid("sp_powiaty", "XX"));
        var f = E("SPDXRTTY").FieldsFor("SP5ABC")[1];
        Assert.Equal("sp_powiaty", f.List); Assert.True(f.ListWarnOnly);
    }

    [Fact] public void Ua_Ew_Forbidden_Reason()
    {
        var e = E("SPDXRTTY");
        foreach (var c in new[] { "UA3ABC", "RA9AA", "UA2FF", "EW1AA" })
            Assert.StartsWith("non vale nel SP DX RTTY", e.ForbiddenReason(new Qso { Call = c, Band = "20", Mode = Mode.RTTY, RcvdExch = new[] { "599", "001" } }));
        Assert.Null(e.ForbiddenReason(new Qso { Call = "DL1ABC", Band = "20", Mode = Mode.RTTY, RcvdExch = new[] { "599", "001" } }));
    }

    [Fact] public void Off_List_Powiat_In_Review()
    {
        var e = E("SPDXRTTY");
        var log = new List<Qso> { new() { Call = "SP5ABC", Band = "20", Mode = Mode.RTTY, RcvdExch = new[] { "599", "XX" }, TimeUtc = DateTime.UtcNow } };
        var r = RiskyQsos.Find(e, log, _ => true, null, (l, v) => Lists.IsValid(l, v));
        Assert.Contains(r.Single().Reasons, x => x.Contains("«XX» non è nell'elenco"));
    }
}

public class ExchangeLineParserNoiseTests
{
    [Fact] public void Cq_Cq_Is_Not_An_Exchange()
    {
        var fields = new List<ExchangeField> { new() { Id = "rst", Kind = "rst" }, new() { Id = "pov", Kind = "province", List = "x" } };
        var r = ExchangeLineParser.Parse("CQ CQ TEST DE SP5ABC SP5ABC K", fields, new[] { "SP5ABC" }, (l, v) => v is "KR" or "DE");
        Assert.All(r.Values, Assert.Null);
        r = ExchangeLineParser.Parse("599 DE DE", fields, null, (l, v) => v is "KR" or "DE");
        Assert.Equal("DE", r.Values[1]);
    }
}
