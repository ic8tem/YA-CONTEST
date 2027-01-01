// YA-CONTEST — GPL-3.0-or-later
// Domanda prima di cancellare: quale moltiplicatore si perde davvero, quanti punti, e il testo.
using System.Globalization;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class DeleteImpactTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 14, 0, 0, DateTimeKind.Utc);
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly YaContest.Core.Geo.CtyDat Cty = YaContest.Core.Geo.CtyDat.Load(Path.Combine(Root(), "data", "cty.dat"));
    static ScoringEngine Eng(string id) => new(ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", id + ".json"))), new StationInfo { Call = "IC8TEM", CqZone = 15, ItuZone = 28 }, Cty);
    static Qso Q(long id, string call, string zone, string band = "20") => new() { Id = id, TimeUtc = T0.AddMinutes(id), Band = band, FreqKHz = band == "20" ? 14025 : 21025, Mode = Mode.CW, Call = call, SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", zone } };
    static DeleteLoss Loss(ScoringEngine e, List<Qso> log, long id) { var s = e.Score(log); return DeleteImpact.Of(e, log, Array.Empty<Qtc>(), s.Score, id); }

    [Fact]
    public void MoltiplicatorePerso_SoloSeNessunAltroLoDa()
    {
        var e = Eng("CQWWCW");
        var log = new List<Qso> { Q(1, "K1ABC", "05"), Q(2, "W2XYZ", "05"), Q(3, "JA1XYZ", "25"), Q(4, "K3LR", "05", "15") };
        // la zona 5 sui 20 m la dà anche W2XYZ: togliendo K1ABC non si perde
        Assert.DoesNotContain(Loss(e, log, 1).Mults, m => m.Contains("05") || m.EndsWith(" 5"));
        var ja = Loss(e, log, 3);
        Assert.Contains(ja.Mults, m => m.Contains("25"));
        Assert.True(ja.Score > 0);
        // sui 15 m è un moltiplicatore a sé
        Assert.NotEmpty(Loss(e, log, 4).Mults);
        // il calcolo non tocca il log: stesso punteggio di prima
        Assert.Equal(4, log.Count); Assert.NotEmpty(log[0].NewMults);
        // la differenza è quella vera
        var before = e.Score(log).Score; var after = Eng("CQWWCW").Score(log.Where(q => q.Id != 3).ToList()).Score;
        Assert.Equal(before - after, ja.Score);
    }

    [Fact]
    public void DoppioOXQso_NienteDaPerdere()
    {
        var log = new List<Qso> { Q(1, "K1ABC", "05"), Q(2, "K1ABC", "05"), Q(3, "JA1XYZ", "25") };
        log[2].XQso = true;
        var e = Eng("CQWWCW");
        Assert.Equal((0, 0L), (Loss(e, log, 2).Mults.Count, Loss(e, log, 2).Score));
        Assert.Equal((0, 0L), (Loss(e, log, 3).Mults.Count, Loss(e, log, 3).Score));
    }

    [Fact]
    public void Testo()
    {
        var it = CultureInfo.GetCultureInfo("it-IT");
        var q = Q(5, "JA1XYZ", "25");
        Assert.Equal("JA1XYZ, banda 20 CW, 14:05 UTC del 28/11/2026.", DeleteImpact.Question(q, new DeleteLoss(Array.Empty<string>(), 0)));
        var t = DeleteImpact.Question(q, new DeleteLoss(new[] { "Zona 25" }, 1234), "MULT", it);
        Assert.Contains("L'ha fatto la postazione MULT", t);
        Assert.Contains("Perdi il moltiplicatore Zona 25: il punteggio scende di 1.234.", t);
        Assert.Equal("QTC 3/10 ricevuto da W1AW, banda 20 CW, 14:00 UTC del 28/11/2026: 1305 DL1ABC 123.",
            DeleteImpact.Question(new Qtc { Group = "3/10", SenderCall = "W1AW", Band = "20", Mode = Mode.CW, TimeUtc = T0, QsoTime = "1305", QsoCall = "DL1ABC", QsoNr = "123" }));
    }
}
