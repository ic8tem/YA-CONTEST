// YA-CONTEST — GPL-3.0-or-later
// Paesi corretti a mano in multi-operatore: la regola fra due correzioni, i punti uguali su tutti i PC, l'avviso e l'annullamento, il log.
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

public class LogCountriesTests
{
    static readonly DateTime T = new(2026, 11, 28, 12, 34, 0, DateTimeKind.Utc);
    static ContestDefinition Def => SimWorld.Instance.Defs.First(d => d.File == "CQWWCW").Def;
    static CtyDat Cty(string exceptions = "", LogCountries? log = null)
    {
        var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "data", "cty.dat"))) d = Path.GetDirectoryName(d)!;
        var c = CtyDat.Load(Path.Combine(d, "data", "cty.dat")); c.Exceptions = CallExceptions.Parse(exceptions); c.InLog = log; return c;
    }
    static LogCountry R(string call, string prefix, long rev, string by = "A", int? cq = null) => new() { Call = call, Prefix = prefix, Rev = rev, By = by, Cq = cq };
    static string Pfx(CtyDat c, string call) => c.Lookup(call)!.Entity.MainPrefix;

    [Fact]
    public void LastOneWins_WhateverTheOrder()
    {
        // stessa versione su due postazioni, una tolta, zone diverse: in qualunque ordine arrivino resta la stessa
        var all = new[] { R("DL1ABC", "ZL", 5, "PC1"), R("DL1ABC", "TK", 5, "PC2"), R("DL1ABC", "TK", 5, "PC2", 15), R("DL1ABC", "", 4, "PC9"), R("DL1ABC", "VK", 3, "PC9") };
        var rnd = new Random(7);
        for (int i = 0; i < 50; i++)
        {
            var l = new LogCountries();
            foreach (var r in all.OrderBy(_ => rnd.Next())) l.Apply(new[] { r });
            Assert.Equal(all[2], l.Find("DL1ABC"));
            var one = new LogCountries(); one.Apply(all.OrderBy(_ => rnd.Next()));
            Assert.Equal(all[2], one.Find("DL1ABC"));
        }
        var x = new LogCountries(); x.Apply(all);
        Assert.Empty(x.Apply(all));   // già viste: niente da girare agli altri
    }

    [Fact]
    public void WhoCorrectsAfterSeeingTheOther_Wins_EvenWithASlowClock()
    {
        var a = new LogCountries(); var b = new LogCountries();
        b.Apply(new[] { a.Set(new("DL1ABC", "ZL"), "PC1", T) });
        var mine = b.Set(new("dl1abc", "TK"), "PC0", T.AddHours(-3));
        Assert.Single(a.Apply(new[] { mine }));
        Assert.Equal("TK", a.Find("DL1ABC")!.Prefix); Assert.Equal(a.All, b.All);
    }

    [Fact]
    public void BadRecords_AreRefused()
    {
        var l = new LogCountries();
        Assert.Empty(l.Apply(new[] { null, R("", "ZL", 1), R("DL1 ABC", "ZL", 1), R("DL1ABC", "ZL\n", 1), R("DL1ABC", "ZL", -1), R("DL1ABC", "ZL", long.MaxValue), R("DL1ABC", "ZL", 1, ""), R("DL1ABC", "ZL", 1, "A", 41), R("DL1ABC", null!, 1) with { Call = null! } }));
        l.Apply(Enumerable.Range(0, LogCountries.Max + 50).Select(i => R($"DL{i}A", "ZL", 1)));
        Assert.Equal(LogCountries.Max, l.Count);
    }

    /// <summary>Ogni operatore ha le sue eccezioni: in rete i punti sono gli stessi su tutti i PC, e il suo file non cambia.</summary>
    [Fact]
    public void ScoresMatch_WithDifferentPersonalExceptions()
    {
        var l1 = new LogCountries(); var l2 = new LogCountries(); var l3 = new LogCountries();
        var pcs = new[] { Cty("DL1ABC = ZL\nDL2ABC = VK", l1), Cty("DL1ABC = TK", l2), Cty("", l3) };
        int Score(CtyDat c)
        {
            var q = new[] { "DL1ABC", "DL2ABC/P", "DL3ABC", "DL4ABC" }.Select((x, i) => new Qso { Id = i + 1, Call = x, Band = "20", Mode = Mode.CW, TimeUtc = T, RcvdExch = new[] { "599", "14" } }).ToList();
            new ScoringEngine(Def, new StationInfo { Call = "IK8ABC", CqZone = 15 }, c).Score(q);
            return q.Sum(x => x.Points) * 1000 + q.Select(x => x.Country).Distinct().Count();
        }
        Assert.NotEqual(Score(pcs[0]), Score(pcs[2]));   // prima della rete
        var logs = new[] { l1, l2, l3 };
        for (int i = 0; i < 3; i++) logs[i].Seed(pcs[i].Exceptions!.All, "PC" + (i + 1));
        void Mix() { foreach (var a in logs) foreach (var b in logs) b.Apply(a.All); }
        Mix();
        Assert.Equal(l1.All, l2.All); Assert.Equal(l1.All, l3.All);
        Assert.Equal(Score(pcs[0]), Score(pcs[1])); Assert.Equal(Score(pcs[0]), Score(pcs[2]));
        Assert.Equal("VK", Pfx(pcs[2], "DL2ABC/P"));     // anche con le aggiunte
        // corretto in gara, anche con l'orologio sbagliato di anni: batte tutte le eccezioni di prima
        l3.Set(new("DL1ABC", "VK"), "PC3", T.AddYears(-20)); Mix();
        Assert.All(pcs, c => Assert.Equal("VK", Pfx(c, "DL1ABC")));
        l3.Remove("DL1ABC", "PC3", T); Mix();
        Assert.All(pcs, c => Assert.Equal("DL", Pfx(c, "DL1ABC")));   // tolta per tutti, anche per chi l'ha nel suo file
        Assert.Equal(Score(pcs[0]), Score(pcs[1])); Assert.Equal(Score(pcs[0]), Score(pcs[2]));
        Assert.Equal("ZL", pcs[0].Exceptions!.Find("DL1ABC")!.Prefix); Assert.Equal(0, pcs[2].Exceptions!.Count);
        Assert.Empty(l1.Seed(pcs[0].Exceptions!.All, "PC1"));         // ricollegandosi non torna fuori
        pcs[0].InLog = null; Assert.Equal("ZL", Pfx(pcs[0], "DL1ABC"));   // in un altro log vale la sua
    }

    [Fact]
    public void OwnExceptionChangedWhileOffline_EntersAgain()
    {
        var l = new LogCountries();
        Assert.Single(l.Seed(new[] { new CallException("DL1ABC", "ZL") }, "pc1"));
        Assert.Empty(l.Seed(new[] { new CallException("DL1ABC", "ZL") }, "PC1"));
        Assert.Single(l.Seed(new[] { new CallException("DL1ABC", "VK") }, "PC1"));
        Assert.Equal("VK", l.Find("DL1ABC")!.Prefix);
    }

    [Fact]
    public void News_SaysWhoAndWhat_AndUndoGoesBack()
    {
        var mine = new LogCountries(); var other = new LogCountries(); var c = Cty("", mine); var n = new CountryNews();
        var corsica = c.Entities.First(e => e.MainPrefix == "TK").Name; var germany = c.Entities.First(e => e.MainPrefix == "DL").Name;
        Assert.True(n.Add(mine.Apply(new[] { other.Set(new("DL1ABC", "TK"), "RUN2", T) }), c, "RUN1", T));
        Assert.Equal($"La postazione RUN2 ha messo DL1ABC in {corsica} (qui era {germany})", n.Text(c));
        // corretta due volte: una riga sola, e annullando si torna a com'era prima della prima
        Assert.True(n.Add(mine.Apply(new[] { other.Set(new("DL1ABC", "ZL"), "RUN2", T.AddSeconds(5)) }), c, "RUN1", T));
        Assert.Single(n.Items);
        var back = Assert.Single(n.Undo(mine, "RUN1", T.AddSeconds(9)));
        Assert.True(back.Off); Assert.Equal("RUN1", back.By); Assert.Equal("DL", Pfx(c, "DL1ABC"));
        Assert.Single(other.Apply(new[] { back })); Assert.True(other.Find("DL1ABC")!.Off);   // e vale anche di là
        Assert.False(n.Waiting(T.AddSeconds(9)));

        // le proprie, e quelle che qui non cambiano niente, non si dicono
        Assert.False(n.Add(new[] { new CountryChange(null, R("DL1ABC", "TK", 9, "run1")) }, c, "RUN1", T));
        Assert.False(n.Add(new[] { new CountryChange(null, R("DL1ABC", "DL", 9, "RUN2")) }, c, "RUN1", T));
        // paese che il cty.dat di qui non ha
        Assert.True(n.Add(new[] { new CountryChange(null, R("DL1ABC", "XX9", 9, "RUN2") with { Prefix = "ZZ99" }) }, c, "RUN1", T));
        Assert.Contains("ZZ99: il cty.dat di questo PC non ha questo paese", n.Text(c));
        Assert.True(n.Add(new[] { new CountryChange(null, R("DL2ABC", "TK", 9, "RUN2")) }, c, "RUN1", T));
        Assert.StartsWith("2 paesi corretti dalle altre postazioni: ", n.Text(c)); Assert.Equal(2, n.Lines(c).Count);
        Assert.False(n.Waiting(T + CountryNews.Stays)); Assert.Equal("", n.Text(c));
    }

    [Fact]
    public void Undo_DoesNotTouchANewerCorrection()
    {
        var l = new LogCountries(); var ch = l.Apply(new[] { R("DL1ABC", "TK", 5, "RUN2") }).Single();
        l.Apply(new[] { R("DL1ABC", "ZL", 6, "RUN3") });
        Assert.Null(l.Undo(ch, "RUN1", T)); Assert.Equal("ZL", l.Find("DL1ABC")!.Prefix);
    }

    [Fact]
    public void TheLogRemembers_AndAnEmptyLogIsNotCreated()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-cty-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir);
        try
        {
            var me = new StationInfo { Call = "IK8ZZZ", CqZone = 15 }; var f = Path.Combine(dir, "log.yalog");
            var s = new ContestSession(Def, me, null, f);
            s.Countries.Set(new("DL1ABC", "TK", 15), "PC1", T); s.SaveCountries();
            Assert.False(File.Exists(f));
            s.Add(new Qso { Call = "DL1ABC", Band = "20", Mode = Mode.CW, TimeUtc = T, RcvdExch = new[] { "599", "14" } });   // adesso sì
            Assert.Equal(s.Countries.All, new ContestSession(Def, me, null, f).Countries.All);
            s.Countries.Remove("DL1ABC", "PC2", T); s.Countries.Set(new("DL2ABC", "ZL"), "PC2", T); s.SaveCountries();
            var again = new ContestSession(Def, me, null, f);
            Assert.Equal(s.Countries.All, again.Countries.All); Assert.True(again.Countries.Find("DL1ABC")!.Off);
            Assert.Single(again.Log);
            // una riga che non si conosce si salta: così fanno con «cty» le versioni di prima
            File.AppendAllText(f, "{\"Op\":\"futuro\",\"Y\":null}\n");
            Assert.Single(new ContestSession(Def, me, null, f).Log);
        }
        finally { Directory.Delete(dir, true); }
    }
}
