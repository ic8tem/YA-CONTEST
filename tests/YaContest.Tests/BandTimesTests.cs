// YA-CONTEST — GPL-3.0-or-later
// Tempi sulla banda accanto all'orologio anche con un PC solo: 10 minuti, cambi all'ora, cambio di modo, avviso al cambio.
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;
using Xunit;

namespace YaContest.Tests;

public class BandTimesTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 14, 0, 0, DateTimeKind.Utc);
    static Qso Q(double min, string band, Mode m = Mode.CW, int radio = 1) => new() { TimeUtc = T0.AddMinutes(min), Band = band, Mode = m, Call = "K1ABC", Radio = radio };
    static InterlockRules R(string id, string cat) => InterlockDefinition.For(PauseGuardTests.Def(id), cat);
    static DateTime M(double min) => T0.AddMinutes(min);

    [Fact]
    public void DieciMinuti_singoloOperatore()
    {
        var r = R("BALKANHF", "SINGLE-OP ALL HIGH MIXED ONE");
        var log = new List<Qso> { Q(0, "40"), Q(3.4, "20"), Q(5, "20") };
        var b = BandTimes.Of(r, log, 1, M(6))!;
        Assert.Equal("20 m: libero alle 14:13", b.Text(M(6)));
        Assert.Null(b.Warning("20", Mode.CW, M(6)));
        Assert.Equal("Troppo presto: sui 20 m dalle 14:03, cambio di banda libero alle 14:13 UTC. Un QSO adesso sui 15 m è fuori regola", b.Warning("15", Mode.CW, M(6)));
        Assert.Equal("", b.Text(M(13)));                       // passati: la scritta sparisce
        Assert.Null(b.Warning("15", Mode.CW, M(13)));
    }

    [Fact]
    public void CambiAllOra_contaAncheIlModoNellEuhfc()
    {
        var r = R("EUHFC", "SINGLE-OP ALL HIGH MIXED ONE");
        var log = Enumerable.Range(0, 10).Select(i => Q(i * 3, "20", i % 2 == 0 ? Mode.CW : Mode.SSB)).ToList();
        var b = BandTimes.Of(r, log, 1, M(31))!;
        Assert.Equal("cambi 9/10", b.Text(M(31)));
        Assert.True(b.Tight); Assert.False(b.Locked(M(31)));
        Assert.Null(b.Warning("40", Mode.SSB, M(31)));         // il decimo è ancora buono
        log.Add(Q(32, "40", Mode.SSB));
        b = BandTimes.Of(r, log, 1, M(33))!;
        Assert.Equal("cambi 10/10", b.Text(M(33)));
        Assert.Equal("Troppo presto: già 10 cambi di banda o modo su 10 in quest'ora, il prossimo dalle 15:00 UTC. Un QSO adesso sui 40 m CW è fuori regola", b.Warning("40", Mode.CW, M(33)));
        Assert.Null(b.Warning("40", Mode.SSB, M(33)));
        Assert.Equal("", BandTimes.Of(r, log, 1, M(60))!.Text(M(60)));   // ora nuova, conto da capo
    }

    [Theory]
    [InlineData("CQWWCW", "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE")]
    [InlineData("CQWPXCW", "SINGLE-OP NON-ASSISTED ALL LOW CW ONE")]
    [InlineData("CQWWCW", "MULTI-OP ALL HIGH CW UNLIMITED")]
    public void NienteRegola_nienteScritta(string id, string cat) => Assert.Null(BandTimes.Of(R(id, cat), new List<Qso> { Q(0, "40"), Q(1, "20") }, 1, M(2)));

    /// <summary>CQ WW multi-single: run e mult hanno ognuna i suoi 10 minuti; WAE: la mult non ne ha.</summary>
    [Fact]
    public void RunEMult()
    {
        var log = new List<Qso> { Q(0, "20"), Q(4, "15", radio: 2) };
        var ww = R("CQWWCW", "MULTI-OP ALL HIGH CW ONE");
        Assert.Equal("20 m: libero alle 14:10", BandTimes.Of(ww, log, 1, M(5))!.Text(M(5)));
        Assert.Equal("15 m: libero alle 14:14", BandTimes.Of(ww, log, 2, M(5))!.Text(M(5)));
        var wae = R("WAECW", "MULTI-OP ALL HIGH CW ONE");
        Assert.Equal("20 m: libero alle 14:10", BandTimes.Of(wae, log, 1, M(5))!.Text(M(5)));
        Assert.Equal("", BandTimes.Of(wae, log, 2, M(5))!.Text(M(5)));
    }

    /// <summary>Senza ora d'inizio nella definizione il periodo parte dal primo QSO, come in Ctrl+O.</summary>
    [Fact]
    public void PeriodoSenzaOraDInizio()
    {
        var def = PauseGuardTests.Def("OKOMDXSSB"); def.When = ""; var log = new List<Qso> { Q(3, "20") };
        Assert.NotNull(ContestNow.Period(def, "MULTI-OP ONE", log, M(30)));
        Assert.Null(ContestNow.Period(def, "MULTI-OP ONE", log, M(60 * 72)));
    }

    /// <summary>Ogni categoria con una regola di tempo scritta nella definizione la mostra.</summary>
    [Fact]
    public void OgniDefinizioneConTempiSiVede()
    {
        var dir = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(dir, "YaContest.sln"))) dir = Path.GetDirectoryName(dir)!;
        var bad = new List<string>();
        foreach (var f in Directory.GetFiles(Path.Combine(dir, "data", "contests"), "*.json"))
        {
            var def = ContestDefinition.FromJson(File.ReadAllText(f));
            foreach (var c in def.Rules?.Categories ?? new())
            {
                if (c.TenMinuteRule != true && c.MaxBandChangesPerHour == null) continue;
                var op = (c.Operator ?? "MULTI-OP").Split('|')[0];
                var r = InterlockDefinition.For(def, op + " " + (c.Transmitter ?? "ONE"), c);
                if (!BandTimes.Applies(r)) bad.Add($"{def.Id} {c.Id}: regola non vista");
            }
        }
        Assert.Equal("", string.Join("\n", bad.Distinct()));
    }
}
