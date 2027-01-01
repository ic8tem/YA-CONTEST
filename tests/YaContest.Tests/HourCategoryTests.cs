// YA-CONTEST — GPL-3.0-or-later
// Categorie col limite di ore: Classic (overlay) e 12 ore dell'IOTA in Ctrl+O, negli avvisi e nella verifica; X-QSO fuori dal Classic.
using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class HourCategoryTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", id + ".json")));
    static ScoringEngine Eng(string id) => new(Def(id), new StationInfo { Call = "IC8TEM", CqZone = 15, ItuZone = 28 }, null);
    static Qso Q(int min, string call) => new() { TimeUtc = T0.AddMinutes(min), Band = "20", FreqKHz = 14025, Mode = Mode.CW, Call = call, SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "05" } };

    [Theory]
    [InlineData("CQWWCW", "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE CLASSIC", 24, 60)]
    [InlineData("CQWPXCW", "SINGLE-OP NON-ASSISTED ALL LOW CW ONE CLASSIC", 24, 60)]   // la categoria ne avrebbe 36
    [InlineData("CQWPXCW", "SINGLE-OP NON-ASSISTED ALL LOW CW ONE", 36, 60)]
    [InlineData("CQWWCW", "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE", null, 30)]
    [InlineData("CQWWCW", "MULTI-OP ALL HIGH CW ONE CLASSIC", null, 30)]
    [InlineData("IOTA", "SINGLE-OP NON-ASSISTED ALL LOW CW ONE 12-HOURS", 12, 60)]
    [InlineData("IOTA", "SINGLE-OP NON-ASSISTED ALL LOW CW ONE 24-HOURS", null, 30)]
    [InlineData("IOTA", "SINGLE-OP NON-ASSISTED ALL LOW CW ONE", null, 30)]
    [InlineData("UKEIDXCW", "SINGLE-OP NON-ASSISTED ALL LOW CW ONE 12-HOURS", 12, 60)]   // senza CATEGORY-TIME nella definizione
    public void LimiteDiOre(string id, string cat, int? hours, int minOff)
    {
        var l = TimeLimits.For(Def(id), cat);
        Assert.Equal(hours, l.HasHourLimit ? (int)l.MaxOperatingHours! : null);
        Assert.Equal(minOff, l.MinOffMinutes);
    }

    /// <summary>La categoria di base resta quella: il Classic si aggiunge, non prende il posto di potenza e assistenza.</summary>
    [Fact]
    public void Classic_LaCategoriaDiBaseResta()
    {
        const string cat = "SINGLE-OP NON-ASSISTED ALL LOW CW ONE CLASSIC";
        Assert.Equal("SO-AB-LP", RulesChecker.MatchCategory(Def("CQWWCW"), cat)?.Id);
        Assert.Equal("SO-AB-LP + OVL-CLASSIC", TimeLimits.For(Def("CQWWCW"), cat).CategoryId);
        Assert.Equal("SOU-LP-12H", RulesChecker.MatchCategory(Def("IOTA"), "SINGLE-OP NON-ASSISTED ALL LOW CW ONE 12-HOURS")?.Id);
    }

    [Fact]
    public void Classic_OreFiniteNellaVerifica()
    {
        var log = Enumerable.Range(0, 30 * 6).Select(i => Q(i * 10, $"K{i % 10}A{(char)('A' + i / 10 % 26)}X")).ToList();   // 30 ore di fila
        var notes = RulesChecker.Check(Eng("CQWWCW"), log, "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE CLASSIC");
        Assert.Contains(notes, n => n.StartsWith("Attività: 29:51 ore su 24 ammesse"));
        Assert.Contains(notes, n => n.StartsWith("Superate le ore di attività ammesse"));
        Assert.DoesNotContain(RulesChecker.Check(Eng("CQWWCW"), log, "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE"), n => n.StartsWith("Superate"));
    }

    /// <summary>Un QSO «Non contare» resta fuori anche dal punteggio Classic.</summary>
    [Fact]
    public void Classic_GliXQsoNonContano()
    {
        const string cat = "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE CLASSIC";
        var log = new List<Qso> { Q(0, "K1ABC"), Q(5, "W2XYZ"), Q(9, "N3DEF") };
        log[1].XQso = true;
        var s = OverlayScore.Compute(Eng("CQWWCW"), log, cat)!.Score;
        Assert.Equal(2, s.Qsos);
        Assert.Equal(Eng("CQWWCW").Score(log).Score, s.Score);
    }
}
