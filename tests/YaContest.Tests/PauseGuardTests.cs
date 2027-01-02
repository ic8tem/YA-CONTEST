// YA-CONTEST — GPL-3.0-or-later
// Pausa in corso accanto all'orologio e avviso a chi riprende prima che valga: quando compare, quando vale, quando chiede e quando no.
using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class PauseGuardTests
{
    // CQ WPX CW 2027: 29 maggio 00:00 UTC, 48 ore; singolo 36 ore, pausa minima 60 minuti
    static readonly DateTime T0 = new(2027, 5, 29, 0, 0, 0, DateTimeKind.Utc);
    const string Single = "SINGLE-OP NON-ASSISTED ALL LOW CW ONE", Multi = "MULTI-OP ALL HIGH CW ONE";
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    internal static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", id + ".json")));
    static Qso Q(DateTime t) => new() { TimeUtc = t, Band = "20", FreqKHz = 14025, Mode = Mode.CW, Call = "K1ABC" };
    /// <summary>Tre ore di QSO, l'ultimo alle 03:00.</summary>
    static List<Qso> Log() => Enumerable.Range(0, 91).Select(i => Q(T0.AddMinutes(i * 2))).ToList();

    static PauseNow? At(string id, string cat, DateTime now, List<Qso>? log = null)
    {
        log ??= Log();
        return ContestNow.Period(Def(id), cat, log, now) is { } p
            ? PauseNow.Of(OperatingTimeCalc.Compute(TimeLimits.For(Def(id), cat), log, null, null, now, p.Start)) : null;
    }

    [Theory]
    [InlineData(5, null)]
    [InlineData(10, null)]    // 9 minuti liberi
    [InlineData(11, "Pausa 0:10, valida alle 04:01")]
    [InlineData(43, "Pausa 0:42, valida alle 04:01")]
    [InlineData(60, "Pausa 0:59, valida alle 04:01")]
    [InlineData(61, "Pausa 1:00, già valida")]
    [InlineData(125, "Pausa 2:04, già valida")]
    public void Conto(int minutes, string? text)
    {
        var now = T0.AddMinutes(180 + minutes);
        Assert.Equal(text, At("CQWPXCW", Single, now)?.Text(now));
    }

    /// <summary>L'ora detta è quella del regolamento: un QSO alle 04:00 rompe la pausa, alle 04:01 no.</summary>
    [Fact]
    public void LOraDettaEQuellaCheValeDavvero()
    {
        var lim = TimeLimits.For(Def("CQWPXCW"), Single);
        foreach (var (min, valid) in new[] { (240, 0), (241, 1) })
            Assert.Equal(valid, OperatingTimeCalc.Compute(lim, Log().Append(Q(T0.AddMinutes(min))).ToList(), null, null, T0.AddMinutes(300), T0).CountedOffPeriods);
    }

    [Theory]
    [InlineData("CQWPXCW", Multi)]                                    // la categoria non ha limite
    [InlineData("CQWWCW", "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE")]  // il contest non ne ha
    [InlineData("QP_FL", "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE")]   // 20 ore, ma nessuna pausa minima scritta
    public void MaiDoveNonCe(string id, string cat)
    {
        var start = ContestPeriod.Find(Def(id), cat, Log())?.Start ?? T0;
        var log = Enumerable.Range(0, 60).Select(i => Q(start.AddMinutes(i * 2))).ToList();
        for (int m = 120; m < 300; m += 7)
            Assert.Null(PauseNow.Of(OperatingTimeCalc.Compute(TimeLimits.For(Def(id), cat), log, null, null, start.AddMinutes(m), start)));
    }

    [Fact]
    public void MaiFuoriDallaGara()
    {
        Assert.Null(At("CQWPXCW", Single, T0.AddHours(49)));
        // l'ultimo QSO a 40 minuti dalla fine: la pausa non farebbe in tempo a valere
        var end = new List<Qso>(Log()) { Q(T0.AddHours(47).AddMinutes(20)) };
        Assert.Null(At("CQWPXCW", Single, T0.AddHours(47).AddMinutes(45), end));
        // QSO di prova la sera prima: il contest comincia a mezzanotte
        var test = new List<Qso> { Q(T0.AddHours(-3)) };
        Assert.Null(At("CQWPXCW", Single, T0.AddHours(-2.5), test));
        // e con quei QSO nel log il secondo giorno è ancora gara
        test.AddRange(Log()); test.Add(Q(T0.AddHours(30)));
        Assert.Equal("Pausa 0:29, valida alle 07:01", At("CQWPXCW", Single, T0.AddHours(30.5), test)?.Text(T0.AddHours(30.5)));
    }

    [Fact]
    public void AvvisoNegliUltimiVentiMinuti()
    {
        var p = At("CQWPXCW", Single, T0.AddMinutes(222))!;
        var g = new PauseGuard();
        Assert.Null(g.Ask(p, T0.AddMinutes(220)));                       // manca più di 20 minuti
        var w = g.Ask(p, T0.AddMinutes(222))!;
        Assert.Equal("Pausa 0:41, valida fra 19 min (04:01): se riprendi adesso la perdi. Ripeti il comando = riprendi, Esc = resti in pausa", w);
        Assert.Null(g.Ask(p, T0.AddMinutes(222).AddSeconds(3)));         // ripetuto: avanti
        Assert.Null(g.Ask(p, T0.AddMinutes(230)));                       // e per questa pausa non si chiede più
        Assert.Null(new PauseGuard().Ask(p, T0.AddMinutes(241)));        // già valida
        Assert.NotNull(g.Ask(p with { FromUtc = T0.AddHours(9), ValidAtUtc = T0.AddHours(10) }, T0.AddHours(9.9)));   // la pausa dopo sì
    }

    [Fact]
    public void EscONienteRestaInPausa()
    {
        var p = At("CQWPXCW", Single, T0.AddMinutes(222))!;
        var g = new PauseGuard(); var t = T0.AddMinutes(225);
        Assert.NotNull(g.Ask(p, t));
        Assert.NotNull(g.Ask(p, t.AddSeconds(20)));                      // passato il tempo: avvisa di nuovo
        g.Stay();
        Assert.NotNull(g.Ask(p, t.AddSeconds(22)));
        Assert.Null(g.Ask(p, t.AddSeconds(23)));
    }

    /// <summary>Chi chiama CQ da mezz'ora senza risposta non è in pausa: a chi gli risponde non si fa perdere tempo.</summary>
    [Fact]
    public void ChiStaTrasmettendoNonVieneFermato()
    {
        var p = At("CQWPXCW", Single, T0.AddMinutes(222))!;
        var g = new PauseGuard(); g.OnAir(T0.AddMinutes(221));
        Assert.Null(g.Ask(p, T0.AddMinutes(225)));
        Assert.NotNull(g.Ask(p, T0.AddMinutes(232)));
    }

    /// <summary>Chi ha già abbastanza ore fino alla fine non perde niente: il conto si vede, ma non si chiede.</summary>
    [Fact]
    public void SeLaPausaNonServeNonChiede()
    {
        var late = new List<Qso> { Q(T0.AddHours(20)), Q(T0.AddHours(21)) };   // cominciato dopo 20 ore: ne restano 27 su 36
        var now = T0.AddHours(21).AddMinutes(45);
        var p = At("CQWPXCW", Single, now, late)!;
        Assert.Equal("Pausa 0:44, valida alle 22:01", p.Text(now));
        Assert.Null(new PauseGuard().Ask(p, now));
    }

    /// <summary>ARRL RTTY: al massimo 2 pause. Usate tutte, una terza non vale.</summary>
    [Fact]
    public void PauseAmmesseFinite()
    {
        var def = Def("ARRLRTTY"); var lim = TimeLimits.For(def, "SINGLE-OP ALL LOW RTTY ONE");
        Assert.Equal(2, lim.MaxOffPeriods);
        var log = new[] { 0, 60, 120 }.Select(m => Q(T0.AddMinutes(m))).ToList();
        PauseNow? P(IEnumerable<Qso> l) => PauseNow.Of(OperatingTimeCalc.Compute(lim, l.ToList(), null, null, T0.AddMinutes(135), T0));
        Assert.NotNull(P(log.Where((_, i) => i != 1)));
        Assert.Null(P(log));
    }

    /// <summary>ARRL RTTY: terza pausa in corso. Non è «già valida»: il log checker tiene le due più lunghe.</summary>
    [Fact]
    public void TerzaPausaInCorso()
    {
        var lim = TimeLimits.For(Def("ARRLRTTY"), "SINGLE-OP ALL LOW RTTY ONE"); var log = new[] { 0, 60, 120 }.Select(m => Q(T0.AddMinutes(m))).ToList();
        var mine = new List<DeclaredPause> { new() { StartUtc = T0.AddMinutes(121) } };
        TimeReport R(int min, params int[] resume) => OperatingTimeCalc.Compute(lim, log.Concat(resume.Select(m => Q(T0.AddMinutes(m)))).ToList(), null, mine, T0.AddMinutes(min), T0);
        foreach (int min in new[] { 135, 165 })
        {
            var r = R(min); Assert.True(r.Current!.Extra); Assert.Equal("oltre le 2 pause ammesse", r.Current.Note);
            Assert.DoesNotContain(r.Hints, h => h.Contains("valida")); Assert.False(r.Pauses[0].Valid); Assert.Equal("oltre le 2 pause ammesse", r.Pauses[0].Message);
        }
        var longer = R(200); Assert.False(longer.Current!.Extra); Assert.True(longer.Current.Counted); Assert.True(longer.Pauses[0].Valid);   // la più lunga: vale lei al posto di una delle altre
        // riprendendo, quella detta «oltre» è davvero attività
        var back = R(170, 166); Assert.Equal(2, back.CountedOffPeriods); Assert.False(back.OffPeriods.Single(p => p.FromUtc == T0.AddMinutes(121)).Counted);
    }
}
