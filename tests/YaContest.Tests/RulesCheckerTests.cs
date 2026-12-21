using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class RulesCheckerTests
{
    static Qso Q(string hhmm, string band, string call, params string[] rcvd) => new()
    {
        TimeUtc = new DateTime(2026, 5, 2, int.Parse(hhmm[..2]), int.Parse(hhmm[2..]), 0, DateTimeKind.Utc),
        Band = band, Call = call, Mode = Mode.CW, RcvdExch = rcvd,
    };

    [Fact]
    public void Ore_di_attivita_e_pause()
    {
        var log = new List<Qso> { Q("1200", "20", "A"), Q("1230", "20", "B"), Q("1400", "20", "C"), Q("1410", "20", "D") };
        var (h, br) = RulesChecker.OperatingTime(log, 60);
        Assert.Single(br);                       // 12:30 → 14:00 è una pausa di 90 minuti
        Assert.InRange(h, 0.65, 0.72);           // 30 + 10 minuti di attività, più un minuto per la pausa
    }

    [Fact]
    public void Regola_dei_dieci_minuti()
    {
        var log = new List<Qso> { Q("1200", "20", "A"), Q("1205", "15", "B"), Q("1211", "15", "C"), Q("1215", "20", "D") };
        var bad = RulesChecker.TenMinuteViolations(log);
        Assert.Equal(new[] { "B", "D" }, bad.Select(q => q.Call));
    }

    [Fact]
    public void Progressivi_che_non_crescono()
    {
        var log = new List<Qso> { Q("1200", "20", "A", "599", "010"), Q("1300", "15", "A", "599", "008"), Q("1310", "10", "A", "599", "020") };
        Assert.Equal("15", Assert.Single(RulesChecker.SerialNotIncreasing(log)).Band);
        // con la posizione del campo «serial» l'RST non conta mai come progressivo
        Assert.Equal("15", Assert.Single(RulesChecker.SerialNotIncreasing(log, _ => 1)).Band);
        var rst = new List<Qso> { Q("1200", "20", "A", "599", "010"), Q("1300", "15", "A", "599", "011") };
        Assert.Empty(RulesChecker.SerialNotIncreasing(rst));
    }

    [Fact]
    public void Categoria_dalla_riga_Cabrillo()
    {
        var def = new ContestDefinition
        {
            Rules = new ContestRules
            {
                Categories =
                {
                    new CategoryRule { Id = "SO-CW-HP", Label = "SO CW HP", Operator = "SINGLE-OP", Mode = "CW", Power = "HIGH" },
                    new CategoryRule { Id = "SO-CW-LP", Label = "SO CW LP", Operator = "SINGLE-OP", Mode = "CW", Power = "LOW" },
                    new CategoryRule { Id = "MOST", Label = "MS", Operator = "MULTI-OP", Transmitter = "ONE", TenMinuteRule = true },
                },
            },
        };
        Assert.Equal("SO-CW-LP", RulesChecker.MatchCategory(def, "SINGLE-OP ALL LOW CW")?.Id);
        Assert.Equal("MOST", RulesChecker.MatchCategory(def, "MULTI-OP ONE HIGH MIXED")?.Id);
    }

    [Fact]
    public void Sezione_con_spazi_nel_nome()
    {
        var def = new ContestDefinition { Id = "T", Rules = new ContestRules { Categories = { new CategoryRule { Id = "Single 144 HP", Label = "a" }, new CategoryRule { Id = "Multi 144 HP", Label = "b" } } } };
        Assert.Equal("Multi 144 HP", RulesChecker.MatchCategory(def, "Multi 144 HP SINGLE-OP")!.Id);
    }

    static Qso Qv(string call, string band, int min, int sec, params string[] x) => new() { Call = call, Band = band, Mode = Mode.SSB, RcvdExch = x, TimeUtc = new DateTime(2027, 7, 3, 14, min, sec, DateTimeKind.Utc) };

    [Fact]
    public void Vhf_progressivo_per_banda_non_e_errore()
    {
        // stessa stazione: 144 MHz nr 150, poi 432 MHz nr 3 (il progressivo riparte su ogni banda)
        var log = new[] { Qv("S51ZZ", "2", 0, 0, "59", "150", "JN76JG"), Qv("S51ZZ", "70cm", 5, 0, "59", "3", "JN76JG") };
        Assert.Empty(RulesChecker.SerialNotIncreasing(log, q => 1, perBand: true));
        Assert.Single(RulesChecker.SerialNotIncreasing(log, q => 1, perBand: false));
    }

    [Fact]
    public void Singolo_operatore_una_banda_alla_volta()
    {
        var ok = new[] { Qv("A1", "2", 0, 0), Qv("A2", "70cm", 0, 30), Qv("A3", "70cm", 2, 0), Qv("A4", "2", 3, 0) };
        Assert.Empty(RulesChecker.SingleOpOverlaps(ok));
        var bad = new[] { Qv("A1", "2", 0, 0), Qv("A2", "70cm", 0, 20), Qv("A3", "2", 0, 40) };
        Assert.Single(RulesChecker.SingleOpOverlaps(bad));
    }
}
