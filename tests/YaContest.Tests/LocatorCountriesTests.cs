using System.Text;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

/// <summary>I4: locatore che non torna col paese del nominativo, sulle banche dati incluse nel programma.</summary>
public class LocatorCountriesTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static string Data(params string[] p) => Path.Combine(p.Prepend("data").Prepend(Root).ToArray());
    static readonly CtyDat Cty = CtyDat.Load(Data("cty.dat"));
    static readonly LocatorDatabase Db = Load();
    static readonly LocatorCountries C = new(Db, Cty);

    static LocatorDatabase Load()
    {
        var db = new LocatorDatabase();
        db.LoadMasterVhf(MasterDta.Load(Data("db", "MasterVHF.dta")));
        db.LoadEmeDb(File.ReadAllText(Data("db", "vhfdb_eme_ghz.txt"), Encoding.Latin1));
        db.LoadVhfCsv(File.ReadAllText(Data("db", "vhf.csv"), Encoding.Latin1));
        return db;
    }

    [Theory]
    [InlineData("DL1ZZZ", "JN41")]
    [InlineData("DL1ZZZ", "JN61FX")]
    [InlineData("F1ZZZ", "JO50AA")]
    [InlineData("G4ZZZ", "JN70")]
    [InlineData("IK8ZZZ", "JO62QM")]
    public void QuadratoDoveQuelPaeseNonCE(string call, string loc) =>
        Assert.Equal($"{loc[..4]}: qui non si conoscono stazioni {Cty.Lookup(call)!.Entity.MainPrefix}", C.Warning(call, loc));

    [Theory]
    [InlineData("DL1ZZZ", "JN48AA")]
    [InlineData("DL1ZZZ", "JN47")]        // confine con HB9 e OE
    [InlineData("OE9ZZZ", "JN47")]
    [InlineData("OE8ZZZ", "JN66")]        // confine con l'Italia
    [InlineData("9A1ZZZ", "JN65")]
    [InlineData("IS0/DL1ABC", "JN41")]    // paese ospite
    [InlineData("IT9ZZZ", "JM68")]        // le isole italiane stanno con l'Italia
    [InlineData("IS0ZZZ", "JN40")]
    [InlineData("DL1ZZZ/MM", "JN41")]     // in mare
    [InlineData("DL1ZZZ", "JM50")]        // mare aperto, poche stazioni note
    [InlineData("DL1ZZZ", "")]
    [InlineData("DL1ZZZ", "JN4")]
    [InlineData("3A2ZZZ", "JO62")]        // paese con poche stazioni note: non se ne sa abbastanza
    public void NienteFalsiAllarmi(string call, string loc) => Assert.Null(C.Warning(call, loc));

    [Fact]
    public void StazioneGiaNotaProprioLi_NessunAvviso()
    {
        int warned = 0;
        foreach (var call in Db.Calls)
            foreach (var l in Db.Lookup(call).Candidates.Select(x => x.Locator).Distinct())
                if (C.Warning(call, l) != null) warned++;
        Assert.Equal(0, warned);
    }

    [Fact]
    public void Eme_NonSiApplica()
    {
        ContestDefinition D(string id) => ContestDefinition.FromJson(File.ReadAllText(Data("contests", id + ".json")));
        Assert.False(LocatorCountries.Applies(D("ARRLEME")));
        Assert.True(LocatorCountries.Applies(D("IARUR1VHF")));
    }

    [Fact]
    public void RestaFraIQsoDaRivedere()
    {
        var e = new ScoringEngine(ContestDefinition.FromJson(File.ReadAllText(Data("contests", "IARUR1VHF.json"))), new StationInfo { Call = "IC8TST", Locator = "JN70CN" }, Cty);
        var q = new Qso { Call = "DL1ZZZ", Band = "2", Mode = Mode.SSB, RcvdExch = new[] { "59", "001", "JN41AB" }, TimeUtc = new DateTime(2026, 9, 5, 15, 0, 0, DateTimeKind.Utc) };
        e.Score(new[] { q });
        Assert.Contains("JN41: qui non si conoscono stazioni DL", RiskyQsos.Find(e, new[] { q }, null, squares: C).Single().ReasonText);
        Assert.DoesNotContain("JN41: qui", string.Join("", RiskyQsos.Find(e, new[] { q }, null).Select(r => r.ReasonText)));
        Assert.True(q.Points > 100);   // è solo un avviso
    }
}
