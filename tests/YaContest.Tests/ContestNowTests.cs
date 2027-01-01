// YA-CONTEST — GPL-3.0-or-later
// «Gara in corso», che tiene sveglio il PC, e confronto fra gli orologi dei PC in rete.
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

public class ContestNowTests
{
    const string Cat = "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE";
    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);   // CQ WW CW 2026, 48 ore
    static Qso Q(double h) => new() { TimeUtc = T0.AddHours(h), Band = "20", Mode = Mode.CW, Call = "K1ABC" };
    static bool Run(double h, params Qso[] log) => ContestNow.Running(PauseGuardTests.Def("CQWWCW"), Cat, log, T0.AddHours(h));

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]      // log ancora vuoto: vale il calendario
    [InlineData(30, true)]     // anche il secondo giorno
    [InlineData(47.9, true)]
    [InlineData(48, false)]
    public void LogVuoto(double hours, bool on) => Assert.Equal(on, Run(hours));

    [Fact]
    public void ColLog()
    {
        Assert.True(Run(20, Q(1), Q(19)));
        Assert.False(Run(48.1, Q(1), Q(47)));     // finita: il PC torna a dormire
        Assert.False(Run(24 * 30, Q(1)));         // log riaperto dopo un mese
        Assert.False(Run(-2, Q(-3)));             // prova della sera prima
    }

    [Fact]
    public void InizioSceltoAMano() =>
        Assert.True(ContestNow.Running(PauseGuardTests.Def("CQWWCW"), Cat, Array.Empty<Qso>(), T0.AddDays(-20).AddHours(5), T0.AddDays(-20)));

    // l'altro PC è avanti di 5 s; 0,2 s all'andata, 1 s al ritorno: l'errore non supera metà del viaggio
    [Fact]
    public void Orologi_AndataERitorno()
    {
        DateTime Here(double s) => T0.AddSeconds(s); DateTime There(double s) => T0.AddSeconds(s + 5);
        var (off, rtt) = PeerClock.Measure(Here(0), There(0.2), There(0.3), Here(1.3));
        Assert.Equal(1.2, rtt.TotalSeconds, 3);
        Assert.InRange(off.TotalSeconds, 5 - 0.6, 5 + 0.6);

        var c = new PeerClock();
        c.Add("STAZ2", Here(0), There(0.2), There(0.3), Here(1.3));
        c.Add("STAZ2", Here(3), There(3.01), There(3.01), Here(3.02));   // viaggio breve: vale questa
        c.Add("STAZ3", Here(0), Here(0.1), Here(0.1), Here(0.2));        // in orario
        Assert.Equal(5, c.Of("STAZ2")!.Value.Offset.TotalSeconds, 2);
        Assert.Equal($"Gli orologi dei PC in rete non vanno d'accordo: STAZ2 è avanti di {5.0:0.0} s rispetto a questo. Gli orari dei QSO non corrisponderanno: sincronizza l'ora dei PC", c.Warning(Here(10)));
        Assert.Null(c.Warning(Here(1000)));                              // scollegato da un pezzo
    }

    [Fact]
    public void Orologi_ReteLenta_nessunFalsoAllarme()
    {
        var c = new PeerClock();
        c.Add("STAZ2", T0, T0.AddSeconds(4.9), T0.AddSeconds(4.9), T0.AddSeconds(5));   // sembra avanti di 2,4 s, ma è il viaggio
        Assert.Null(c.Warning(T0.AddSeconds(6)));
        c.Add("STAZ2", T0.AddSeconds(20), T0.AddSeconds(5), T0.AddSeconds(5), T0.AddSeconds(5));   // ora del PC cambiata a metà: si scarta
        Assert.Null(c.Warning(T0.AddSeconds(6)));
    }
}
